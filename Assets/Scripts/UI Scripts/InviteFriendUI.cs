using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Services.Friends.Models;
using UnityEngine;
using UnityEngine.UI;

public class InviteFriendUI : MonoBehaviour
{
    private Member member;
    
    public TextMeshProUGUI NameText;
    public Button InviteButton;

    private Action<string> inviteAction;

    public void Initialize(Member member, Action<string> onInvite)
    {
        this.member = member;
        
        //IconImage.sprite = profilePicture;
        NameText.text = member.Profile.Name;
        inviteAction = onInvite;

        InviteButton.interactable = true;
    }
    
    public void InviteButton_OnClick()
    {
        inviteAction?.Invoke(member.Id);
        InviteButton.interactable = false;
    }
}
