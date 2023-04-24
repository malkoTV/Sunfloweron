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

    public static bool InLobby => CurrentLobby != null;
    public static Lobby CurrentLobby;

    private static UnityTransport transport;
    private static CancellationTokenSource heartbeatSource, updateLobbySource;

    private static UnityTransport Transport
    {
        get => transport != null ? transport : transport = Object.FindObjectOfType<UnityTransport>();
        set => transport = value;
    }

    public static event Action<Lobby, bool> CurrentLobbyRefreshed;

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
        try
        {
            // Create a relay allocation and generate a join code to share with the Lobby
            var allocation = await RelayService.Instance.CreateAllocationAsync(data.MaxPlayers);
            var joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            string uasId = AuthenticationService.Instance.PlayerId;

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

            Heartbeat();
            PeriodicallyRefreshLobby(true);

            return CurrentLobby;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    public static async Task<Lobby> CreateLobbyAsync(LobbyData data, LocalPlayer localUser)
    {
        /*
         //todo implement cooldown
        if (m_CreateCooldown.IsCoolingDown)
        {
            Debug.LogWarning("Create Lobby hit the rate limit.");
            return null;
        }

        await m_CreateCooldown.QueueUntilCooldown();*/

        try
        {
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
        catch (Exception ex)
        {
            Debug.LogError($"Lobby Create failed:\n{ex}");
            return null;
        }
    }

    public static async Task<List<Lobby>> GatherLobbies()
    {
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
        /*
         //todo implement cooldown
        if (m_JoinCooldown.IsCoolingDown ||
            (lobbyId == null && lobbyCode == null))
        {
            return null;
        }

        await m_JoinCooldown.QueueUntilCooldown();*/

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

    /*
     //todo add quick join -> filter by game type
    public async Task<Lobby> QuickJoinLobbyAsync(LocalPlayer localUser, GameType limitToColor = LobbyColor.None)
    {
        //We dont want to queue a quickjoin
        if (m_QuickJoinCooldown.IsCoolingDown)
        {
            UnityEngine.Debug.LogWarning("Quick Join Lobby hit the rate limit.");
            return null;
        }

        await m_QuickJoinCooldown.QueueUntilCooldown();
        var filters = LobbyColorToFilters(limitToColor);
        string uasId = AuthenticationService.Instance.PlayerId;

        var joinRequest = new QuickJoinLobbyOptions
        {
            Filter = filters,
            Player = new Player(id: uasId, data: CreateInitialPlayerData(localUser))
        };

        return m_CurrentLobby = await LobbyService.Instance.QuickJoinLobbyAsync(joinRequest);
    }*/

    
    public static async Task LeaveLobby()
    {
        heartbeatSource?.Cancel();
        updateLobbySource?.Cancel();

        if (CurrentLobby != null)
            try
            {
                if (CurrentLobby.HostId == Authentication.PlayerId)
                    await Lobbies.Instance.DeleteLobbyAsync(CurrentLobby.Id);
                else await Lobbies.Instance.RemovePlayerAsync(CurrentLobby.Id, Authentication.PlayerId);
                CurrentLobby = null;
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
    }
    
    private static async void Heartbeat()
    {
        heartbeatSource = new CancellationTokenSource();
        while (!heartbeatSource.IsCancellationRequested && CurrentLobby != null)
        {
            await Lobbies.Instance.SendHeartbeatPingAsync(CurrentLobby.Id);
            await Task.Delay(HeartbeatInterval * 1000);
        }
    }

    private static async void PeriodicallyRefreshLobby(bool isHost = false)
    {
        updateLobbySource = new CancellationTokenSource();
        await Task.Delay(LobbyRefreshRate * 1000);
        while (!updateLobbySource.IsCancellationRequested && CurrentLobby != null)
        {
            CurrentLobby = await Lobbies.Instance.GetLobbyAsync(CurrentLobby.Id);
            CurrentLobbyRefreshed?.Invoke(CurrentLobby, isHost);
            await Task.Delay(LobbyRefreshRate * 1000);
        }
    }

    #region HeartBeat

    static ServiceRateLimiter m_HeartBeatCooldown = new ServiceRateLimiter(5, 30);
    static Task m_HeartBeatTask;

//Since the LobbyManager maintains the "connection" to the lobby, we will continue to heartbeat until host leaves.
static async Task SendHeartbeatPingAsync()
    {
        /*
        if (!InLobby())
            return;*/

        if (m_HeartBeatCooldown.IsCoolingDown)
            return;
        await m_HeartBeatCooldown.QueueUntilCooldown();

        await LobbyService.Instance.SendHeartbeatPingAsync(CurrentLobby.Id);
    }

static void StartHeartBeat()
    {
#pragma warning disable 4014
        m_HeartBeatTask = HeartBeatLoop();
#pragma warning restore 4014
    }

static async Task HeartBeatLoop()
    {
        while (CurrentLobby != null)
        {
            await SendHeartbeatPingAsync();
            await Task.Delay(8000);
        }
    }

    #endregion
}

public class RelayJoinData
{
    public string IPv4Address { get; set; }
    public ushort Port { get; set; }
    public Guid AllocationID { get; set; }
    public byte[] AllocationIDBytes { get; set; }
    public byte[] ConnectionData { get; set; }
    public object HostConnectionData { get; set; }
    public byte[] Key { get; set; }
}

public struct LobbyData
{
    public string Name;
    public int MaxPlayers;
    public GameType Type;
    public bool IsPrivate;
}

//Manages the Amount of times you can hit a service call.
//Adds a buffer to account for ping times.
//Will Queue the latest overflow task for when the cooldown ends.
//Created to mimic the way rate limits are implemented Here:  https://docs.unity.com/lobby/rate-limits.html
public class ServiceRateLimiter
{
    public Action<bool> onCooldownChange;
    public readonly int coolDownMS;
    public bool TaskQueued { get; private set; } = false;

    readonly int m_ServiceCallTimes;
    bool m_CoolingDown = false;
    int m_TaskCounter;

    //(If you're still getting rate limit errors, try increasing the pingBuffer)
    public ServiceRateLimiter(int callTimes, float coolDown, int pingBuffer = 100)
    {
        m_ServiceCallTimes = callTimes;
        m_TaskCounter = m_ServiceCallTimes;
        coolDownMS =
            Mathf.CeilToInt(coolDown * 1000) +
            pingBuffer;
    }

    public async Task QueueUntilCooldown()
    {
        if (!m_CoolingDown)
        {
#pragma warning disable 4014
            ParallelCooldownAsync();
#pragma warning restore 4014
        }

        m_TaskCounter--;

        if (m_TaskCounter > 0)
        {
            return;
        }

        if (!TaskQueued)
            TaskQueued = true;
        else
            return;

        while (m_CoolingDown)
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
        m_TaskCounter = m_ServiceCallTimes;
    }

    public bool IsCoolingDown
    {
        get => m_CoolingDown;
        private set
        {
            if (m_CoolingDown != value)
            {
                m_CoolingDown = value;
                onCooldownChange?.Invoke(m_CoolingDown);
            }
        }
    }
}