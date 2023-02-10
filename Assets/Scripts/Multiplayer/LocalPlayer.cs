using System;

/// <summary>
/// Data for a local player instance. This will update data and is observed to know when to push local player changes to the entire Lobby.
/// </summary>
[Serializable]
public class LocalPlayer
{
    public CallbackValue<bool> IsHost = new CallbackValue<bool>(false);
    public CallbackValue<string> DisplayName = new CallbackValue<string>("");
    public CallbackValue<PlayerStatus> UserStatus = new CallbackValue<PlayerStatus>((PlayerStatus)0);
    public CallbackValue<string> ID = new CallbackValue<string>("");
    public CallbackValue<int> Index = new CallbackValue<int>(0);

    public DateTime LastUpdated;

    public LocalPlayer(string id, int index, bool isHost, string displayName = default,
        PlayerStatus status = default)
    {
        ID.Value = id;
        IsHost.Value = isHost;
        Index.Value = index;
        DisplayName.Value = displayName;
        UserStatus.Value = status;
    }

    public void ResetState()
    {
        IsHost.Value = false;
        UserStatus.Value = PlayerStatus.Menu;
    }
}
    
/// <summary>
/// Current state of the user in the Lobby.
/// This is a Flags enum to allow for the Inspector to select multiples for various UI features.
/// </summary>
[Flags]
public enum PlayerStatus
{
    None = 0,
    Connecting = 1, // User has joined a Lobby but has not yet connected to Relay.
    Lobby = 2, // User is in a Lobby and connected to Relay.
    Ready = 4, // User has selected the ready button, to ready for the "game" to start.
    InGame = 8, // User is part of a "game" that has started.
    Menu = 16 // User is not in a Lobby, in one of the main menus.
}
