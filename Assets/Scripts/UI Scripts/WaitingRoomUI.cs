using System;
using System.Collections;
using System.Collections.Generic;
using Managers;
using TMPro;
using Unity.Netcode;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Debug = Carcassonne.Debug;

public class WaitingRoomUI : MonoBehaviour
{
    public TextMeshProUGUI lobbyNameText;
    public TMP_InputField lobbyCodeText;
    public Button nextButton;
    
    public List<Transform> playerNames;
    public List<TMP_InputField> playerNameInputs = new List<TMP_InputField>();

    private Lobby currentLobby;

    public event Action NextClicked;
    public event Action BackClicked;

    public void OnEnable()
    {
        LobbyManager.CurrentLobbyRefreshed += OnCurrentLobbyRefreshed;
    }

    public void OnDisable()
    {
        LobbyManager.CurrentLobbyRefreshed -= OnCurrentLobbyRefreshed;
    }

    public void Initialize(Lobby lobby)
    {
        currentLobby = lobby;

        lobbyNameText.text = lobby.Name;
        lobbyCodeText.text = lobby.LobbyCode;
        
        UpdatePlayers(lobby.Players);
    }
    
    private void OnCurrentLobbyRefreshed(Lobby lobby, bool isHost)
    {
        UpdatePlayers(lobby.Players);

        if (isHost)
        {
            if (lobby.Players.Count > 1)
            {
                //if the server -> start
                nextButton.gameObject.SetActive(true);
            }
            else if (lobby.Players.Count < 2)
            {
                nextButton.gameObject.SetActive(false);
            }
        }
    }
    
    private void UpdatePlayers(List<Player> players)
    {
        for (int i = 0; i < playerNameInputs.Count; i++)
        {
            if (i < players.Count)
            {
                playerNameInputs[i].text = players[i].Data["DisplayName"].Value;
                //playerNameInputs[i].text = players[i].Id;
                playerNames[i].gameObject.SetActive(true);
            }
            else
            {
                playerNameInputs[i].text = "";
                playerNames[i].gameObject.SetActive(false);
            }
        }
    }

    public void Next_OnClick()
    {
        NextClicked?.Invoke();
        //SceneManager.LoadSceneAsync("GameplayScene");
    }

    public void Back_OnClick()
    {
        
            string str = LocalizationSettings.StringDatabase
                .GetLocalizedString("StringTable",
                    "leave_lobby");
        ConfirmationDialog.InitializeConfirmation_Static(str, delegate
        {
            gameObject.SetActive(false);
            //LobbyManager.CurrentLobbyRefreshed -= OnCurrentLobbyRefreshed;
            BackClicked?.Invoke();
        });
    }
}
