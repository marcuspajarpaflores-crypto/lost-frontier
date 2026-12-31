using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// Runtime diagnostics for the in-game (MotherBrain) scene.
///
/// The game had no visible error path: when something threw during map setup
/// the scene simply stayed black and only the IMGUI +/- zoom buttons were
/// drawn. This component listens to Application.logMessageReceived, keeps the
/// last few exceptions and errors, writes them to persistentDataPath/lf_errors.log
/// and draws them on screen so a device build reports the real failure.
///
/// It is created automatically after the scene loads and marked DontDestroyOnLoad,
/// so it survives the transition from the main menu into a match.
/// </summary>
public class ErrorOverlay : MonoBehaviour
{
    private const int MaxEntries = 8;
    private const float ShowForSeconds = 12f;

    private static ErrorOverlay instance;

    private static readonly List<string> entries = new List<string>();
    private static readonly List<float> shownAt = new List<float>();

    private static string logPath;

    public bool visible = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null)
        {
            return;
        }
        GameObject go = new GameObject("ErrorOverlay");
        UnityEngine.Object.DontDestroyOnLoad(go);
        instance = go.AddComponent<ErrorOverlay>();
    }

    private void Awake()
    {
        instance = this;
        if (logPath == null)
        {
            try
            {
                logPath = Path.Combine(Application.persistentDataPath, "lf_errors.log");
            }
            catch (Exception)
            {
                logPath = null;
            }
        }
        Application.logMessageReceived += HandleLog;
    }

    private void OnDestroy()
    {
        Application.logMessageReceived -= HandleLog;
        if (instance == this)
        {
            instance = null;
        }
    }

    private void HandleLog(string condition, string stackTrace, LogType type)
    {
        if (type != LogType.Exception && type != LogType.Error)
        {
            return;
        }
        StringBuilder sb = new StringBuilder();
        sb.Append(type == LogType.Exception ? "[EXCEPTION] " : "[ERROR] ");
        sb.Append(condition);
        if (!string.IsNullOrEmpty(stackTrace))
        {
            sb.Append('\n');
            sb.Append(stackTrace);
        }
        string entry = sb.ToString();

        entries.Add(entry);
        shownAt.Add(Time.realtimeSinceStartup);
        while (entries.Count > MaxEntries)
        {
            entries.RemoveAt(0);
            shownAt.RemoveAt(0);
        }

        try
        {
            if (logPath != null)
            {
                File.AppendAllText(logPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + entry + "\n\n");
            }
        }
        catch (Exception)
        {
            // Logging must never throw.
        }
    }

    private void Update()
    {
        // Drop entries that have timed out so the overlay does not cover the HUD forever.
        float now = Time.realtimeSinceStartup;
        for (int i = entries.Count - 1; i >= 0; i--)
        {
            if (now - shownAt[i] > ShowForSeconds)
            {
                entries.RemoveAt(i);
                shownAt.RemoveAt(i);
            }
        }
    }

    private void OnGUI()
    {
        if (!visible || entries.Count == 0)
        {
            return;
        }
        // Only draw over the in-game scene, not over the main menu.
        if (GameObject.Find("DATABASE") == null || !Application.isPlaying)
        {
            return;
        }

        GUI.depth = -10000000;
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = Mathf.Max(12, Screen.height / 48);
        style.wordWrap = true;
        style.normal.textColor = new Color(1f, 0.35f, 0.35f, 1f);

        float w = Screen.width * 0.92f;
        float x = Screen.width * 0.04f;
        float y = Screen.height * 0.04f;

        for (int i = 0; i < entries.Count; i++)
        {
            string text = entries[i];
            if (text.Length > 600)
            {
                text = text.Substring(0, 600) + "...";
            }
            float h = style.CalcHeight(new GUIContent(text), w);
            GUI.Label(new Rect(x, y, w, h), text, style);
            y += h + 4f;
        }
    }
}
