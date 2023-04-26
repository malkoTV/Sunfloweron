using System;
using TMPro;
using Unity.Services.Friends.Models;
using UnityEngine;
using UnityEngine.UI;

public class FriendRequestUI : MonoBehaviour
{
    private Member member;
    
    public Image IconImage;
    public TextMeshProUGUI NameText;
    public Button AcceptButton;
    public Button DeclineButton;

    private Action<string> approveAction;
    private Action<string> declineAction;
    
    public void Initialize(Member member, Action<string> onAccept, Action<string> onDecline)
    {
        this.member = member;
        
        //IconImage.sprite = profilePicture;
        NameText.text = member.Profile.Name;
        approveAction = onAccept;
        declineAction = onDecline;
    }

    public void ApproveButton_OnClick()
    {
        approveAction?.Invoke(member.Id);
    }

    public void DeclineButton_OnCLick()
    {
        declineAction?.Invoke(member.Id);
    }
}
