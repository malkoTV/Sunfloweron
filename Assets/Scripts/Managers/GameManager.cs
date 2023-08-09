using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gameplay;
using Sirenix.OdinInspector;
using TMPro;
using Tools;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport;
using Unity.Services.Leaderboards;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Debug = Carcassonne.Debug;
using Player = Gameplay.Player;

namespace Managers
{
    public class GameManager : NetworkBehaviour
    {
        #region Fields
    
        public static GameManager Current;

        public Button debugButton;
        public bool debugMode;

        public GameObject boardPrefab;
        public Board board;
        public NetworkObject boardNetworkObject;
        public Canvas canvas;
        public CreatePlayersUI createPlayersUI;
        public EndGameUI endGameUI;
        [FormerlySerializedAs("vertexIndicator")] public VertexTypeIndicator vertexTypeIndicator;

        public static SaveData CurrentSave;
        public static bool newGame;

        private bool connecting = true;

        private Coroutine gameplay;

        //players
        public const int MaxPlayers = 5;
        public List<Color> DefaultColors = new List<Color>(MaxPlayers);
        [Range(2, MaxPlayers), OnValueChanged("PlayersCountValueChanged")]
        public int playersCount = 2;
        [TableList] public List<Player> Players = new List<Player>();
        public List<PlayerUI> playerUIs;

        public int currentPayerIndex = -1;
    
        [SerializeField]
        private GameObject gameOverObj;

        [Header("Buttons Tile")] [SerializeField]
        private TextMeshProUGUI cardsLeftText;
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
            if (board.IsOnline)
            {
                EndGame_ServerRpc();
            }
            else
            {
                EndGame();
            }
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
        
            //CreatePlayersLocal();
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

        private async void Awake()
        {
            Current = this;

            #if UNITY_WEBGL
            CardDeck.Initialize();

            board = Instantiate(boardPrefab).GetComponent<Board>();
            board.Initialize();
            board.vertexTypeIndicator = vertexTypeIndicator;
            
            board.IsOnline = LobbyManager.InLobby;
            
            InitializeButtons();
            DisableAllButtons();
            return;
            #endif
            
            localPlayer = new LocalPlayer("", 0, false, "LocalPlayer");

            LobbyManager.CurrentLobbyRefreshed += OnCurrentLobbyRefreshed;
            LobbyManager.LobbyConnectionLost += OnConnectionLost;
            LobbyManager.LobbyConnectionFound += OnConnectionFound;
            
            NetworkManager.OnClientDisconnectCallback += OnClientDisconnected;
            NetworkManager.OnClientConnectedCallback += OnClientReconnected;
            NetworkManager.OnTransportFailure += ConfirmedExit;
            
            CardDeck.Initialize();

            board = Instantiate(boardPrefab).GetComponent<Board>();
            board.Initialize();
            board.vertexTypeIndicator = vertexTypeIndicator;
            
            board.IsOnline = LobbyManager.InLobby;
            
            InitializeButtons();
            DisableAllButtons();
        }

        private void Start()
        {
            
#if !UNITY_EDITOR
            debugButton.gameObject.SetActive(false);
#endif
            AudioManager.PlayMusic("Main theme");

            if (!board.IsOnline)
            {
                if (newGame)
                {
                    createPlayersUI.gameObject.SetActive(true);
                }
                else
                {
                    LoadSavedGame(CurrentSave);
                }
            }
        }

        private void Update()
        {
            #if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.E))
            {
                FinishGame();
            }
            #endif
            #if !UNITY_WEBGL
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Menu();
            }
            #endif
        }

