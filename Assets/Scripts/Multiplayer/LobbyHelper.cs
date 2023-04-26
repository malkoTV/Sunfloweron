using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Carcassonne;
using Managers;
using ParrelSync;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Friends;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Tutorials.Core.Editor;
using UnityEngine;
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

    private LocalPlayer localPlayer;

    private readonly Dictionary<ulong, bool> _playersInLobby = new();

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
        InviteUI.JoinLobby += JoinLobby;

        roomScreen.NextClicked += OnStart;

        NetworkObject.DestroyWithScene = true;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        
        LobbyUI.LobbySelected -= SelectLobby;
        NewLobbyUI.LobbyCreated -= CreateLobby;
        InviteUI.JoinLobby -= JoinLobby;
        
        roomScreen.NextClicked -= OnStart;
        
        // We only care about this during Lobby
        if (NetworkManager.Singleton != null)
        {
            //NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnectCallback;
        }
        
        //LobbyManager.LeaveLobby();
        //if(NetworkManager.Singleton != null )NetworkManager.Singleton.Shutdown();
    }

    private void OnStart()
    {
        GameManager.expectedPlayerCount = LobbyManager.CurrentLobby.Players.Count;
        Debug.Log("Players registered: " + GameManager.expectedPlayerCount);
        NetworkManager.Singleton.SceneManager.LoadScene("GameplayScene", LoadSceneMode.Single);
        //SceneManager.LoadScene("GameplayScene", LoadSceneMode.Single);
    }

    #endregion   
    
    public async Task Login()
    {
        string serviceProfileName = "player";
#if UNITY_EDITOR
        serviceProfileName = $"{serviceProfileName}_{ClonesManager.GetCurrentProject().name}";
#endif
        await Authentication.Authenticate(serviceProfileName);
        await FriendsService.Instance.InitializeAsync();
        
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
    
    public void SetLocalUserName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Debug.Log("Empty NameText not allowed.");
            /*
            LogHandlerSettings.Instance.SpawnErrorPopup(
                "Empty NameText not allowed."); // Lobby error type, then HTTP error type.
            */
            return;
        }

        localPlayer.DisplayName.Value = name;
        PlayerPrefs.SetString(Constants.PlayerName, name);
        //SendLocalUserData();
    }
    
    private void AuthenticatePlayer()
    {
        var localId = AuthenticationService.Instance.PlayerId;
        string playerName = PlayerPrefs.GetString(Constants.PlayerName);

        if (playerName.IsNullOrEmpty())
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
            //lobby = await LobbyManager.JoinLobbyAsync(lobby.Id, "", localPlayer);
            lobby = await LobbyManager.JoinLobbyWithAllocation(lobby.Id, "", localPlayer);

            //LobbyConverters.RemoteToLocal(lobby, m_LocalLobby);
            //await JoinLobby();
            localPlayer.IsHost.ForceSet(false);
            //await BindLobby();
            
            Debug.Log("Joined Lobby " + lobby.Name);
                
            roomScreen.Initialize(lobby);
                
            globalScreen.gameObject.SetActive(false);
            roomScreen.gameObject.SetActive(true);
        }
        catch (Exception exception)
        {
            //SetGameState(GameState.JoinMenu);
            Debug.LogError($"Error joining lobby : {exception} ");
        }
    }
    
    public async void JoinLobby(string lobbyCode)
    {
        try
        {
            //var lobby = await LobbyManager.JoinLobbyAsync("", lobbyCode, localPlayer);
            var lobby = await LobbyManager.JoinLobbyWithAllocation("", lobbyCode, localPlayer);

            //LobbyConverters.RemoteToLocal(lobby, m_LocalLobby);
            //await JoinLobby();
            localPlayer.IsHost.ForceSet(false);
            //await BindLobby();
            
            Debug.Log("Joined Lobby " + lobby.Name);
                
            roomScreen.Initialize(lobby);
                
            inviteScreen.gameObject.SetActive(false);
            roomScreen.gameObject.SetActive(true);

            NetworkManager.Singleton.StartClient();
        }
        catch (Exception exception)
        {
            inviteScreen.JoinFailed();
            //SetGameState(GameState.JoinMenu);
            Debug.LogError($"Error joining lobby : {exception} ");
        }
    }

    private async void CreateLobby(LobbyData data)
    {
        using (new Load("Creating Lobby..."))
        {
            try
            {
                //var lobby = await LobbyManager.CreateLobbyAsync(data, localPlayer);
                var lobby = await LobbyManager.CreateLobbyWithAllocation(data, localPlayer);

                Debug.Log("Created Lobby " + lobby.Id);
                
                roomScreen.Initialize(lobby);
                
                createScreen.gameObject.SetActive(false);
                roomScreen.gameObject.SetActive(true);
                
                // Starting the host immediately will keep the relay server alive
                NetworkManager.Singleton.StartHost();
                
                localPlayer.IsHost.Value = true;
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                Carcassonne.Debug.ShowError("Failed creating Lobby");
            }
        }
    }
    
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnectedCallback;
            _playersInLobby.Add(NetworkManager.Singleton.LocalClientId, false);
            //UpdateInterface();
        }

        // Client uses this in case host destroys the lobby
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnectCallback;
    }
    
    private void OnClientConnectedCallback(ulong playerId)
    {
        /*
        if (!IsServer) return;

        // Add locally
        if (!_playersInLobby.ContainsKey(playerId)) _playersInLobby.Add(playerId, false);

        PropagateToClients();*/

        //UpdateInterface();
    }
    
    private void OnClientDisconnectCallback(ulong playerId)
    {
        /*
        if (IsServer)
        {
            // Handle locally
            if (_playersInLobby.ContainsKey(playerId)) _playersInLobby.Remove(playerId);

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
    
    [ServerRpc(RequireOwnership = false)]
    private void SetReadyServerRpc(ulong playerId)
    {
        /*
        _playersInLobby[playerId] = true;
        PropagateToClients();*/
        //UpdateInterface();
    }
    
    private void PropagateToClients()
    {
        foreach (var player in _playersInLobby)
        {
            UpdatePlayerClientRpc(player.Key, player.Value);
        }
    }

    [ClientRpc]
    private void UpdatePlayerClientRpc(ulong clientId, bool isReady)
    {
        /*
        if (IsServer) return;

        if (!_playersInLobby.ContainsKey(clientId))
        {
            _playersInLobby.Add(clientId, isReady);
        }
        else
        {
            _playersInLobby[clientId] = isReady;
        }
        
        //UpdateInterface();
        
        //SceneManager.LoadSceneAsync("GameplayScene");*/
    }
}