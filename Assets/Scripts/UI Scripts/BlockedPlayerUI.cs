using System;
using TMPro;
using Unity.Services.Friends.Models;
using UnityEngine;
using UnityEngine.UI;

public class BlockedPlayerUI : MonoBehaviour
{
    private Member member;
    
    public Image IconImage;
    public TextMeshProUGUI NameText;
    public Button UnblockButton;

    private Action<string> unblockAction;
    
    public void Initialize(Member member, Action<string> onUnblock)
    {
        this.member = member;
        
        //IconImage.sprite = profilePicture;
        NameText.text = member.Profile.Name;
        unblockAction = onUnblock;
    }

    public void UnblockButton_OnClick()
    {
        unblockAction?.Invoke(member.Id);
    }
}
