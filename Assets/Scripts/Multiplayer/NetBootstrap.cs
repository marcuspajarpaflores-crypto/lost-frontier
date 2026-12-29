using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

/// <summary>
/// Creates the NetworkManager / UnityTransport / NetGameSync objects at runtime.
///
/// The project is a decompiled reconstruction whose scenes are large YAML files;
/// adding NetworkManager components to them by hand is fragile. Building the
/// network objects in code keeps the existing scenes untouched and means the
/// single-player and hotseat paths never see a NetworkManager at all.
/// </summary>
public static class NetBootstrap
{
    private static NetworkManager manager;
    private static UnityTransport transport;

    public static UnityTransport Transport
    {
        get
        {
            EnsureNetworkManager();
            return transport;
        }
    }

    public static NetworkManager Manager
    {
        get
        {
            EnsureNetworkManager();
            return manager;
        }
    }

    public static void EnsureNetworkManager()
    {
        if (manager != null)
        {
            return;
        }
        if (NetworkManager.Singleton != null)
        {
            manager = NetworkManager.Singleton;
            transport = manager.GetComponent<UnityTransport>();
            if (transport == null)
            {
                transport = manager.gameObject.AddComponent<UnityTransport>();
            }
            EnsureSyncObject();
            return;
        }

        GameObject go = new GameObject("NetworkManager");
        Object.DontDestroyOnLoad(go);
        transport = go.AddComponent<UnityTransport>();
        manager = go.AddComponent<NetworkManager>();
        manager.NetworkConfig = new NetworkConfig
        {
            NetworkTransport = transport,
            EnableSceneManagement = false,
            ConnectionApproval = false
        };
        EnsureSyncObject();
    }

    private static void EnsureSyncObject()
    {
        if (manager == null)
        {
            return;
        }
        if (manager.gameObject.GetComponent<NetGameSync>() == null)
        {
            manager.gameObject.AddComponent<NetGameSync>();
        }
    }
}