        private async void OnDisable()
        {
            #if UNITY_WEBGL
            return;
            #endif
            
            if (CurrentSave != null)
            {
                SavingSystem.Save(CurrentSave);
                Debug.Log("Saved game");
            }

            CurrentSave = null;

            Player.idGen = 100;

            NetworkManager.OnClientDisconnectCallback -= OnClientDisconnected;
            NetworkManager.OnClientConnectedCallback -= OnClientReconnected;
            
            LobbyManager.CurrentLobbyRefreshed -= OnCurrentLobbyRefreshed;
            LobbyManager.LobbyConnectionLost -= OnConnectionLost;
            LobbyManager.LobbyConnectionFound -= OnConnectionFound;

            if (board.IsOnline)
            {
                if (NetworkManager.Singleton != null)
                {
                    await LobbyManager.LeaveLobbyAsync();
                    Debug.Log("Leaving the Lobby OnDisable (NetworkManager != null)");
                }
            }
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
        }

        #endregion

        private IEnumerator CleanAndExit()
        {
            NetworkManager.Singleton.Shutdown();
            Debug.Log("Shutting down the NetworkManager");
            yield return new WaitWhile(() => NetworkManager.ShutdownInProgress);
            ExitGame();
        }
        
        #region Online Multiplayer

        // This has an ID that's not necessarily the OwnerClientId,
        // since all clients will see all spawned objects regardless of ownership.
        private PlayerData localUserData;
        
        LocalPlayer localPlayer;
        
        [SerializeField]
        private NetworkedDataStore dataStore = default;
        
        public static int expectedPlayerCount; // Used by the host, but we can't call the RPC until the network connection completes.
        public int currentPlayerCount;
        private bool hasConnected = false;

        private int timeout = 10;
        
        public Action onConnectionVerified;
        public Action OnGameStart;
        public Action onGameEnd;

        public override void OnNetworkSpawn() 
        {
            if (LobbyManager.InLobby)
            {
                try
                {
                    Destroy(createPlayersUI.gameObject);

                    localUserData = new PlayerData("", NetworkManager.Singleton.LocalClientId);

                    boardNetworkObject = board.GetComponent<NetworkObject>();
                    connecting = true;
                    VerifyConnection_ServerRpc(localUserData.id);
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Error joining lobby : {exception} ");
                    
                    string str = LocalizationSettings.StringDatabase
                        .GetLocalizedString("StringTable",
                            "lobby_failed");
                    ConfirmationDialog.InitializeOK_Static(str, ExitGame);
                }
            }
        } 
        
        private void OnConnectionVerified()
        {
            //todo this is the place to set the ping pong
        }
        
        private void OnGameBegin()
        {
            
        }

        private void OnGameEnd()
        {
            
        }

        /// <summary>
        /// To verify the connection, invoke a server RPC call that then invokes a client RPC call. After this, the actual setup occurs.
        /// </summary>
        [ServerRpc(RequireOwnership = false)]
        private void VerifyConnection_ServerRpc(ulong clientId)
        {
            Debug.Log("VerifyConnection_ServerRpc. Client ID = " + clientId);
            VerifyConnection_ClientRpc(clientId);

            // While we could start pooling symbol objects now, incoming clients would be flooded with the Spawn calls.
            // This could lead to dropped packets such that the InGameRunner's Spawn call fails to occur, so we'll wait until all players join.
            // (Besides, we will need to display instructions, which has downtime during which symbol objects can be spawned.)
        }
        
        [ClientRpc]
        private void VerifyConnection_ClientRpc(ulong clientId)
        {
            Debug.Log("VerifyConnection_ClientRpc. Client ID = " + clientId);
            
            if (clientId == localUserData.id)
            {
                Debug.Log("VerifyConnection_ClientRpc. In the IF -> clientId == localUserData.id");
                VerifyConnectionConfirm_ServerRpc(localUserData);
            }
        }

        /// <summary>
        /// Once the connection is confirmed, spawn a player cursor and check if all players have connected.
        /// </summary>
        [ServerRpc(RequireOwnership = false)]
        private void VerifyConnectionConfirm_ServerRpc(PlayerData clientData)
        {
            dataStore.AddPlayer(clientData.id, clientData.name);
            
            // The game will begin at this point, or else there's a timeout for booting any unconnected players.
            bool areAllPlayersConnected = dataStore.GetPlayersCount() >= expectedPlayerCount;
            
            Debug.Log("VerifyConnectionConfirm_ServerRpc. Client Data = " + clientData.id);
            VerifyConnectionConfirm_ClientRpc(clientData.id, areAllPlayersConnected);
        }

