using System;
using TMPro;
using UnityEngine;

public class UserProfileUI : MonoBehaviour
{
    public TMP_InputField playerNameTextInput;
    public TMP_InputField playerIDText;

    public async void Start()
    {
        try
        {
            var localUser = await LobbyHelper.Instance.AwaitLocalUserInitialization();
            localUser.DisplayName.onChanged += SetNameText;
            localUser.ID.onChanged += SetIDText;

            SetIDText(localUser.ID.Value);
            SetNameText(localUser.DisplayName.Value);
            Debug.Log("User playerName " + localUser.DisplayName.Value);
        }
        catch (Exception ex)
        {
            Debug.LogError("Not signed in");
        }
        finally
        {
            SetIDText("  ");
            SetNameText("Player");
        }
    }

    public async void ChangeName(string text)
    {
        playerNameTextInput.interactable = false;
        LobbyHelper.Instance.SetLocalUserName(text);
    }

    public void PromptChangeName()
    {
        if(!Authentication.IsSignedIn) return;
        playerNameTextInput.interactable = true;
        string oldName = playerNameTextInput.text;
        playerNameTextInput.text = oldName.Remove(oldName.IndexOf('#'));
        playerNameTextInput.Select();
    }
    
    public void Toggle()
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }

    private void SetNameText(string playerName)
    {
        playerNameTextInput.text = playerName;
    }

    private void SetIDText(string playerID)
    {
        playerIDText.text = playerID;
    }

    public void CopyPlayerID()
    {
        playerIDText.text.CopyToClipboard();
    }
}
