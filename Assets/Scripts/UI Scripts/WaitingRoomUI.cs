using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WaitingRoomUI : MonoBehaviour
{
    public TextMeshProUGUI lobbyNameText;
    public TMP_InputField lobbyCodeText;
    public Button nextButton;
    
    public List<TMP_InputField> playerNameInputs = new List<TMP_InputField>();

    private Lobby currentLobby;

    public void OnEnable()
    {
        LobbyManager.CurrentLobbyRefreshed += OnCurrentLobbyRefreshed;
    }

    public void Initialize(Lobby lobby)
    {
        currentLobby = lobby;

        lobbyNameText.text = lobby.Name;
        lobbyCodeText.text = lobby.LobbyCode;
        
        //todo players count change
        UpdatePlayers(lobby.Players);
    }
    
    private void OnCurrentLobbyRefreshed(Lobby lobby)
    {
        //_waitingText.text = $"Waiting on players... {lobby.Players.Count}/{lobby.MaxPlayers}";
        
        UpdatePlayers(lobby.Players);
    }
    
    private void UpdatePlayers(List<Player> players)
    {
        for (int i = 0; i < playerNameInputs.Count; i++)
        {
            if (i < players.Count)
            {
                //playerNameInputs[i].text = players[i].Data["DisplayName"].Value;
                playerNameInputs[i].text = players[i].Id;
            }
            else
            {
                playerNameInputs[i].text = "";
            }
        }
    }

    public void Next_OnClick()
    {
        SceneManager.LoadSceneAsync("GameplayScene");
    }
}