        [ClientRpc]
        private void VerifyConnectionConfirm_ClientRpc(ulong clientId, bool canBeginGame)
        {
            Debug.Log("VerifyConnectionConfirm_ClientRpc. Client id = " + clientId + " canBeginGame=" + canBeginGame);
            
            if (clientId == localUserData.id)
            {
                onConnectionVerified?.Invoke();
                hasConnected = true;
            }

            if (canBeginGame && hasConnected)
            {
                timeout = -1;
                connecting = false;
                currentPlayerCount = LobbyManager.CurrentLobby.Players.Count;
                OnGameStart?.Invoke();
                StartGameOnline();
            }
        }

        private void OnCurrentLobbyRefreshed(Lobby lobby, bool isHost)
        {
            if (connecting) return;
            
            // if a client suddenly disconnected -> wait
            // if the server-client suddenly disconnected -> auto ownership transfer
            // then lobby is DEFINITELY not null & we can do the host checks
            
            if (lobby == null)
            {
                // if a client can't find a lobby
#pragma warning disable 4014
                OnConnectionLost();
#pragma warning restore 4014
                return;
            }
            
            /*
            if (lobby.Players.Count < 2)
            {
                //quit the game because there are not enough players
                string str = LocalizationSettings.StringDatabase
                    .GetLocalizedString("StringTable",
                        "not_enough_players");
                ConfirmationDialog.InitializeOK_Static(str, ConfirmedExit);
            }*/
        }

        private void OnClientDisconnected(ulong id)
        {
            // pause the game (UI will cover & prevent actions)
            // start the waiting timer -> on finished action
            // on finished -> update expected players count
            
            Timer timer = gameObject.AddComponent<Timer>();
            
            //dim the UI of the disconnected client
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "waiting_reconnect_client");
            timer.Initialize(str, LobbyManager.ReconnectionInterval, 
                () =>
                {
                    TimerUI.HideTimer_Static();
                    Destroy(timer);
                    
                    if (!NetworkManager.Singleton.IsListening)
                    {
                        //todo host migration is not supported by Lobby 1.0.3
                        //quit the game because there are not enough players
                        string str = LocalizationSettings.StringDatabase
                            .GetLocalizedString("StringTable",
                                "host_left");
                        ConfirmationDialog.InitializeOK_Static(str, ExitGame);
                    }
                    else
                    {
                        string str = LocalizationSettings.StringDatabase
                            .GetLocalizedString("StringTable",
                                "client_disconnected");
                        ConfirmationDialog.InitializeOK_Static(str, null);
                    
                        if (IsServer)
                        {
                            var connectedIDs = NetworkManager.Singleton.ConnectedClients.Keys;
                            var iDs = connectedIDs.ToList();
                            iDs.Remove(id);
                            UpdatePlayers_ClientRpc(iDs.ToArray());
                        }
                    }
                });
            timer.Begin();
            TimerUI.ShowTimer_Static(timer);
            
