using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Gameplay;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Debug = Carcassonne.Debug;

namespace Managers
{
    public class GameManager : SerializedMonoBehaviour
    {
        #region Fields
    
        public static GameManager Current;
    
        public Board board;
        public Canvas canvas;
    
        //players
        public const int MaxPlayers = 5;
        public List<Color> DefaultColors = new List<Color>(MaxPlayers);
        [Range(2, MaxPlayers), OnValueChanged("PlayersCountValueChanged")]
        public int playersCount = 2;
        [TableList] public List<Player> Players = new List<Player>();
        public List<PlayerUI> playerUIs;

        private int currentPayerIndex = -1;
    
        [SerializeField]
        private GameObject gameOverObj;

        [SerializeField] 
        private CreatePlayersUI playersUI;
    
        [Header("Buttons Tile")]
        [SerializeField] private Button pullTileButton;
        [SerializeField] private Button rotateTileButton;
        [SerializeField] private Button placeTileButton;
        [SerializeField] private Button redrawButton;
        [Header("Buttons Meeple")]
        [SerializeField] private Button pullMeepleButton;
        [SerializeField] private Image pullMeepleImage;
        [SerializeField] private Button placeMeeple;
        [SerializeField] private Button cancelMeeple;
        [SerializeField] private Button skipMeeple;

        #endregion
    
        #region Properties

        [ShowInInspector, ReadOnly] 
        public Player CurrentPlayer { get; private set; }

        private TurnState TurnState { get; set; }

        private bool GameOver { get; set; }

        #endregion

        #region Inspector Methods

        [Button("Finish game")]
        private void FinishGame()
        {
            EndGame();
        }
  
        [OnInspectorInit]
        private void OnGUI()
        {
            if (DefaultColors.Count < MaxPlayers)
            {
                DefaultColors.Add(Color.yellow);
                DefaultColors.Add(Color.red);
                DefaultColors.Add(Color.green);
                DefaultColors.Add(Color.blue);
                DefaultColors.Add(Color.black);
            }
        
            //CreatePlayers();
        }

        private void PlayersCountValueChanged()
        {
            /*
        int currentPlayersCount = Players.Count;
        
        if (currentPlayersCount < playersCount)
        {
            for (int i = Players.Count; i < playersCount; i++)
            {
                Players.Add(new Player("Player " + i, DefaultColors[i], playerUIs[i]));
                playerUIs[i].gameObject.SetActive(true);
            }
        }
        else if(currentPlayersCount > playersCount)
        {
            for (int i = playersCount; i < Players.Count; i++)
            {
                playerUIs[i].gameObject.SetActive(false);
                Players.RemoveAt(i);
            }
        }*/
        }

        #endregion

        #region Unity Methods

        private void Awake()
        {
            Current = this;
        
            board.Initialize();
        
            Tile.Initialize();
            CardDeck.Initialize();
        }

        private void Start()
        {
            AudioManager.PlayMusic("Main theme");

            if (LobbyManager.InLobby)
            {
                try
                {
                    Destroy(playersUI.gameObject);
                    StartGame(LobbyManager.CurrentLobby.Players.Count,
                        LobbyManager.CurrentLobby.Players.Select(
                            l => l.Data["DisplayName"].Value).ToList());
                }
                catch (Exception exception)
                {
                    Debug.Log($"Error joining lobby : {exception} ");
                }
            }
        }

        #endregion

        #region Mathods
    
        public void StartGame(int playerCount, List<string> names)
        {
            playersCount = playerCount;
            CreatePlayers(playersCount, names);
        
            GameOver = false;
            StartCoroutine(Gameplay());
        }

        public void MoveToNextState()
        {
            if (TurnState == TurnState.Over)
            {
                TurnState = TurnState.Started;
            }
            else
            {
                TurnState++;
            }
        }
    
        private void CreatePlayers(int playersCount, List<String> names)
        {
            Players.Clear();
        
            for (int i = 0; i < playersCount; i++)
            {
                Players.Add(new Player(names[i], DefaultColors[i], playerUIs[i]));
                playerUIs[i].gameObject.SetActive(true);
            }

            for (int i = MaxPlayers - 1; i >= playersCount; i--)
            {
                playerUIs[i].gameObject.SetActive(false);
            }
        }

        private IEnumerator Gameplay()
        {
            OnGameStart();
        
            while (!board.Deck.IsEmpty && !GameOver)
            {
                //1. Start new turn
                StartNewTurn();
            
                //2.1 Wait for a tile
                yield return new WaitUntil((() => TurnState.Equals(TurnState.WaitingForTile)));
                TilePlacement();
            
                //2.2 Wait for the tile placement
                yield return new WaitUntil((() => TurnState.Equals(TurnState.TilePlaced)));

                //checking for the tile in case the player skipped the meeple
                if (!CurrentPlayer.HasMeeples || board.currentTileObject == null)
                {
                    TurnState = TurnState.MeeplePlaced;
                }
                else
                {
                    TilePlaced();
                }
            
                //3.1 Wait for a meeple
                yield return new WaitUntil((() => TurnState.Equals(TurnState.WaitingForMeeple) ||
                                                  TurnState.Equals(TurnState.MeeplePlaced) ));
            
                if (TurnState == TurnState.WaitingForMeeple)
                {
                    MeeplePlacement();
                
                    //3.2 Wait for the meeple placement
                    yield return new WaitUntil((() => TurnState.Equals(TurnState.MeeplePlaced)));
                
                    MeeplePlaced();
                }
                else
                {
                    MeepleSkipped();
                }
            
                board.Deselect();
                CurrentPlayer.PlayerUI.Deselect();
            
                //4. Score
                board.Score();

                MoveToNextState();
            }

            EndGame();
        }

