using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Carcassonne;
using Managers;
#if UNITY_EDITOR
using ParrelSync;
#endif
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Friends;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

public class LobbyHelper : NetworkBehaviour
{
    public static LobbyHelper Instance;

    public OnlineOptionsUI optionsUI;
    public WaitingRoomUI roomScreen;
    public GlobalLobbiesUI globalScreen;
    public NewLobbyUI createScreen;
    public InviteUI inviteScreen;

    public Transform quickJoinIconTransform;
    
    private LocalPlayer localPlayer;

    //private readonly Dictionary<ulong, bool> playersInLobby = new();

    private Action<LobbyData> createLobby;

    #region Unity Methods
    
    private void Awake()
    {
        Instance = this;
        
        localPlayer = new LocalPlayer("", 0, false, "LocalPlayer");
    }

    private void Start()
    {
        LobbyManager.ResetStatics();

        LobbyUI.LobbySelected += SelectLobby;
        NewLobbyUI.LobbyCreated += CreateLobby;
        //createLobby = async (lobbyData) => await CreateLobby(lobbyData);
        //NewLobbyUI.LobbyCreated += createLobby;
        InviteUI.JoinLobby += JoinLobby;
        GlobalLobbiesUI.JoinLobby += JoinLobby;

        roomScreen.NextClicked += OnStart;
        roomScreen.BackClicked += LeaveOrDeleteLobby;

        //LobbyManager.LobbyConnectionLost += OnConnectionLost;

        NetworkObject.DestroyWithScene = true;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        
        LobbyUI.LobbySelected -= SelectLobby;
        NewLobbyUI.LobbyCreated -= CreateLobby;
        //NewLobbyUI.LobbyCreated -= createLobby;
        InviteUI.JoinLobby -= JoinLobby;
        GlobalLobbiesUI.JoinLobby -= JoinLobby;
        
        roomScreen.NextClicked -= OnStart;
        roomScreen.BackClicked -= LeaveOrDeleteLobby;
        LobbyManager.LobbyConnectionLost -= OnConnectionLost;

        // We only care about this during Lobby
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnectCallback;
        }

