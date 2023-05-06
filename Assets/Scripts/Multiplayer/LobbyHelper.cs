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

    private LocalPlayer localPlayer;

    private readonly Dictionary<ulong, bool> playersInLobby = new();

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
        roomScreen.BackClicked += LeaveOrDeleteLobby;

        NetworkObject.DestroyWithScene = true;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        
        LobbyUI.LobbySelected -= SelectLobby;
        NewLobbyUI.LobbyCreated -= CreateLobby;
        InviteUI.JoinLobby -= JoinLobby;
        
        roomScreen.NextClicked -= OnStart;
        roomScreen.BackClicked -= LeaveOrDeleteLobby;
        
        // We only care about this during Lobby
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnectCallback;
        }
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnectedCallback;
            playersInLobby.Add(NetworkManager.Singleton.LocalClientId, false);
            //UpdateInterface();
        }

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
            lobby = await LobbyManager.JoinLobbyWithAllocation(lobby.Id, "", localPlayer);
            
            localPlayer.IsHost.ForceSet(false);
            
            Debug.Log("Joined Lobby " + lobby.Name);
                
            UpdateUI(lobby);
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
            GameType gameType = (GameType) globalScreen.typeDropdown.value;
            
            var lobby = await LobbyManager.QuickJoinLobbyAsync(localPlayer, gameType);
            
            localPlayer.IsHost.ForceSet(false);
            
            Debug.Log("Joined Lobby " + lobby.Name);
            
            UpdateUI(lobby);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Error joining lobby : {exception} ");
        }
    }
    
    public async void JoinLobby(string lobbyCode)
    {
        try
        {
            var lobby = await LobbyManager.JoinLobbyWithAllocation("", lobbyCode, localPlayer);

            localPlayer.IsHost.ForceSet(false);
            
            Debug.Log("Joined Lobby " + lobby.Name);
                
            UpdateUI(lobby);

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
                ConfirmationDialog.InitializeOK_Static(str, null);
            }
        }
    }
    
    private void LeaveOrDeleteLobby()
    {
        localPlayer.ResetState();
#pragma warning disable 4014
        if (IsServer)
        {
            LobbyManager.DeleteLobbyAsync();
        }
        else
        {
            LobbyManager.LeaveLobbyAsync();
        }
#pragma warning restore 4014
        //ResetLocalLobby();
        //m_VivoxSetup.LeaveLobbyChannel();
    }

    private void OnStart()
    {
        LobbyManager.UpdateLobbyLobbyDataAsync(
            LobbyManager.CurrentLobby.Id, 
            LobbyManager.CurrentLobby.Name, 
            LobbyManager.CurrentLobby.Players.Count);
        GameManager.expectedPlayerCount = LobbyManager.CurrentLobby.Players.Count;
        Debug.Log("Players registered: " + GameManager.expectedPlayerCount);
        NetworkManager.Singleton.SceneManager.LoadScene("GameplayScene", LoadSceneMode.Single);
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

    private void UpdateUI(Lobby lobby)
    {
        roomScreen.Initialize(lobby);
                
        createScreen.gameObject.SetActive(false);
        globalScreen.gameObject.SetActive(false);
        inviteScreen.gameObject.SetActive(false);
        
        roomScreen.gameObject.SetActive(true);
    }
}