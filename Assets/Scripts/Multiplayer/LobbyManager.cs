using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport;
using Unity.Services.Authentication;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using Object = UnityEngine.Object;

public static class LobbyManager 
{
    private const int HeartbeatInterval = 15;
    private const int LobbyRefreshRate = 2; // Rate limits at 2
    public const int ReconnectionInterval = 30;
    private const int ReconnectionRate = 2;

    public static bool InLobby => CurrentLobby != null;
    public static Lobby CurrentLobby;

    private static UnityTransport transport;
    private static CancellationTokenSource heartbeatSource;
    private static CancellationTokenSource updateLobbySource;
    private static CancellationTokenSource reconnectionSource;
    
    // lobby rate limits - https://docs.unity.com/lobby/en/manual/rate-limits
    private static ServiceRateLimiter queryLobbyCooldown = new ServiceRateLimiter(1, 1f);
    private static ServiceRateLimiter createLobbyCooldown = new ServiceRateLimiter(2, 6f);
    private static ServiceRateLimiter joinLobbyCooldown = new ServiceRateLimiter(2, 6f);
    private static ServiceRateLimiter quickJoinCooldown = new ServiceRateLimiter(1, 10f);
    //private static ServiceRateLimiter getLobbyCooldown = new ServiceRateLimiter(1, 1f);
    private static ServiceRateLimiter deleteLobbyCooldown = new ServiceRateLimiter(2, 1f);
    private static ServiceRateLimiter updateLobbyCooldown = new ServiceRateLimiter(5, 5f);
    //private static ServiceRateLimiter updatePlayerCooldown = new ServiceRateLimiter(5, 5f);
    private static ServiceRateLimiter leaveLobbyOrRemovePlayer = new ServiceRateLimiter(5, 1);
    
    // relay rate limits - https://docs.unity.com/relay/en/manual/rate-limits
    private static ServiceRateLimiter createRelayCooldown = new ServiceRateLimiter(1, 1f);
    //private static ServiceRateLimiter createRelayJoinCodeCooldown = new ServiceRateLimiter(1, 1f);
    private static ServiceRateLimiter joinRelayCooldown = new ServiceRateLimiter(1, 1f);
    //private static ServiceRateLimiter listRelayRegionsCooldown = new ServiceRateLimiter(1, 1f);
    
    // heartbeat cooldown limits
    private static ServiceRateLimiter heartBeatCooldown = new ServiceRateLimiter(5, 30);
    private static Task heartBeatTask;
    
    private static Task reconnectionTask;

    private static UnityTransport Transport
    {
        get => transport != null ? transport : transport = Object.FindObjectOfType<UnityTransport>();
        set => transport = value;
    }

    public static event Action<Lobby, bool> CurrentLobbyRefreshed;
    public static event Action LobbyConnectionLost;
    public static event Action LobbyConnectionFound;

    public static void ResetStatics()
    {
        if (Transport != null)
        {
            Transport.Shutdown();
            Transport = null;
        }

        CurrentLobby = null;
    }

