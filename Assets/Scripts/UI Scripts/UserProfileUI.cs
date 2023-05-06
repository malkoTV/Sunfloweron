using TMPro;
using UnityEngine;

public class UserProfileUI : MonoBehaviour
{
    public TMP_InputField playerNameTextInput;
    public TMP_InputField playerIDText;

    public async void Start()
    {
        var localUser = await LobbyHelper.Instance.AwaitLocalUserInitialization();
        localUser.DisplayName.onChanged += SetNameText;
        localUser.ID.onChanged += SetIDText;

        SetIDText(localUser.ID.Value);
        SetNameText(localUser.DisplayName.Value);
        Debug.Log("User playerName " + localUser.DisplayName.Value);
    }

    public async void ChangeName(string text)
    {
        LobbyHelper.Instance.SetLocalUserName(text);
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
        GUIUtility.systemCopyBuffer = playerIDText.text;
    }
}
