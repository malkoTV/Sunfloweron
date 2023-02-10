using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InviteUI : MonoBehaviour
{
    public TMP_InputField inviteInput;
    public TextMeshProUGUI resultText;

    public static event Action<string> JoinLobby;

    public void Join_OnClick()
    {
        resultText.gameObject.SetActive(false);
        
        string lobbyCode = inviteInput.text;
        JoinLobby?.Invoke(lobbyCode);
    }

    public void JoinFailed()
    {
        resultText.text = "Failed to join lobby";
        resultText.gameObject.SetActive(true);
    }

    private void OnDisable()
    {
        resultText.gameObject.SetActive(false);
    }
}