    private static Dictionary<string, PlayerDataObject> CreateInitialPlayerData(LocalPlayer user)
    {
        Dictionary<string, PlayerDataObject> data = new Dictionary<string, PlayerDataObject>();

        var displayNameObject =
            new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, user.DisplayName.Value);
        data.Add("DisplayName", displayNameObject);
        return data;
    }

    public static async Task<Lobby> CreateLobbyWithAllocation(LobbyData data, LocalPlayer localUser)
    {
        if (createRelayCooldown.IsCoolingDown) return null;
        await createRelayCooldown.QueueUntilCooldown();
        
        if (createLobbyCooldown.IsCoolingDown) return null;
        await createLobbyCooldown.QueueUntilCooldown();

        // Create a relay allocation and generate a join code to share with the Lobby
        var allocation = await RelayService.Instance.CreateAllocationAsync(data.MaxPlayers);
        var joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

        string uasId = Authentication.PlayerId;

        // Create a Lobby, adding the relay join code to the Lobby data
        var options = new CreateLobbyOptions
        {
            IsPrivate = data.IsPrivate,
            Player = new Player(id: uasId, data: CreateInitialPlayerData(localUser)),
            Data = new Dictionary<string, DataObject>
            {
                {
                    Constants.JoinKey,
                    new DataObject(DataObject.VisibilityOptions.Member, joinCode)
                },
                {
                    Constants.GameTypeKey,
                    new DataObject(DataObject.VisibilityOptions.Public, ((int) data.Type).ToString(),
                        DataObject.IndexOptions.N1)
                }
            }
        };

        CurrentLobby = await Lobbies.Instance.CreateLobbyAsync(data.Name, data.MaxPlayers, options);
            
        Transport.SetHostRelayData(allocation.RelayServer.IpV4, (ushort) allocation.RelayServer.Port, allocation.AllocationIdBytes, allocation.Key,
            allocation.ConnectionData);

        StartHeartBeat();
        PeriodicallyRefreshLobby(true);

        return CurrentLobby;
    }

    public static async Task<Lobby> CreateLobbyAsync(LobbyData data, LocalPlayer localUser)
    {
        if (createLobbyCooldown.IsCoolingDown) return null;
        await createLobbyCooldown.QueueUntilCooldown();

        string uasId = AuthenticationService.Instance.PlayerId;

        CreateLobbyOptions createOptions = new CreateLobbyOptions
        {
            IsPrivate = data.IsPrivate,
            Player = new Player(id: uasId, data: CreateInitialPlayerData(localUser)),
            Data = new Dictionary<string, DataObject>
            {
                {
                    Constants.GameTypeKey,
                    new DataObject(DataObject.VisibilityOptions.Public, ((int) data.Type).ToString(),
                        DataObject.IndexOptions.N1)
                }
            }
        };
        CurrentLobby = await LobbyService.Instance.CreateLobbyAsync(data.Name, data.MaxPlayers, createOptions);
        StartHeartBeat();
            
        PeriodicallyRefreshLobby(true);

        return CurrentLobby;
    }

    public static async Task<List<Lobby>> GatherLobbies()
    {
        if (queryLobbyCooldown.IsCoolingDown) return null;
        await queryLobbyCooldown.QueueUntilCooldown();
        
        var options = new QueryLobbiesOptions
        {
            Count = 15,

            Filters = new List<QueryFilter>
            {
                new(QueryFilter.FieldOptions.AvailableSlots, "0", QueryFilter.OpOptions.GT),
                new(QueryFilter.FieldOptions.IsLocked, "0", QueryFilter.OpOptions.EQ)
            }
        };

        var allLobbies = await Lobbies.Instance.QueryLobbiesAsync(options);
        return allLobbies.Results;
    }

    public static async Task<Lobby> JoinLobbyAsync(string lobbyId, string lobbyCode, LocalPlayer localUser)
    {
        if (joinLobbyCooldown.IsCoolingDown) return null;
        await joinLobbyCooldown.QueueUntilCooldown();

        string uasId = AuthenticationService.Instance.PlayerId;
        var playerData = CreateInitialPlayerData(localUser);

        if (!string.IsNullOrEmpty(lobbyId))
        {
            JoinLobbyByIdOptions joinOptions = new JoinLobbyByIdOptions
                {Player = new Player(id: uasId, data: playerData)};
            CurrentLobby = await LobbyService.Instance.JoinLobbyByIdAsync(lobbyId, joinOptions);
        }
        else
        {
            JoinLobbyByCodeOptions joinOptions = new JoinLobbyByCodeOptions
                {Player = new Player(id: uasId, data: playerData)};
            CurrentLobby = await LobbyService.Instance.JoinLobbyByCodeAsync(lobbyCode, joinOptions);
        }
        
        PeriodicallyRefreshLobby();

        return CurrentLobby;
    }

    public static async Task<Lobby> JoinLobbyWithAllocation(string lobbyId, string lobbyCode, LocalPlayer localUser)
    {
        if (joinRelayCooldown.IsCoolingDown) return null;
        await joinRelayCooldown.QueueUntilCooldown();
        
        if (joinLobbyCooldown.IsCoolingDown) return null;
        await joinLobbyCooldown.QueueUntilCooldown();

        try
        {
            
            string uasId = AuthenticationService.Instance.PlayerId;
            var playerData = CreateInitialPlayerData(localUser);

            if (!string.IsNullOrEmpty(lobbyId))
            {
                JoinLobbyByIdOptions joinOptions = new JoinLobbyByIdOptions
                    {Player = new Player(id: uasId, data: playerData)};
                CurrentLobby = await LobbyService.Instance.JoinLobbyByIdAsync(lobbyId, joinOptions);
            }
            else
            {
                JoinLobbyByCodeOptions joinOptions = new JoinLobbyByCodeOptions
                    {Player = new Player(id: uasId, data: playerData)};
                CurrentLobby = await LobbyService.Instance.JoinLobbyByCodeAsync(lobbyCode, joinOptions);
            }
            
            var a = await RelayService.Instance.JoinAllocationAsync(CurrentLobby.Data[Constants.JoinKey].Value);

            Transport.SetClientRelayData(a.RelayServer.IpV4, (ushort) a.RelayServer.Port, a.AllocationIdBytes, a.Key,
                a.ConnectionData, a.HostConnectionData);

            PeriodicallyRefreshLobby();

            return CurrentLobby;
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            return null;
        }
    }

    public static async Task<Lobby> QuickJoinLobbyAsync(LocalPlayer localUser, GameType limitToColor = GameType.Regular)
    {
        if (quickJoinCooldown.IsCoolingDown) return null;
        await quickJoinCooldown.QueueUntilCooldown();

        try
        {
            var filters = LobbyTypeToFilters(limitToColor);
            string uasId = AuthenticationService.Instance.PlayerId;

            var joinRequest = new QuickJoinLobbyOptions
            {
                Filter = filters,
                Player = new Player(id: uasId, data: CreateInitialPlayerData(localUser))
            };

            CurrentLobby = await LobbyService.Instance.QuickJoinLobbyAsync(joinRequest);
        
            var a = await RelayService.Instance.JoinAllocationAsync(CurrentLobby.Data[Constants.JoinKey].Value);

            Transport.SetClientRelayData(a.RelayServer.IpV4, (ushort) a.RelayServer.Port, a.AllocationIdBytes, a.Key,
                a.ConnectionData, a.HostConnectionData);

            PeriodicallyRefreshLobby();

            return CurrentLobby;
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            return null;
        }
    }

    public static async Task UpdateLobbyLobbyDataAsync(string lobbyId, string lobbyName, int maxPlayers)
    {
        UpdateLobbyOptions options = new UpdateLobbyOptions();
        options.Name = lobbyName;
        options.MaxPlayers = (maxPlayers > 1) ? maxPlayers : options.MaxPlayers;

        //Ensure you sign-in before calling Authentication Instance
        //See IAuthenticationService interface
        options.HostId = AuthenticationService.Instance.PlayerId;

        var lobby = await LobbyService.Instance.UpdateLobbyAsync(lobbyId, options);
        CurrentLobby = lobby;
    }
    
    public static async Task LeaveOrDeleteLobbyAsync()
    {
        await leaveLobbyOrRemovePlayer.QueueUntilCooldown();
        await deleteLobbyCooldown.QueueUntilCooldown();
        if (!InLobby) return;
        
        heartbeatSource?.Cancel();
        updateLobbySource?.Cancel();

        try
        {
            if (CurrentLobby.HostId == Authentication.PlayerId)
            {
                await Lobbies.Instance.DeleteLobbyAsync(CurrentLobby.Id);
            }
            else
            {
                await Lobbies.Instance.RemovePlayerAsync(CurrentLobby.Id, Authentication.PlayerId);
            }
                
            CurrentLobby = null;
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }

        if(NetworkManager.Singleton != null )NetworkManager.Singleton.Shutdown();
    }
    
    public static async Task LeaveLobbyAsync()
    {
        await leaveLobbyOrRemovePlayer.QueueUntilCooldown();
        if (!InLobby) return;
        
        heartbeatSource?.Cancel();
        updateLobbySource?.Cancel();

        try
        {
            await Lobbies.Instance.RemovePlayerAsync(CurrentLobby.Id, Authentication.PlayerId);
                
            CurrentLobby = null;
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }

        if(NetworkManager.Singleton != null) NetworkManager.Singleton.Shutdown();
    }

    private static List<QueryFilter> LobbyTypeToFilters(GameType limitToColor)
    {
        List<QueryFilter> filters = new List<QueryFilter>();
        if (limitToColor == GameType.Regular)
            filters.Add(new QueryFilter(QueryFilter.FieldOptions.N1, ((int)GameType.Regular).ToString(),
                QueryFilter.OpOptions.EQ));
        return filters;
    }

    #region Reconnection

    public static async void PeriodicallyReconnectToLobby()
    {
        int reconnectionTime = ReconnectionInterval;
        reconnectionSource = new CancellationTokenSource();
        await Task.Delay(ReconnectionRate * 1000);
        
        while (!reconnectionSource.IsCancellationRequested && reconnectionTime > 0)
        {
            Lobby lobby = await LobbyService.Instance.ReconnectToLobbyAsync(CurrentLobby.Id);
            if (lobby != null)
            {
                LobbyConnectionFound?.Invoke();
                reconnectionSource.Cancel();
            }
            await Task.Delay(ReconnectionRate * 1000);
            reconnectionTime -= ReconnectionRate;
            Debug.Log("Reconnecting lobby");
        }
    }

    public static void StopReconnecting()
    {
        reconnectionSource?.Cancel();
    }

    #endregion

    #region Refresh Lobby

    private static async void PeriodicallyRefreshLobby(bool isHost = false)
    {
        updateLobbySource = new CancellationTokenSource();
        await Task.Delay(LobbyRefreshRate * 1000);
        while (!updateLobbySource.IsCancellationRequested && CurrentLobby != null)
        {
            try
            {
                Lobby lobby = await Lobbies.Instance.GetLobbyAsync(CurrentLobby.Id);
            
                if (lobby == null)
                {
                    LobbyConnectionLost?.Invoke();
                    break;
                }
                
                CurrentLobby = lobby;
                CurrentLobbyRefreshed?.Invoke(CurrentLobby, isHost);
                //Debug.Log("In Lobby");
                await Task.Delay(LobbyRefreshRate * 1000);
            }
            catch (Exception e)
            {
                updateLobbySource.Cancel();
                LobbyConnectionLost?.Invoke();
                Debug.LogError(e);
            }
        }
    }

    #endregion
    
    #region HeartBeat
    
    private static void StartHeartBeat()
    {
#pragma warning disable 4014
        heartBeatTask = Heartbeat();
#pragma warning restore 4014
    }
    
    private static async Task Heartbeat()
    {
        heartbeatSource = new CancellationTokenSource();
        while (!heartbeatSource.IsCancellationRequested && CurrentLobby != null)
        {
            await Lobbies.Instance.SendHeartbeatPingAsync(CurrentLobby.Id);
            await Task.Delay(HeartbeatInterval * 1000);
        }
    }

    #endregion
}

