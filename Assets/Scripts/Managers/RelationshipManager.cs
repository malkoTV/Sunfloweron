using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Friends;
using Unity.Services.Friends.Exceptions;
using Unity.Services.Friends.Models;
using UnityEngine;

public class RelationshipManager : MonoBehaviour
{
    public Transform friendsView;
    public Transform requestsView;
    public Transform blockedView;

    public FriendEntryUI friendEntryUIPrefab;
    public FriendRequestUI friendRequestUIPrefab;
    public BlockedPlayerUI blockedPlayerUIPrefab;

    public TMP_InputField friendCodeInput;
    
    public float friendsRefreshRate = 30;
    private float nextRefreshTime;

    private void OnEnable()
    {
        if (!Authentication.IsSignedIn)
        {
            ClearView(friendsView);
            ClearView(requestsView);
            ClearView(blockedView);
        }
        //update all views
        UpdateFriendsView();
        UpdateRequestsView();
        UpdateBlockedView();
    }

    private void Update()
    {
        if(!Authentication.IsSignedIn) return;
        if (Time.time >= nextRefreshTime)
        {
            nextRefreshTime = Time.time + friendsRefreshRate;
            UpdateFriendsView();
            UpdateRequestsView();
        }
    }

    private void UpdateFriendsView()
    {
        ClearView(friendsView);

        List<Member> friends = GetFriends();

        foreach (var friend in friends)
        {
            FriendEntryUI friendEntryUI = Instantiate(friendEntryUIPrefab.gameObject, friendsView)
                .GetComponent<FriendEntryUI>();
            friendEntryUI.Initialize(friend, BlockFriend, RemoveFriend);
        }
    }

    private void UpdateRequestsView()
    {
        ClearView(requestsView);

        List<Member> requests = GetRequests();

        foreach (var request in requests)
        {
            FriendRequestUI friendRequestUI = Instantiate(friendRequestUIPrefab.gameObject, requestsView)
                .GetComponent<FriendRequestUI>();
            friendRequestUI.Initialize(request, AcceptRequest, DeclineRequest, BlockFriend);
        }
    }

    private void UpdateBlockedView()
    {
        ClearView(blockedView);

        List<Member> blocks = GetBlocks();

        foreach (var block in blocks)
        {
            BlockedPlayerUI blockedPlayerUI = Instantiate(blockedPlayerUIPrefab.gameObject, blockedView)
                .GetComponent<BlockedPlayerUI>();
            blockedPlayerUI.Initialize(block, UnblockFriend);
        }
    }

    private void ClearView(Transform view)
    {
        for (int i = 0; i < view.childCount; i++)
        {
            Destroy(view.GetChild(i).gameObject);
        }
    }

    /// <summary>
    /// Get an amount of friends (including presence data).
    /// </summary>
    /// <returns>List of friends.</returns>
    public static List<Member> GetFriends()
    {
        return GetNonBlockedMembers(FriendsService.Instance.Friends);
    }

    /// <summary>
    /// Get an amount of Requests. The friends SDK maintains relationships unless explicitly deleted, even those
    /// towards blocked players. We don't want to show blocked players' requests, so we filter them out.
    /// </summary>
    /// <returns>List of players.</returns>
    private List<Member> GetRequests()
    {
        return GetNonBlockedMembers(FriendsService.Instance.IncomingFriendRequests);
    }

    private List<Member> GetBlocks()
    {
        var blocks = FriendsService.Instance.Blocks;
        return blocks
            .Select(relationship => relationship.Member)
            .ToList();
    }

    /// <summary>
    /// Returns a list of members that are not blocked by the active user.
    /// </summary>
    /// <param name="relationships">The list of relationships to filter.</param>
    /// <returns>Filtered list of members.</returns>
    private static List<Member> GetNonBlockedMembers(IReadOnlyList<Relationship> relationships)
    {
        var blocks = FriendsService.Instance.Blocks;
        return relationships
            .Where(relationship => blocks.All(blockedRelationship =>
                blockedRelationship.Member.Id != relationship.Member.Id))
            .Select(relationship => relationship.Member)
            .ToList();
    }

    private async Task<bool> SendFriendRequest(string playerId)
    {
        try
        {
            var relationship = await FriendsService.Instance.AddFriendAsync(playerId);
            Debug.Log($"Friend request sent to {playerId}.");
            return relationship.Type == RelationshipType.FRIEND_REQUEST;
        }
        catch (RelationshipsServiceException e)
        {
            Debug.Log($"Failed to Request {playerId} - {e}.");
            return false;
        }
    }

    private async void RemoveFriend(string playerId)
    {
        try
        {
            await FriendsService.Instance.DeleteFriendAsync(playerId);
            Debug.Log($"{playerId} was removed from the friends list.");
            UpdateFriendsView();
        }
        catch (RelationshipsServiceException e)
        {
            Debug.Log($"Failed to remove {playerId}.");
            Debug.LogError(e);
        }
    }

    private async void BlockFriend(string playerId)
    {
        try
        {
            await FriendsService.Instance.AddBlockAsync(playerId);
            Debug.Log($"{playerId} was blocked.");
            UpdateFriendsView();
            UpdateRequestsView();
            UpdateBlockedView();
        }
        catch (RelationshipsServiceException e)
        {
            Debug.Log($"Failed to block {playerId}.");
            Debug.LogError(e);
        }
    }

    private async void UnblockFriend(string playerId)
    {
        try
        {
            await FriendsService.Instance.DeleteBlockAsync(playerId);
            Debug.Log($"{playerId} was unblocked.");
            UpdateFriendsView();
            UpdateBlockedView();
        }
        catch (RelationshipsServiceException e)
        {
            Debug.Log($"Failed to unblock {playerId}.");
            Debug.LogError(e);
        }
    }

    private async void AcceptRequest(string playerId)
    {
        try
        {
            await SendFriendRequest(playerId);
            Debug.Log($"Friend request from {playerId} was accepted.");
            UpdateRequestsView();
            UpdateFriendsView();
        }
        catch (RelationshipsServiceException e)
        {
            Debug.Log($"Failed to accept request from {playerId}.");
            Debug.LogError(e);
        }
    }

    private async void DeclineRequest(string playerId)
    {
        try
        {
            await FriendsService.Instance.DeleteIncomingFriendRequestAsync(playerId);
            Debug.Log($"Friend request from {playerId} was declined.");
            UpdateRequestsView();
            UpdateFriendsView();
        }
        catch (RelationshipsServiceException e)
        {
            Debug.Log($"Failed to decline request from {playerId}.");
            Debug.LogError(e);
        }
    }

    public async void AddFriend_OnClick()
    {
        string memberId = friendCodeInput.text;
        bool success = await SendFriendRequest(memberId);
        string str = success ? "Request sent" : "Failed to send";
        ConfirmationDialog.InitializeOK_Static(str);
    }
}