        private void OnGameStart()
        {
            pullTileButton.gameObject.SetActive(true);
            rotateTileButton.gameObject.SetActive(false);
            placeTileButton.gameObject.SetActive(false);
            redrawButton.gameObject.SetActive(false);
        
            pullMeepleButton.gameObject.SetActive(false);
            placeMeeple.gameObject.SetActive(false);
            cancelMeeple.gameObject.SetActive(false);
            skipMeeple.gameObject.SetActive(false);

            TurnState = TurnState.Over;
            CurrentPlayer = Players.First();
        }
    
        private void StartNewTurn()
        {
            if (TurnState != TurnState.Over) return;
        
            CurrentPlayer = GetNextPlayer();
            CurrentPlayer.PlayerUI.Select();

            pullTileButton.gameObject.SetActive(true);

            /*
        rotateTileButton.interactable = false;
        placeTileButton.interactable = false;
        redrawButton.interactable = false;
        pullMeepleButton.interactable = false;
        placeTileButton.interactable = false;
        cancelMeeple.interactable = false;
        skipMeeple.interactable = false;*/
        
            MoveToNextState();
        }
    
        private Player GetNextPlayer()
        {
            currentPayerIndex++;
            currentPayerIndex %= playersCount;
        
            var nextPlayer = Players[currentPayerIndex];

            return nextPlayer;
        }
    
        private void EndGame()
        {
            GameOver = true;

            PanZoom.Current.disabled = true;
        
            gameOverObj.SetActive(true);
        
            board.ScoreEndGame();

            Players = Players.OrderByDescending(x => x.Score).ToList();
        
            Debug.Log("Game over!", false);

            for (int i = 0; i < Players.Count; i++)
            {
                Debug.Log(Players[i].Name + " - " + Players[i].Score, false);
            }

            AudioManager.PlaySound("Winning");
        }    

        #endregion

        #region Buttons OnClick
    
        private void TilePlacement()
        {
            pullTileButton.gameObject.SetActive(false);

            rotateTileButton.gameObject.SetActive(true);
            placeTileButton.gameObject.SetActive(true);
            redrawButton.gameObject.SetActive(true);
        
            /*
        pullMeepleButton.interactable = false;
        placeMeeple.interactable = false;
        cancelMeeple.interactable = false;
        skipMeeple.interactable = false;*/
        }

        private void TilePlaced()
        {
            //pullTileButton.interactable = false;
        
            rotateTileButton.gameObject.SetActive(false);
            placeTileButton.gameObject.SetActive(false);
            redrawButton.gameObject.SetActive(false);
        
            pullMeepleButton.gameObject.SetActive(true);
            pullMeepleImage.color = CurrentPlayer.Color;
        
            /*
        placeTileButton.interactable = false;
        cancelMeeple.interactable = false;*/
        
            skipMeeple.gameObject.SetActive(true);
        }

        private void MeepleSkipped()
        {
            rotateTileButton.gameObject.SetActive(false);
            placeTileButton.gameObject.SetActive(false);
            redrawButton.gameObject.SetActive(false);
        
            pullMeepleButton.gameObject.SetActive(false);
            cancelMeeple.gameObject.SetActive(false);
            skipMeeple.gameObject.SetActive(false);
        }
    
        private void MeeplePlacement()
        {
            /*
        pullTileButton.interactable = false;
        rotateTileButton.interactable = false;
        placeTileButton.interactable = false;
        redrawButton.interactable = false;*/
        
            pullMeepleButton.gameObject.SetActive(false);
        
            placeMeeple.gameObject.SetActive(true);
            cancelMeeple.gameObject.SetActive(true);
        
            skipMeeple.gameObject.SetActive(false);
        }
    
        private void MeeplePlaced()
        {
            /*
        pullTileButton.interactable = false;
        rotateTileButton.interactable = false;
        placeTileButton.interactable = false;
        redrawButton.interactable = false;
        pullMeepleButton.interactable = false;*/
        
            placeMeeple.gameObject.SetActive(false);
            cancelMeeple.gameObject.SetActive(false);
        
            //skipMeeple.interactable = false;
        }

        public void Menu()
        {
            SceneManager.LoadSceneAsync("MenuScene");
        }

        #endregion
    }

    public enum TurnState
    {
        Started,
        WaitingForTile,
        TilePlaced,
        WaitingForMeeple,
        MeeplePlaced,
        Over
    }
}