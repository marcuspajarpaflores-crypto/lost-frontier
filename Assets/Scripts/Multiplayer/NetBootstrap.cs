using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Creates the Photon Fusion 2 NetworkRunner (and its scene manager) at runtime.
///
/// The project is a decompiled reconstruction whose scenes are large YAML files;
/// adding a NetworkRunner component to them by hand is fragile. Building the
/// runner in code keeps the existing scenes untouched and means the single-player
/// and hotseat paths never see a runner at all.
///
/// Fusion 2 replaces the previous Unity Netcode for GameObjects NetworkManager +
/// UnityTransport + Unity Relay stack.
/// </summary>
public static class NetBootstrap
{
    private static NetworkRunner runner;
    private static NetworkSceneManagerDefault sceneManager;

    /// <summary>The runner for the current session, created on first use.</summary>
    public static NetworkRunner Runner
    {
        get { return EnsureRunner(); }
    }

    /// <summary>
    /// The scene the runner starts in. Fusion needs a valid SceneRef; the menu
    /// scene is where the online lobby lives, so the session starts there and the
    /// match scene ("main") is loaded later by NetGameSync.
    /// </summary>
    public static SceneRef MenuScene
    {
        get
        {
            Scene active = SceneManager.GetActiveScene();
            if (active.IsValid() && active.buildIndex >= 0)
            {
                return SceneRef.FromIndex(active.buildIndex);
            }
            return SceneRef.FromIndex(0);
        }
    }

    public static NetworkRunner EnsureRunner()
    {
        if (runner != null)
        {
            return runner;
        }

        // Reuse an existing runner if one is already in the scene.
        NetworkRunner existing = Object.FindObjectOfType<NetworkRunner>();
        if (existing != null)
        {
            runner = existing;
            return runner;
        }

        GameObject go = new GameObject("NetworkRunner");
        Object.DontDestroyOnLoad(go);
        runner = go.AddComponent<NetworkRunner>();
        // The host and clients both feed input; the game is turn-based so this is
        // only used for the local player's own commands.
        runner.ProvideInput = true;
        return runner;
    }

    /// <summary>The Fusion scene manager used to load the match scene on every peer.</summary>
    public static NetworkSceneManagerDefault EnsureSceneManager(NetworkRunner forRunner)
    {
        if (sceneManager != null)
        {
            return sceneManager;
        }
        if (forRunner == null)
        {
            return null;
        }
        sceneManager = forRunner.GetComponent<NetworkSceneManagerDefault>();
        if (sceneManager == null)
        {
            sceneManager = forRunner.gameObject.AddComponent<NetworkSceneManagerDefault>();
        }
        return sceneManager;
    }
}