            /*
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "client_disconnected");
            ConfirmationDialog.InitializeOK_Static(str, null);

            if (IsServer)
            {
                var connectedIDs = NetworkManager.Singleton.ConnectedClients.Keys;
                var iDs = connectedIDs.ToList();
                iDs.Remove(id);
                UpdatePlayers_ClientRpc(iDs.ToArray());
            }*/
        }

        private void OnClientReconnected(ulong id)
        {
            // unpause the game (hide the timer UI)
            GetComponent<Timer>()?.Stop();
            TimerUI.HideTimer_Static();
        }

        private void OnConnectionLost()
        {
            LobbyManager.PeriodicallyReconnectToLobby();
            
            // pause the game (UI will cover & prevent actions)
            
            // try to reconnect for 30 seconds
            // if failed -> display an error
            // exit gameplay scene (after "ok")
            
            Timer timer = gameObject.AddComponent<Timer>();
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "waiting_reconnect_local");
            timer.Initialize(str, LobbyManager.ReconnectionInterval, () =>
            {
                TimerUI.HideTimer_Static();
                string str = LocalizationSettings.StringDatabase
                    .GetLocalizedString("StringTable",
                        "connection_not_found");
                ConfirmationDialog.InitializeOK_Static(str, ExitGame);
                Destroy(timer);
            });
            timer.Begin();
            TimerUI.ShowTimer_Static(timer);
            
            /*
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "connection_not_found");
            ConfirmationDialog.InitializeOK_Static(str, ConfirmedExit);*/
        }

        private void OnConnectionFound()
        {
            // unpause the game (hide the timer UI)
            GetComponent<Timer>()?.Stop();
            TimerUI.HideTimer_Static();
        }
        
        [ClientRpc]
        private void UpdatePlayers_ClientRpc(ulong[] connectedIDs)
        {
            List<Player> connectedPlayers = new List<Player>(connectedIDs.Length);
            List<Player> disconnectedPlayers = new List<Player>(connectedIDs.Length);
            foreach (var player in Players)
            {
                if (connectedIDs.Contains(player.ID))
                {
                    connectedPlayers.Add(player);
                }
                else
                {
                    disconnectedPlayers.Add(player);
                }
            }

            if (connectedPlayers.Count < 2)
            {
                //quit the game because there are not enough players
                string str = LocalizationSettings.StringDatabase
                    .GetLocalizedString("StringTable",
                        "not_enough_players");
                ConfirmationDialog.InitializeOK_Static(str, ExitGame);
                return;
            }
            
            foreach (var player in disconnectedPlayers)
            {
                player.PlayerUI.gameObject.SetActive(false);
                if (currentPayerIndex == Players.IndexOf(player))
                {
                    ForceEndTurn();
                }
            }

            Players = connectedPlayers;
        }
        
        #endregion

        #region Methods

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
    
        private void CreatePlayersLocal(int playersCount, List<String> names)
        {
            Players.Clear();
        
            for (int i = 0; i < playersCount; i++)
            {
                Player player = new Player(names[i], DefaultColors[i], playerUIs[i]);
                Players.Add(player);
                playerUIs[i].gameObject.SetActive(true);
            }

            for (int i = MaxPlayers - 1; i >= playersCount; i--)
            {
                playerUIs[i].gameObject.SetActive(false);
            }
        }
        
        public void BindPlayersOnline(ulong[] ids)
        {
            for (int i = 0; i < Players.Count; i++)
            {
                Players[i].ID = ids[i];
            }
            
            Debug.Log("Binding players");
        }
        
        [ServerRpc]
        private void BindPlayers_ServerRpc()
        {
            BindPlayers_ClientRpc(NetworkManager.Singleton.ConnectedClientsIds.ToArray());
        }

        [ClientRpc]
        private void BindPlayers_ClientRpc(ulong[] ids)
        {
            BindPlayersOnline(ids);
        }

        public void LoadSavedGame(SaveData save)
        {
            playersCount = save.playerNames.Count;
            CreatePlayersLocal(playersCount, save.playerNames);
            
            save.Load(board);

            TurnState = TurnState.Over;
        
            GameOver = false;
            currentPayerIndex = save.lastPlayerID;
            gameplay = StartCoroutine(LocalGameplay());
        }

        public void StartGameLocal(int playerCount, List<string> names)
        {
            playersCount = playerCount;
            CreatePlayersLocal(playersCount, names);

            #if UNITY_WEBGL
            CurrentSave = new SaveData();
            #endif
            
            CurrentSave.playerNames = names;

            GameOver = false;

            TurnState = TurnState.Over;
            gameplay = StartCoroutine(LocalGameplay());
        }

        public void StartGameOnline()
        {
            playersCount = LobbyManager.CurrentLobby.Players.Count;
            CreatePlayersLocal(playersCount, LobbyManager.CurrentLobby.Players.Select(
                l => l.Data["DisplayName"].Value).ToList());
            
            //notify board
            GameOver = false;
            
            if (IsServer)
            {
                BindPlayers_ServerRpc();
                Debug.Log("Begin game fires on SERVER ClientID" + OwnerClientId);
                gameplay = StartCoroutine(OnlineGameplay());
            }
        }
        
        private IEnumerator LocalGameplay()
        {
            while (!board.Deck.IsEmpty && !GameOver)
            {
                if (debugMode)
                {
                    board.ShowGraphs();
                }
                
                //1. Start new turn
                StartNewTurn();
            
                //2.1 Wait for a tile
                yield return new WaitUntil((() => TurnState.Equals(TurnState.WaitingForTile)));
                TilePlacement();
            
                //2.2 Wait for the tile placement
                yield return new WaitUntil((() => TurnState.Equals(TurnState.TilePlaced)));
                CurrentSave.AddTile(CurrentPlayer, board.currentTile);
                if (debugMode)
                {
                    board.ShowGraphs();
                }

                //checking for the tile in case the player skipped the meeple
                if (!CurrentPlayer.HasMeeples || board.currentTileObject == null)
                {
                    TurnState = TurnState.MeeplePlaced;
                }
                else
                {
                    TilePlaced(CurrentPlayer.Color);
                    board.currentTile.ShowAvailableVertices();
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
                    if (board.currentMeeple != null)
                    {
                        CurrentSave.AddMeeple(board.currentMeeple);
                    }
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
        
        private IEnumerator OnlineGameplay()
        {
            Debug.Log("Starting Gameplay Online");
            
            TurnState = TurnState.Over;
            CurrentPlayer = Players.First();
        
            while (!board.Deck.IsEmpty && !GameOver)
            {
                //1. Start new turn
                NewTurn_ServerRpc();
            
                //2.1 Wait for a tile
                yield return new WaitUntil((() => TurnState.Equals(TurnState.WaitingForTile)));
                
                OnTilePlacement_ServerRpc();
            
                //2.2 Wait for the tile placement
                yield return new WaitUntil((() => TurnState.Equals(TurnState.TilePlaced)));

                //checking for the tile in case the player skipped the meeple
                if (!CurrentPlayer.HasMeeples || board.currentTileObject == null)
                {
                    TurnState = TurnState.MeeplePlaced;
                }
                else
                {
                    OnTilePlaced_ServerRpc();
                }
            
                //3.1 Wait for a meeple
                yield return new WaitUntil((() => TurnState.Equals(TurnState.WaitingForMeeple) ||
                                                  TurnState.Equals(TurnState.MeeplePlaced) ));
            
                if (TurnState == TurnState.WaitingForMeeple)
                {
                    OnMeeplePlacement_ServerRpc();
                
                    //3.2 Wait for the meeple placement
                    yield return new WaitUntil((() => TurnState.Equals(TurnState.MeeplePlaced)));
                
                    OnMeeplePlaced_ServerRpc();
                }
                else
                {
                    OnMeepleSkipped_ServerRpc();
                }
            
                EndTurn_ServerRpc();
            
                //4. Score
                Score_ServerRpc();

                MoveToNextState();
            }

            EndGame_ServerRpc();
        }

        private int CurrentPlayerIdx()
        {
            return Players.IndexOf(CurrentPlayer);
        }
        
        private ClientRpcParams CurrentPlayerRpcParams()
        {
            var clientId = CurrentPlayer.ID;
            
            ClientRpcParams clientRpcParams = new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new ulong[]{clientId}
                }
            };

            return clientRpcParams;
        }
        
        private Player GetNextPlayer()
        {
            currentPayerIndex++;
            currentPayerIndex %= playersCount;
        
            var nextPlayer = Players[currentPayerIndex];

            return nextPlayer;
        }
        
        private Player GetPrevPlayer()
        {
            if (currentPayerIndex == 0)
            {
                currentPayerIndex = Players.Count - 1;
            }
            else
            {
                currentPayerIndex--;
                currentPayerIndex %= playersCount;
            }
        
            var nextPlayer = Players[currentPayerIndex];

            return nextPlayer;
        }

        public Player GetPlayerByID(ulong playerId)
        {
            return Players.Find(x => x.ID == playerId);
        }

        private void StartNewTurn()
        {
            if (TurnState != TurnState.Over) return;
        
            CurrentPlayer = GetNextPlayer();
            CurrentPlayer.PlayerUI.Select();

            //TurnAnnoceUI.Show_Static(CurrentPlayer.Name);
            cardsLeftText.text = board.Deck.CardsLeft.ToString();
            pullTileButton.gameObject.SetActive(true);
        
            MoveToNextState();
        }

        [ServerRpc(RequireOwnership = true)]
        private void NewTurn_ServerRpc()
        {
            if (TurnState != TurnState.Over) return;
            CurrentPlayer = GetNextPlayer();
            
            var clientId = CurrentPlayer.ID;
            Debug.Log("Changing data sync ownership. ClientID " + clientId);
            boardNetworkObject.ChangeOwnership(clientId);
            //DataSynchronizer.Current.NetworkObject.ChangeOwnership(clientId);
            
            OnNewTurn_ClientRpc(CurrentPlayerIdx());
            //set the buttons visible on the right client
            NewTurn_ClientRpc(CurrentPlayerRpcParams());

            MoveToNextState();
        }

        //method invoked on all clients
        [ClientRpc]
        private void OnNewTurn_ClientRpc(int currentPlayerIdx)
        {
            Players[currentPlayerIdx].PlayerUI.Select();
        }

        //method invoked on the client of the current player
        [ClientRpc]
        private void NewTurn_ClientRpc(ClientRpcParams clientRpcParams = default)
        {
            //TurnAnnoceUI.Show_Static(CurrentPlayer.Name);
            cardsLeftText.text = board.Deck.CardsLeft.ToString();
            pullTileButton.gameObject.SetActive(true);
        }

        private void ForceEndTurn()
        {
            //delete the unplaced cards or meeples if present
            if (board.currentTile != null)
            {
                //put back the tile
                board.TossTile();
            }

            if (board.currentMeeple != null)
            {
                //return meeple
                board.SkipMeeple();
            }

            switch (TurnState)
            {
                case TurnState.Started:
                    TurnState = TurnState.Over;
                    break;
                case TurnState.WaitingForTile:
                    TurnState = TurnState.Over;
                    break;
                case TurnState.TilePlaced:
                case TurnState.WaitingForMeeple:
                    TurnState = TurnState.MeeplePlaced;
                    break;
                case TurnState.MeeplePlaced:
                    break;
                case TurnState.Over:
                    break;
                default:
                    TurnState = TurnState.Over;
                    break;
            }
        }

        [ServerRpc(RequireOwnership = true)]
        private void OnTilePlacement_ServerRpc()
        {
            OnTilePlacement_ClientRpc(CurrentPlayerRpcParams());
        }

        [ClientRpc]
        private void OnTilePlacement_ClientRpc(ClientRpcParams clientRpcParams = default)
        {
            TilePlacement();
        }
        
        [ServerRpc(RequireOwnership = true)]
        private void OnTilePlaced_ServerRpc()
        {
            OnTilePlaced_ClientRpc(CurrentPlayer.Color, CurrentPlayerRpcParams());
        }

        [ClientRpc]
        private void OnTilePlaced_ClientRpc(Color meepleColor, ClientRpcParams clientRpcParams = default)
        {
            TilePlaced(meepleColor);
            board.currentTile.ShowAvailableVertices();
        }
        
        [ServerRpc(RequireOwnership = true)]
        private void OnMeepleSkipped_ServerRpc()
        {
            OnMeepleSkipped_ClientRpc(CurrentPlayerRpcParams());
        }

        [ClientRpc]
        private void OnMeepleSkipped_ClientRpc(ClientRpcParams clientRpcParams = default)
        {
            MeepleSkipped();
        }
        
        [ServerRpc(RequireOwnership = true)]
        private void OnMeeplePlacement_ServerRpc()
        {
            OnMeeplePlacement_ClientRpc(CurrentPlayerRpcParams());
        }

        [ClientRpc]
        private void OnMeeplePlacement_ClientRpc(ClientRpcParams clientRpcParams = default)
        {
            MeeplePlacement();
        }

        [ServerRpc(RequireOwnership = true)]
        private void OnMeeplePlaced_ServerRpc()
        {
            OnMeeplePlaced_ClientRpc(CurrentPlayerRpcParams());
        }

        [ClientRpc]
        private void OnMeeplePlaced_ClientRpc(ClientRpcParams clientRpcParams = default)
        {
            MeeplePlaced();
        }

        [ServerRpc]
        private void EndTurn_ServerRpc()
        {
            EndTurn_ClientRpc(CurrentPlayerIdx());
        }

        [ClientRpc]
        private void EndTurn_ClientRpc(int currentPlayerIdx)
        {
            board.Deselect();
            Players[currentPlayerIdx].PlayerUI.Deselect();
        }
        
        [ServerRpc]
        private void Score_ServerRpc()
        {
            //todo think of another way so it can be server auth
            Score_ClientRpc();
        }
        
        [ClientRpc]
        private void Score_ClientRpc()
        {
            board.Score();
        }

        private void SendScores(int score, bool won = false)
        {
            int gameWon = won ? 1 : 0;
            LeaderboardsService.Instance.AddPlayerScoreAsync("TotalGamesWon", gameWon);
            LeaderboardsService.Instance.AddPlayerScoreAsync("TotalScore", score);
        }
        
        private void EndGame()
        {
            GameOver = true;

            PanZoom.Current.disabled = true;
        
            board.ScoreEndGame();

            Players = Players.OrderByDescending(x => x.Score).ToList();
            
            AudioManager.PlaySound("Winning");
            endGameUI.Initialize(Players, ExitGame);
        }

        [ServerRpc]
        private void EndGame_ServerRpc()
        {
            //todo implement server auth 
            EndGame_ClientRpc();
        }

        [ClientRpc]
        private void EndGame_ClientRpc()
        {
            EndGame();

            try
            {
                Player localPlayer = Players.Find(x =>
                    x.ID == NetworkManager.Singleton.LocalClientId);

                bool won = (localPlayer == Players.First());
            
                Debug.Log("Sending scores from ID=" + NetworkManager.Singleton.LocalClientId);
                SendScores(localPlayer.Score, won);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        #endregion

        #region Buttons

        private void DisableAllButtons()
        {
            pullTileButton.gameObject.SetActive(false);
            rotateTileButton.gameObject.SetActive(false);
            placeTileButton.gameObject.SetActive(false);
            redrawButton.gameObject.SetActive(false);
        
            pullMeepleButton.gameObject.SetActive(false);
            placeMeeple.gameObject.SetActive(false);
            cancelMeeple.gameObject.SetActive(false);
            skipMeeple.gameObject.SetActive(false);
        }

        private void InitializeButtons()
        {
            pullTileButton.onClick.AddListener(delegate
            {
                OnTilePlacement();
                board.PullTile();
            });
            rotateTileButton.onClick.AddListener(delegate { board.RotateTile(); });
            placeTileButton.onClick.AddListener(delegate
            {
                rotateTileButton.interactable = false;
                placeTileButton.interactable = false;
                redrawButton.interactable = false;
                
                bool success = board.PlaceTile();
                if (success)
                {
                    OnTilePlaced();
                }
                
                rotateTileButton.interactable = true;
                placeTileButton.interactable = true;
                redrawButton.interactable = true;
            });
            redrawButton.onClick.AddListener(delegate { board.RedrawTile(); });

            pullMeepleButton.onClick.AddListener(delegate
            {
                OnMeeplePlacement();
                board.PullMeeple();
            });
            placeMeeple.onClick.AddListener(delegate
            {
                placeMeeple.interactable = false;
                cancelMeeple.interactable = false;
                
                bool success = board.PlaceMeeple();
                if (success)
                {
                    OnMeeplePlaced();
                }
                placeMeeple.interactable = true;
                cancelMeeple.interactable = true;
            });
            cancelMeeple.onClick.AddListener(delegate
            {
                OnMeepleSkipped();
                board.CancelMeeple();
            });
            skipMeeple.onClick.AddListener(delegate
            {
                OnMeepleSkipped();
                board.SkipMeeple();
            });
        }

        private void OnTilePlacement()
        {
            pullTileButton.gameObject.SetActive(false);
        }
        
        private void TilePlacement()
        {
            rotateTileButton.gameObject.SetActive(true);
            placeTileButton.gameObject.SetActive(true);
        }

        private void OnTilePlaced()
        {
            rotateTileButton.gameObject.SetActive(false);
            placeTileButton.gameObject.SetActive(false);
            redrawButton.gameObject.SetActive(false);
        }

        private void TilePlaced(Color meepleColor)
        {
            pullMeepleButton.gameObject.SetActive(true);
            pullMeepleImage.color = meepleColor;
            skipMeeple.gameObject.SetActive(true);
        }

        private void OnMeepleSkipped()
        {
            placeMeeple.gameObject.SetActive(false);
            pullMeepleButton.gameObject.SetActive(false);
            cancelMeeple.gameObject.SetActive(false);
            skipMeeple.gameObject.SetActive(false);
        }

        private void MeepleSkipped()
        {
            placeMeeple.gameObject.SetActive(false);
            cancelMeeple.gameObject.SetActive(false);
        }

        private void OnMeeplePlacement()
        {
            pullMeepleButton.gameObject.SetActive(false);
            skipMeeple.gameObject.SetActive(false);
        }
    
        private void MeeplePlacement()
        {
            placeMeeple.gameObject.SetActive(true);
            cancelMeeple.gameObject.SetActive(true);
        }

        private void OnMeeplePlaced()
        {
            placeMeeple.gameObject.SetActive(false);
            cancelMeeple.gameObject.SetActive(false);
        }
    
        private void MeeplePlaced()
        {
           
        }

        public void Menu()
        {
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "exit_game");
            ConfirmationDialog.InitializeConfirmation_Static(str, ConfirmedExit, null);
        }

        private void ConfirmedExit()
        {
            if (board.IsOnline)
            {
                GetComponent<Timer>()?.Stop();
                TimerUI.HideTimer_Static();
                LobbyManager.StopReconnecting();
                
                StartCoroutine(CleanAndExit());
            }
            else
            {
                try
                {
                    StopCoroutine(gameplay);

                    int lastPlayerId;

                    switch (TurnState)
                    {
                        //on start new turn the player index will be incremented
                        //so we have to get the previous player in some cases
                        case TurnState.TilePlaced:
                        case TurnState.WaitingForMeeple:
                        case TurnState.MeeplePlaced:
                        case TurnState.Over:
                            lastPlayerId = (int) CurrentPlayer.ID;
                            break;
                        case TurnState.Started:
                        case TurnState.WaitingForTile:
                            lastPlayerId = (int) GetPrevPlayer().ID;
                            break;
                        default:
                            lastPlayerId = (int) CurrentPlayer.ID;
                            break;
                    }

                    CurrentSave.lastPlayerID = lastPlayerId;
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                }
                
                ExitGame();
            }
        }
        
        public void ExitGame()
        {
            SceneManager.LoadSceneAsync("MenuScene");
        }

        #endregion

        #region Debug
        
        public void DebugMode()
        {
            if (debugMode)
            {
                debugMode = false;
                board.HideGraphs();
            }
            else
            {
                debugMode = true;
                board.ShowGraphs();
            }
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