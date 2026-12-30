using System;
using System.Threading.Tasks;
using Fusion;
using Fusion.Sockets;
using UnityEngine;

/// <summary>
/// Player-hosted online session built on Photon Fusion 2.
///
/// One player hosts the match from their device (Fusion Host Mode); the others
/// join the same session by name (the "room code"). There is no dedicated game
/// server we operate: the host is authoritative over gameplay and Fusion relays
/// the traffic through the Photon cloud.
///
/// This replaces the previous Unity Netcode for GameObjects + Unity Relay
/// implementation. The public surface (Active / IsHost / RoomCode / Status /
/// PlayerCount / Config / HostAsync / JoinAsync / Leave) is unchanged so the
/// existing MenuBrain / MotherBrain hooks keep working.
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

    /// <summary>The Fusion runner for the current session (null when offline).</summary>
    public static NetworkRunner Runner { get; private set; }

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
            NetworkRunner runner = NetBootstrap.EnsureRunner();
            PlayerCount = maxPlayers;
            // Fusion session names are the room code. Keep it short and readable.
            string session = NewRoomCode();

            StartGameResult result = await runner.StartGame(new StartGameArgs
            {
                GameMode = GameMode.Host,
                SessionName = session,
                PlayerCount = maxPlayers,
                Scene = NetBootstrap.MenuScene,
                SceneManager = NetBootstrap.EnsureSceneManager(runner)
            });

            if (!result.Ok)
            {
                Busy = false;
                Active = false;
                IsHost = false;
                SetError("Could not host: " + DescribeResult(result));
                return false;
            }

            Runner = runner;
            RoomCode = session;
            IsHost = true;
            Active = true;
            Busy = false;
            SetStatus("Room " + session + " open. Waiting for players...");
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

    /// <summary>
    /// Build a diagnostic string for a failed StartGame call. Fusion puts the
    /// real reason in ErrorMessage / StackTrace; ShutdownReason alone is often
    /// just "Error", which is what the UI used to show.
    /// </summary>
    private static string DescribeResult(StartGameResult result)
    {
        if (result == null)
        {
            return "no result";
        }
        string text = result.ShutdownReason.ToString();
        if (!string.IsNullOrEmpty(result.ErrorMessage))
        {
            text += " | " + result.ErrorMessage;
        }
        if (!string.IsNullOrEmpty(result.StackTrace))
        {
            text += " | " + result.StackTrace;
        }
        Debug.LogWarning("[NetSession] StartGame failed: " + text);
        return text;
    }

    /// <summary>Join a room by its code (the Fusion session name).</summary>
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
            NetworkRunner runner = NetBootstrap.EnsureRunner();

            StartGameResult result = await runner.StartGame(new StartGameArgs
            {
                GameMode = GameMode.Client,
                SessionName = code,
                Scene = NetBootstrap.MenuScene,
                SceneManager = NetBootstrap.EnsureSceneManager(runner)
            });

            if (!result.Ok)
            {
                Busy = false;
                Active = false;
                IsHost = false;
                SetError("Could not join room " + code + ": " + DescribeResult(result));
                return false;
            }

            Runner = runner;
            RoomCode = code;
            IsHost = false;
            Active = true;
            Busy = false;
            SetStatus("Connected to room " + code + ".");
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

    /// <summary>Leave the current session and shut the runner down.</summary>
    public static void Leave()
    {
        try
        {
            if (Runner != null)
            {
                Runner.Shutdown();
            }
        }
        catch (Exception)
        {
        }
        Runner = null;
        Reset();
    }

    /// <summary>Short, human-typeable room code (no ambiguous characters).</summary>
    private static string NewRoomCode()
    {
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        System.Random rng = new System.Random();
        char[] chars = new char[5];
        for (int i = 0; i < chars.Length; i++)
        {
            chars[i] = alphabet[rng.Next(alphabet.Length)];
        }
        return new string(chars);
    }
}
