using System;
using System.Collections;
using System.Collections.Generic;
using Managers;
using TMPro;
using UnityEngine;

public class UserProfileUI : MonoBehaviour
{
    public TMP_InputField playerNameTextInput;

    public async void Start()
    {
        var localUser = await LobbyHelper.Instance.AwaitLocalUserInitialization();
        localUser.DisplayName.onChanged += SetText;
        
        SetText(localUser.DisplayName.Value);
        Debug.Log("User name " + localUser.DisplayName.Value);
    }

    public void ChangeName(string text)
    {
        LobbyHelper.Instance.SetLocalUserName(text);
    }
    
    public void Toggle()
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }

    private void SetText(string text)
    {
        playerNameTextInput.text = text;
    }
}
