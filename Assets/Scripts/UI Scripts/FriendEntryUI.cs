using System;
using TMPro;
using Unity.Services.Friends.Models;
using UnityEngine;
using UnityEngine.UI;

public class FriendEntryUI : MonoBehaviour
{
    private Member member;
    
    public Image IconImage;
    public TextMeshProUGUI NameText;
    public Button BlockButton;
    public Button RemoveButton;
    
    private Action<string> blockAction;
    private Action<string> removeAction;
    
    public void Initialize(Member member, Action<string> onBlock, Action<string> onRemove)
    {
        this.member = member;
        
        //IconImage.sprite = profilePicture;
        NameText.text = member.Profile.Name;
        blockAction = onBlock;
        removeAction = onRemove;
    }

    public void BlockButton_OnClick()
    {
        blockAction?.Invoke(member.Id);
    }

    public void RemoveButton_OnCLick()
    {
        removeAction?.Invoke(member.Id);
    }
}