        if (NetworkManager != null)
        {
            if (NetworkManager.SceneManager != null)
            {
                NetworkManager.SceneManager.OnSceneEvent -= SceneManager_OnSceneEvent;
            }
        }
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnectedCallback;
            //playersInLobby.Add(NetworkManager.Singleton.LocalClientId, false);
            //UpdateInterface();
        }

        NetworkManager.SceneManager.OnSceneEvent += SceneManager_OnSceneEvent;
        // Client uses this in case host destroys the lobby
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnectCallback;
    }

    #endregion   
    
    public async Task Login()
    {
        string serviceProfileName = "player";
#if UNITY_EDITOR
        serviceProfileName = $"{serviceProfileName}_{ClonesManager.GetCurrentProject().name}";
#endif
        try
        {
            await Authentication.Authenticate(serviceProfileName);
        }
        catch (Exception e)
        {
            Debug.Log(e);
        }

        Debug.Log("Service Profile NameText " + serviceProfileName);
        Debug.Log("Player ID " + Authentication.PlayerId);

        AuthenticatePlayer();
    }
    
    public async Task<LocalPlayer> AwaitLocalUserInitialization()
    {
        while (localPlayer == null)
            await Task.Delay(100);
        return localPlayer;
    }
    
    public async void SetLocalUserName(string playerName)
    {
        if (string.IsNullOrWhiteSpace(playerName))
        {
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "name_empty");
            ConfirmationDialog.InitializeOK_Static(str, null);
            Debug.Log("Empty NameText not allowed.");
            return;
        }
        
        playerName = await AuthenticationService.Instance.UpdatePlayerNameAsync(playerName);
        localPlayer.DisplayName.Value = playerName;
    }
    
    private void AuthenticatePlayer()
    {
        var localId = AuthenticationService.Instance.PlayerId;
        string playerName = AuthenticationService.Instance.PlayerName;

        if (String.IsNullOrEmpty(playerName))
        {
            int seed = localId.GetHashCode();
            seed *= Math.Sign(seed);
            seed /= 100000;
            playerName = "Player " + seed;
        }

        localPlayer.ID.Value = localId;
        localPlayer.DisplayName.Value = playerName;
    }

    private async void SelectLobby(Lobby lobby)
    {
        try
        {
            var lobbyTask = LobbyManager.JoinLobbyWithAllocation(lobby.Id, "", localPlayer);
            Load.Show_Static(lobbyTask);
            lobby = await lobbyTask;
            
            localPlayer.IsHost.ForceSet(false);
            
            Debug.Log("Joined Lobby " + lobby.Name);
                
            UpdateUI(lobby);
            
            NetworkManager.Singleton.StartClient();
        }
        catch (Exception exception)
        {
            Debug.LogError($"Error joining lobby : {exception} ");
        }
    }

    public async void QuickJoin()
    {
        try
        {
            //GameType gameType = (GameType) globalScreen.typeDropdown.value;
            GameType gameType = GameType.Regular;
            
            var lobbyTask = LobbyManager.QuickJoinLobbyAsync(localPlayer, gameType);
            quickJoinIconTransform.gameObject.SetActive(false);
            Load.Show_Static(lobbyTask, quickJoinIconTransform.position);
            var lobby = await lobbyTask;
            
            localPlayer.IsHost.ForceSet(false);
            
            Debug.Log("Joined Lobby " + lobby.Name);
            
            UpdateUI(lobby);
            
            NetworkManager.Singleton.StartClient();
        }
        catch (Exception exception)
        {
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "no_lobbies");
            ConfirmationDialog.InitializeOK_Static(str);
            
            Debug.LogError($"Error quick joining lobby : {exception} ");
        }

        quickJoinIconTransform.gameObject.SetActive(true);
    }
    
    public async void JoinLobby(string lobbyCode)
    {
        try
        {
            var lobbyTask = LobbyManager.JoinLobbyWithAllocation("", lobbyCode, localPlayer);
            Load.Show_Static(lobbyTask);
            var lobby = await lobbyTask;

            localPlayer.IsHost.ForceSet(false);
            
            Debug.Log("Joined Lobby " + lobby.Name);
                
            UpdateUI(lobby);

            NetworkManager.Singleton.StartClient();
        }
        catch (Exception exception)
        {
            globalScreen.JoinFailed();
            //SetGameState(GameState.JoinMenu);
            Debug.LogError($"Error joining lobby : {exception} ");
        }
    }

    private async void CreateLobby(LobbyData data)
    {
        try
        {
            Task<Lobby> lobbyTask = LobbyManager.CreateLobbyWithAllocation(data, localPlayer);
            Load.Show_Static(lobbyTask);
            var lobby = await lobbyTask;
            Debug.Log("Created Lobby " + lobby.Id);
                
            UpdateUI(lobby);
                
            // Starting the host immediately will keep the relay server alive
            NetworkManager.Singleton.StartHost();
                
            localPlayer.IsHost.Value = true;
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "lobby_failed_creation");
            ConfirmationDialog.InitializeOK_Static(str);
        }
    }
    
    private void LeaveOrDeleteLobby()
    {
        localPlayer.ResetState();
#pragma warning disable 4014
        LobbyManager.LeaveOrDeleteLobbyAsync();
#pragma warning restore 4014
        //ResetLocalLobby();
        //m_VivoxSetup.LeaveLobbyChannel();
        
        Debug.Log("Left Lobby");
    }

    private async void OnStart()
    {
        try
        {
            await LobbyManager.UpdateLobbyLobbyDataAsync(
                LobbyManager.CurrentLobby.Id, 
                LobbyManager.CurrentLobby.Name, 
                LobbyManager.CurrentLobby.Players.Count);
            GameManager.expectedPlayerCount = LobbyManager.CurrentLobby.Players.Count;
            Debug.Log("Players registered: " + GameManager.expectedPlayerCount);
            NetworkManager.Singleton.SceneManager
                .LoadScene("GameplayScene", LoadSceneMode.Additive);
            //OnStart_ClientRpc();
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    private bool gameStarted;

    private async Task LoadingGameplaySceneAsync(AsyncOperation asyncOperation)
    {
        Progress<int> progress = new Progress<int>();
        LoadingScreen.Show_Static(progress);
        StartCoroutine(LoadingGameplayScene(progress, asyncOperation));
    }

    private IEnumerator LoadingGameplayScene(IProgress<int> progress, AsyncOperation op)
    {
        int index = 0;

        //yield return new WaitUntil(() => op.isDone);
        
        Debug.Log("Starting level load reporting");
        
        while (!op.isDone)
        {
            index = (int) (op.progress * 30f);
            progress?.Report(index);
            yield return null;
        }

        Debug.Log("End level load reporting. Progress value: " + index);
        
        //wait for the ping pong
        GameManager.Current.OnGameStart += OnGameStart;
        
        Debug.Log("Waiting for the game to start (Ping-Pong)");
        yield return new WaitUntil(() => gameStarted);
        Debug.Log("Game started, unloading the scene");

        // Get last Scene by index in all loaded Scenes
        var lastLoadedScene = SceneManager.GetSceneAt(0);
 
        // Unload Scene
        SceneManager.UnloadSceneAsync(lastLoadedScene);
        GameManager.Current.OnGameStart -= OnGameStart;
        gameStarted = false;

        index = 100;
        progress?.Report(index);
    }

    private void OnGameStart()
    {
        gameStarted = true;
    }

    private void SceneManager_OnSceneEvent(SceneEvent sceneEvent)
    {
        var clientOrServer = sceneEvent.ClientId == 
                             NetworkManager.ServerClientId ? "server" : "client";
        switch (sceneEvent.SceneEventType)
        {
            case SceneEventType.Load:
            {
                // This event provides you with the associated AsyncOperation
                // AsyncOperation.progress can be used to determine scene loading progression
                var asyncOperation = sceneEvent.AsyncOperation;
                // Since the server "initiates" the event we can simply just check if we are the server here
                if (IsServer)
                {
                    // Handle server side load event related tasks here
                }
                else
                {
                    // Handle client side load event related tasks here
                }     
                
                LoadingGameplaySceneAsync(asyncOperation);
                break;
            }
            // Handle client to server LoadComplete notifications
            case SceneEventType.LoadComplete:
            {
                // This will let you know when a load is completed
                // Server Side: receives thisn'tification for both itself and all clients
                if (IsServer)
                {                            
                    if (sceneEvent.ClientId == NetworkManager.LocalClientId)
                    {
                        // Handle server side LoadComplete related tasks here
                    }
                    else 
                    {
                        // Handle client LoadComplete **server-side** notifications here
                    }
                }
                else // Clients generate thisn'tification locally
                {
                    // Handle client side LoadComplete related tasks here
                }

                // So you can use sceneEvent.ClientId to also track when clients are finished loading a scene
                break;
            }
            // Handle Server to Client Load Complete (all clients finished loading notification)
            case SceneEventType.LoadEventCompleted:
            {
                // This will let you know when all clients have finished loading a scene
                // Received on both server and clients
                foreach (var clientId in sceneEvent.ClientsThatCompleted)
                {
                    // Example of parsing through the clients that completed list
                    if (IsServer)
                    {
                        // Handle any server-side tasks here
                    }
                    else
                    {
                        // Handle any client-side tasks here
                    }
                }
                break;
            }
        }
    }

    [ClientRpc]
    private void OnStart_ClientRpc()
    {
        if (!IsServer)
        {
            SceneManager.LoadScene("GameplayScene", LoadSceneMode.Single);
        }
    }
    
    private void OnClientConnectedCallback(ulong playerId)
    {
        /*
        if (!IsServer) return;

        // Add locally
        if (!playersInLobby.ContainsKey(playerId)) playersInLobby.Add(playerId, false);

        PropagateToClients();*/

        //UpdateInterface();
    }
    
    private void OnClientDisconnectCallback(ulong playerId)
    {
        /*
        if (IsServer)
        {
            // Handle locally
            if (playersInLobby.ContainsKey(playerId)) playersInLobby.Remove(playerId);

            // Propagate all clients
            RemovePlayerClientRpc(playerId);

            UpdateInterface();
        }
        else
        {
            // This happens when the host disconnects the lobby
            _roomScreen.gameObject.SetActive(false);
            _mainLobbyScreen.gameObject.SetActive(true);
            OnLobbyLeft();
        }*/
    }

    private void OnConnectionLost()
    {
        string str = LocalizationSettings.StringDatabase
            .GetLocalizedString("StringTable",
                "connection_not_found");
        ConfirmationDialog.InitializeOK_Static(str, (() =>
        {
            roomScreen.gameObject.SetActive(false);
        }));
    }

    private void UpdateUI(Lobby lobby)
    {
        roomScreen.Initialize(lobby);
                
        createScreen.gameObject.SetActive(false);
        globalScreen.gameObject.SetActive(false);
        inviteScreen.gameObject.SetActive(false);
        
        roomScreen.gameObject.SetActive(true);
    }
}