using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Carcassonne;
using ParrelSync;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Tutorials.Core.Editor;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class LobbyHelper : NetworkBehaviour
{
    public static LobbyHelper Instance;

    public OnlineOptionsUI optionsUI;
    public WaitingRoomUI roomScreen;
    public GlobalLobbiesUI globalScreen;
    public NewLobbyUI createScreen;
    public InviteUI inviteScreen;

    private LocalPlayer localUser;

    #region Unity Methods
    
    private void Awake()
    {
        Instance = this;
        
        localUser = new LocalPlayer("", 0, false, "LocalPlayer");
    }

    private void Start()
    {
        LobbyManager.ResetStatics();

        LobbyUI.LobbySelected += SelectLobby;
        NewLobbyUI.LobbyCreated += CreateLobby;
        InviteUI.JoinLobby += JoinLobby;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();

        LobbyUI.LobbySelected -= SelectLobby;
        NewLobbyUI.LobbyCreated -= CreateLobby;
        InviteUI.JoinLobby -= JoinLobby;
        
        // We only care about this during Lobby
        if (NetworkManager.Singleton != null)
        {
            //NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnectCallback;
        }
    }

    #endregion   
    
    public async Task Login()
    {
        string serviceProfileName = "player";
#if UNITY_EDITOR
        serviceProfileName = $"{serviceProfileName}_{ClonesManager.GetCurrentProject().name}";
#endif
        await Authentication.Authenticate(serviceProfileName);
        
        Debug.Log("Service Profile Name " + serviceProfileName);
        Debug.Log("Player ID " + Authentication.PlayerId);

        AuthenticatePlayer();
    }
    
    public async Task<LocalPlayer> AwaitLocalUserInitialization()
    {
        while (localUser == null)
            await Task.Delay(100);
        return localUser;
    }
    
    public void SetLocalUserName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Debug.Log("Empty Name not allowed.");
            /*
            LogHandlerSettings.Instance.SpawnErrorPopup(
                "Empty Name not allowed."); // Lobby error type, then HTTP error type.
            */
            return;
        }

        localUser.DisplayName.Value = name;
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

        localUser.ID.Value = localId;
        localUser.DisplayName.Value = playerName;
    }

    private async void SelectLobby(Lobby lobby)
    {
        try
        {
            lobby = await LobbyManager.JoinLobbyAsync(lobby.Id, "", localUser);

            //LobbyConverters.RemoteToLocal(lobby, m_LocalLobby);
            //await JoinLobby();
            localUser.IsHost.ForceSet(false);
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
            var lobby = await LobbyManager.JoinLobbyAsync("", lobbyCode, localUser);

            //LobbyConverters.RemoteToLocal(lobby, m_LocalLobby);
            //await JoinLobby();
            localUser.IsHost.ForceSet(false);
            //await BindLobby();
            
            Debug.Log("Joined Lobby " + lobby.Name);
                
            roomScreen.Initialize(lobby);
                
            inviteScreen.gameObject.SetActive(false);
            roomScreen.gameObject.SetActive(true);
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
                //var lobby = await LobbyManager.CreateLobbyWithAllocation(data, localUser);
                var lobby = await LobbyManager.CreateLobbyAsync(data, localUser);

                Debug.Log("Created Lobby " + lobby.Id);
                
                roomScreen.Initialize(lobby);
                
                createScreen.gameObject.SetActive(false);
                roomScreen.gameObject.SetActive(true);

                // Starting the host immediately will keep the relay server alive
                NetworkManager.Singleton.StartHost();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                Carcassonne.Debug.ShowError("Failed creating Lobby");
            }
        }
    }
}