public struct LobbyData
{
    public string Name;
    public int MaxPlayers;
    public GameType Type;
    public bool IsPrivate;
}

// Manages the Amount of times you can hit a service call.
// UGS has limits for service calls
// Adds a buffer to account for ping times.
// Will Queue the latest overflow task for when the cooldown ends.
public class ServiceRateLimiter
{
    public Action<bool> onCooldownChange;
    public readonly int coolDownMS;
    public bool TaskQueued { get; private set; } = false;

    private readonly int serviceCallTimes;
    private bool coolingDown = false;
    private int taskCounter;

    public ServiceRateLimiter(int callTimes, float coolDown, int pingBuffer = 100)
    {
        serviceCallTimes = callTimes;
        taskCounter = serviceCallTimes;
        coolDownMS =
            Mathf.CeilToInt(coolDown * 1000) +
            pingBuffer;
    }

    public async Task QueueUntilCooldown()
    {
        if (!coolingDown)
        {
#pragma warning disable 4014
            ParallelCooldownAsync();
#pragma warning restore 4014
        }

        taskCounter--;

        if (taskCounter > 0)
        {
            return;
        }

        if (!TaskQueued)
            TaskQueued = true;
        else
            return;

        while (coolingDown)
        {
            await Task.Delay(10);
        }
    }

    async Task ParallelCooldownAsync()
    {
        IsCoolingDown = true;
        await Task.Delay(coolDownMS);
        IsCoolingDown = false;
        TaskQueued = false;
        taskCounter = serviceCallTimes;
    }

    public bool IsCoolingDown
    {
        get => coolingDown;
        private set
        {
            if (coolingDown != value)
            {
                coolingDown = value;
                onCooldownChange?.Invoke(coolingDown);
            }
        }
    }
}