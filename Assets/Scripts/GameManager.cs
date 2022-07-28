using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : SerializedMonoBehaviour
{
    public static GameManager current;

    private bool gameOver;
    
    public Board board;
    public Canvas canvas;

    private const int maxPlayers = 5;
    public List<Color> DefaultColors = new List<Color>(maxPlayers);
    [Range(2, maxPlayers), OnValueChanged("PlayersCountValueChanged")]
    public int playersCount = 2;
    [TableList] public List<Player> Players = new List<Player>();

    [Button("Finish game")]
    private void FinishGame()
    {
        EndGame();
    }

    public TurnState turnState { get; private set; }
    
    private int playerIndex = 0;
    [ShowInInspector, ReadOnly] public Player currentPlayer { get; private set; }
    [SerializeField] private GameObject currentPlayerUI;
    private Text currentPlayerText;
    private Image currentPlayerIcon;
    
    [Header("Buttons Tile")]
    [SerializeField] private Button pullTileButton;
    [SerializeField] private Button rotateTileButton;
    [SerializeField] private Button placeTileButton;
    [SerializeField] private Button redrawButton;
    [Header("Buttons Meeple")]
    [SerializeField] private Button pullMeepleButton;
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
        
        CreatePlayers();
    }

    private void PlayersCountValueChanged()
    {
        CreatePlayers();
    }

    #endregion
    
    private void CreatePlayers()
    {
        int currentPlayersCount = Players.Count;
        if (currentPlayersCount < playersCount)
        {
            for (int i = Players.Count; i < playersCount; i++)
            {
                Players.Add(new Player("Player " + i, DefaultColors[i]));
            }
        }
        else if(currentPlayersCount > playersCount)
        {
            for (int i = playersCount; i < Players.Count; i++)
            {
                Players.RemoveAt(i);
            }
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

        currentPlayerText = currentPlayerUI.transform.Find("Text").GetComponent<Text>();
        currentPlayerIcon = currentPlayerUI.transform.Find("Image").GetComponent<Image>();
    }

    private void Start()
    {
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
        StartGame();
        
        while (!board.cardDeck.IsEmpty && !gameOver)
        {
            //1. Start new tun
            StartNewTurn();
            
            //2.1 Wait for a tile
            yield return new WaitUntil((() => turnState.Equals(TurnState.WaitingForTile)));
            TilePlacement();
            
            //2.2 Wait for the tile placement
            yield return new WaitUntil((() => turnState.Equals(TurnState.TilePlaced)));
            TilePlaced();

            if (!currentPlayer.HasMeeples)
            {
                turnState = TurnState.MeeplePlaced;
            }
            
            //3.1 Wait for a meeple
            yield return new WaitUntil((() => turnState.Equals(TurnState.WaitingForMeeple) ||
                                              turnState.Equals(TurnState.MeeplePlaced) ));
            MeeplePlacement();
            
            //3.2 Wait for the meeple placement
            yield return new WaitUntil((() => turnState.Equals(TurnState.MeeplePlaced)));
            MeeplePlaced();

            //4. Score
            board.Score();
            
            MoveToNextState();
        }

        EndGame();
    }

    private void StartGame()
    {
        pullTileButton.interactable = false;
        rotateTileButton.interactable = false;
        placeTileButton.interactable = false;
        redrawButton.interactable = false;
        
        pullMeepleButton.interactable = false;
        placeMeeple.interactable = false;
        cancelMeeple.interactable = false;
        skipMeeple.interactable = false;

        turnState = TurnState.Over;
    }
    
    private void StartNewTurn()
    {
        if (turnState != TurnState.Over) return;
        
        currentPlayer = GetNextPlayer();
        SetPlayerUI();
        
        pullTileButton.interactable = true;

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
        var nextPlayer = Players[playerIndex];
        
        playerIndex++;
        playerIndex %= playersCount;
        
        return nextPlayer;
    }

    private void SetPlayerUI()
    {
        currentPlayerText.text = currentPlayer.Name;
        currentPlayerIcon.color = currentPlayer.Color;
    }
    
    private void EndGame()
    {
        board.ScoreEndGame();

        Players = Players.OrderByDescending(x => x.Score).ToList();

        for (int i = 0; i < Players.Count; i++)
        {
            Debug.Log((i + 1) + Players[i].Name + " " + Players[i].Score);
        }

        gameOver = true;
    }

    #region Buttons
    
    private void TilePlacement()
    {
        pullTileButton.interactable = false;

        rotateTileButton.interactable = true;
        placeTileButton.interactable = true;
        redrawButton.interactable = true;
        
        /*
        pullMeepleButton.interactable = false;
        placeMeeple.interactable = false;
        cancelMeeple.interactable = false;
        skipMeeple.interactable = false;*/
    }

    private void TilePlaced()
    {
        //pullTileButton.interactable = false;
        
        rotateTileButton.interactable = false;
        placeTileButton.interactable = false;
        redrawButton.interactable = false;
        
        pullMeepleButton.interactable = true;
        
        /*
        placeTileButton.interactable = false;
        cancelMeeple.interactable = false;*/
        
        skipMeeple.interactable = true;
    }

    private void MeeplePlacement()
    {
        /*
        pullTileButton.interactable = false;
        rotateTileButton.interactable = false;
        placeTileButton.interactable = false;
        redrawButton.interactable = false;*/
        
        pullMeepleButton.interactable = false;
        
        placeMeeple.interactable = true;
        cancelMeeple.interactable = true;
        
        skipMeeple.interactable = false;
    }
    
    private void MeeplePlaced()
    {
        /*
        pullTileButton.interactable = false;
        rotateTileButton.interactable = false;
        placeTileButton.interactable = false;
        redrawButton.interactable = false;
        pullMeepleButton.interactable = false;*/
        
        placeMeeple.interactable = false;
        cancelMeeple.interactable = false;
        
        //skipMeeple.interactable = false;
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
