using System;
using System.Collections;
using System.Collections.Generic;
using Managers;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreatePlayersUI : MonoBehaviour
{
    public Button lessButton;
    public Button moreButton;
    public TextMeshProUGUI playersCountText;

    public List<Transform> playerNames;
    private List<TMP_InputField> playerNameTextInput = new List<TMP_InputField>();

    private int playerCount = 2;

    private void Start()
    {
        playersCountText.text = playerCount.ToString();
        lessButton.gameObject.SetActive(false);
        
        for (int i = 0; i < GameManager.MaxPlayers; i++)
        {
            var player = playerNames[i];
            TMP_InputField inputField = player.Find("NameText").GetComponent<TMP_InputField>();
            playerNameTextInput.Add(inputField);
            
            //todo replace the find calls with something else like editor assignments
            player.Find("Color").Find("Color icon").GetComponent<Image>().color 
                = GameManager.Current.DefaultColors[i];
            
            player.gameObject.SetActive(false);
        }
        
        UpdatePlayers();
    }

    public void IncreasePlayerCount()
    {
        playerCount++;
        playersCountText.text = playerCount.ToString();
        if (playerCount >= GameManager.MaxPlayers)
        {
            moreButton.gameObject.SetActive(false);
        }

        lessButton.gameObject.SetActive(true);
        
        UpdatePlayers();
    }

    public void DecreasePlayerCount()
    {
        playerCount--;
        playersCountText.text = playerCount.ToString();
        if (playerCount <= 2)
        {
            lessButton.gameObject.SetActive(false);
        }
        
        moreButton.gameObject.SetActive(true);
        
        UpdatePlayers();
    }
    
    public void StartGame()
    {
        List<string> names = new List<string>();
        for (var i = 0; i < playerCount; i++)
        {
            var inputField = playerNameTextInput[i];
            
            if (inputField.text.IsNullOrWhitespace())
            {
                names.Add("Player " + i);
            }
            else
            {
                names.Add(inputField.text);
            }
        }
        
        GameManager.Current.StartGameLocal(playerCount, names);
        
        Destroy(gameObject);
    }

    private void UpdatePlayers()
    {
        foreach (var player in playerNames)
        {
            player.gameObject.SetActive(false);
        }
        
        for (int i = 0; i < playerCount; i++)
        {
            playerNames[i].gameObject.SetActive(true);
        }
    }
}
