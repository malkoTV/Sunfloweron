using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class LobbyUI : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI typeText;
    public TextMeshProUGUI playersText;

    public Lobby Lobby;
    
    public static event Action<Lobby> LobbySelected;

    public void Initialize(Lobby lobby)
    {
        Lobby = lobby;

        try
        {
            nameText.text = lobby.Name;
            typeText.text = ((GameType)Int32.Parse(lobby.Data[Constants.GameTypeKey].Value)).ToString();
            playersText.text = $"{lobby.Players.Count}/{lobby.MaxPlayers}";
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }
    
    public void Clicked()
    {
        LobbySelected?.Invoke(Lobby);
    }
}
