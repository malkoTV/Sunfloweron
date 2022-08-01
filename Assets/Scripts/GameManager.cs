using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Debug = Carcassonne.Debug;

public class GameManager : SerializedMonoBehaviour
{
    public static GameManager current;

    private bool gameOver;
    public GameObject gameOverObj;
    
    public Board board;
    public Canvas canvas;

    public const int maxPlayers = 5;
    public List<Color> DefaultColors = new List<Color>(maxPlayers);
    [Range(2, maxPlayers), OnValueChanged("PlayersCountValueChanged")]
    public int playersCount = 2;
    [TableList] public List<Player> Players = new List<Player>();
    [SerializeField] private List<PlayerUI> playerUIs;

    [Button("Finish game")]
    private void FinishGame()
    {
        EndGame();
    }

    public TurnState turnState { get; private set; }
    
    private int playerIndex = -1;
    [ShowInInspector, ReadOnly] public Player currentPlayer { get; private set; }
    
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

    #region Inspector
  
    [OnInspectorInit]
    private void OnGUI()
    {
        if (DefaultColors.Count < maxPlayers)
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
    
    private void CreatePlayers(int playersCount, List<String> names)
    {
        Players.Clear();
        
        for (int i = 0; i < playersCount; i++)
        {
            Players.Add(new Player(names[i], DefaultColors[i], playerUIs[i]));
            playerUIs[i].gameObject.SetActive(true);
        }

        for (int i = maxPlayers - 1; i >= playersCount; i--)
        {
            playerUIs[i].gameObject.SetActive(false);
        }
    }
    
    private void Awake()
    {
        current = this;
        
        board.Initialize();
        
        Vertex.Initialize();
        Tile.Initialize();
        Meeple.Initialize();
        CardDeck.Initialize();
    }

    private void Start()
    {
        AudioManager.PlayMusic("Main theme");
    }

    public void StartGame(int playerCount, List<string> names)
    {
        playersCount = playerCount;
        CreatePlayers(playersCount, names);
        StartGameplay();
    }
    
    private void StartGameplay()
    {
        gameOver = false;
        StartCoroutine(Gameplay());
    }

    public void MoveToNextState()
    {
        if (turnState == TurnState.Over)
        {
            turnState = TurnState.Started;
        }
        else
        {
            turnState++;
        }
    }

    private IEnumerator Gameplay()
    {
        OnGameStart();
        
        while (!board.cardDeck.IsEmpty && !gameOver)
        {
            //1. Start new turn
            StartNewTurn();
            
            //2.1 Wait for a tile
            yield return new WaitForSeconds(0.01f);
            yield return new WaitUntil((() => turnState.Equals(TurnState.WaitingForTile)));
            TilePlacement();
            
            //2.2 Wait for the tile placement
            yield return new WaitForSeconds(0.01f);
            yield return new WaitUntil((() => turnState.Equals(TurnState.TilePlaced)));

            if (!currentPlayer.HasMeeples || board.currentTileObject == null)
            {
                turnState = TurnState.MeeplePlaced;
            }
            else
            {
                
                TilePlaced();
            }
            
            //3.1 Wait for a meeple
            yield return new WaitForSeconds(0.01f);
            yield return new WaitUntil((() => turnState.Equals(TurnState.WaitingForMeeple) ||
                                              turnState.Equals(TurnState.MeeplePlaced) ));
            
            if (turnState == TurnState.WaitingForMeeple)
            {
                MeeplePlacement();
                
                //3.2 Wait for the meeple placement
                yield return new WaitForSeconds(0.01f);
                yield return new WaitUntil((() => turnState.Equals(TurnState.MeeplePlaced)));
                
                MeeplePlaced();
            }
            else
            {
                MeepleSkipped();
            }

            //4. Score
            board.Score();
            
            currentPlayer.playerUI.Deselect();
            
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

        turnState = TurnState.Over;
        currentPlayer = Players.First();
    }
    
    private void StartNewTurn()
    {
        if (turnState != TurnState.Over) return;
        
        currentPlayer = GetNextPlayer();
        currentPlayer.playerUI.Select();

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
        playerIndex++;
        playerIndex %= playersCount;
        
        var nextPlayer = Players[playerIndex];

        return nextPlayer;
    }
    
    private void EndGame()
    {
        gameOver = true;

        PanZoom.current.disabled = true;
        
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

    #region Buttons
    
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
        pullMeepleImage.color = currentPlayer.Color;
        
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
