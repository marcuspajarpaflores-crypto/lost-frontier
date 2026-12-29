using System;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

/// <summary>
/// Player-hosted online session: one player hosts the match from their device,
/// the others join with a room code. Unity Relay is only the connection
/// intermediary (NAT traversal / relay when a direct connection is not possible);
/// there is no dedicated game server we operate. The host is authoritative.
/// </summary>
public static class NetSession
{
    public const int MinPlayers = 2;
    public const int MaxPlayers = 4;

    /// <summary>True while an online session (host or client) is active.</summary>
    public static bool Active { get; private set; }
    public static bool IsHost { get; private set; }
    public static string RoomCode { get; private set; } = string.Empty;
    public static string Status { get; private set; } = string.Empty;
    public static string LastError { get; private set; } = string.Empty;
    public static bool Busy { get; private set; }

    /// <summary>Configured player count for the room (host sets it, 2..4).</summary>
    public static int PlayerCount { get; private set; } = 2;

    /// <summary>Authoritative match configuration (host's Custom Game settings).</summary>
    public static MatchConfig Config = MatchConfig.Empty();

    public static event Action Changed;

    private static bool servicesReady;

    public static void Reset()
    {
        Active = false;
        IsHost = false;
        RoomCode = string.Empty;
        Status = string.Empty;
        LastError = string.Empty;
        Busy = false;
        PlayerCount = 2;
        Config = MatchConfig.Empty();
        Notify();
    }

    public static void Notify()
    {
        Action handler = Changed;
        if (handler != null)
        {
            handler();
        }
    }

    public static void SetStatus(string status)
    {
        Status = status ?? string.Empty;
        Notify();
    }

    public static void SetError(string error)
    {
        LastError = error ?? string.Empty;
        Status = LastError;
        Notify();
    }

    private static async Task<bool> EnsureServices()
    {
        if (servicesReady)
        {
            return true;
        }
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
            {
                await UnityServices.InitializeAsync();
            }
            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }
            servicesReady = true;
            return true;
        }
        catch (Exception e)
        {
            SetError("Could not reach Unity services: " + e.Message);
            return false;
        }
    }

    /// <summary>Host a room. maxPlayers is the total player count including the host.</summary>
    public static async Task<bool> HostAsync(int maxPlayers)
    {
        if (Busy)
        {
            return false;
        }
        if (maxPlayers < MinPlayers || maxPlayers > MaxPlayers)
        {
            SetError("Player count must be 2, 3 or 4.");
            return false;
        }
        Busy = true;
        LastError = string.Empty;
        SetStatus("Creating room...");
        try
        {
            if (!await EnsureServices())
            {
                Busy = false;
                return false;
            }
            NetBootstrap.EnsureNetworkManager();
            int maxConnections = maxPlayers - 1;
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxConnections);
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            UnityTransport transport = NetBootstrap.Transport;
            transport.SetRelayServerData(new RelayServerData(allocation, "dtls"));

            PlayerCount = maxPlayers;
            RoomCode = joinCode;
            IsHost = true;
            Active = true;
            Busy = false;
            SetStatus("Room " + joinCode + " open. Waiting for players...");
            NetworkManager.Singleton.StartHost();
            return true;
        }
        catch (Exception e)
        {
            Busy = false;
            Active = false;
            IsHost = false;
            SetError("Could not host: " + e.Message);
            return false;
        }
    }

    /// <summary>Join a room by its code.</summary>
    public static async Task<bool> JoinAsync(string code)
    {
        if (Busy)
        {
            return false;
        }
        code = (code ?? string.Empty).Trim().ToUpperInvariant();
        if (code.Length < 4)
        {
            SetError("Enter a valid room code.");
            return false;
        }
        Busy = true;
        LastError = string.Empty;
        SetStatus("Connecting to room " + code + "...");
        try
        {
            if (!await EnsureServices())
            {
                Busy = false;
                return false;
            }
            NetBootstrap.EnsureNetworkManager();
            JoinAllocation join = await RelayService.Instance.JoinAllocationAsync(code);
            UnityTransport transport = NetBootstrap.Transport;
            transport.SetRelayServerData(new RelayServerData(join, "dtls"));

            RoomCode = code;
            IsHost = false;
            Active = true;
            Busy = false;
            SetStatus("Connecting...");
            NetworkManager.Singleton.StartClient();
            return true;
        }
        catch (Exception e)
        {
            Busy = false;
            Active = false;
            IsHost = false;
            SetError("Could not join room " + code + ": " + e.Message);
            return false;
        }
    }

    /// <summary>Leave the current session and shut the network manager down.</summary>
    public static void Leave()
    {
        try
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            {
                NetworkManager.Singleton.Shutdown();
            }
        }
        catch (Exception)
        {
        }
        Reset();
    }
}
