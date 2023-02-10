using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.UI;

public class OnlineOptionsUI : MonoBehaviour
{
    public GameObject globalLobbiesWindow;
    public GameObject linkWindow;
    public GameObject newLobbyWindow;
    
    //buttons to bring up UI
    public void OptionGlobal()
    {
        globalLobbiesWindow.SetActive(!globalLobbiesWindow.activeSelf);
    }

    public void OptionLink()
    {
        linkWindow.SetActive(!linkWindow.activeSelf);
    }

    public void OptionCreate()
    {
        newLobbyWindow.SetActive(!newLobbyWindow.activeSelf);
    }
}
