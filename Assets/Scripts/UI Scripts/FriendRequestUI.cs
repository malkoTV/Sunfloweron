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
    public Button BlockButton;

    private Action<string> approveAction;
    private Action<string> declineAction;
    private Action<string> blockAction;
    
    public void Initialize(Member member, Action<string> onAccept, 
        Action<string> onDecline, Action<string> onBlock)
    {
        this.member = member;
        
        //IconImage.sprite = profilePicture;
        NameText.text = member.Profile.Name;
        approveAction = onAccept;
        declineAction = onDecline;
        blockAction = onBlock;
    }

    public void ApproveButton_OnClick()
    {
        approveAction?.Invoke(member.Id);
    }

    public void DeclineButton_OnCLick()
    {
        declineAction?.Invoke(member.Id);
    }

    public void BlockButton_OnClick()
    {
        blockAction?.Invoke(member.Id);
    }
}
