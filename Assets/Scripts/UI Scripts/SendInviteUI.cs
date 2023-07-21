using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Friends;
using Unity.Services.Friends.Models;
using UnityEngine;

public class SendInviteUI : MonoBehaviour
{
    private Invite invite;
    
    public Transform friendsView;
    public InviteFriendUI friendInviteUIPrefab;
    
    public void Toggle()
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }
    
    public void Initialize(Invite invite)
    {
        this.invite = invite;
        UpdateFriendsView();
    }

    private void UpdateFriendsView()
    {
        for (int i = 0; i < friendsView.childCount; i++)
        {
            Destroy(friendsView.GetChild(i).gameObject);
        }

        List<Member> friends = RelationshipManager.GetFriends();

        foreach (var friend in friends)
        {
            InviteFriendUI friendEntryUI = Instantiate(friendInviteUIPrefab.gameObject, friendsView)
                .GetComponent<InviteFriendUI>();
            friendEntryUI.Initialize(friend, SendInvite);
        }
    }

    private async void SendInvite(string targetUserId)
    {
        await FriendsService.Instance.MessageAsync(targetUserId, invite);
    }
}
