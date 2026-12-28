using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Replacement for the removed UnityEngine.Analytics.CustomEvent API.
///
/// The original game reported a handful of progression events (Story_N / Challenge_N
/// first-clear events) to the legacy Unity Analytics service. That service and its
/// module no longer exist in Unity 6, so the calls are kept at the call sites but
/// routed here. Nothing is transmitted: the events are only written to the log when
/// a development build is running, so the game's behaviour is unchanged and no
/// network dependency is introduced.
/// </summary>
public static class LegacyAnalytics
{
    public static void CustomEvent(string eventName, IDictionary<string, object> parameters)
    {
        if (Debug.isDebugBuild)
        {
            string detail = string.Empty;
            if (parameters != null)
            {
                foreach (KeyValuePair<string, object> pair in parameters)
                {
                    detail += pair.Key + "=" + (pair.Value == null ? "null" : pair.Value.ToString()) + " ";
                }
            }
            Debug.Log("[LegacyAnalytics] " + eventName + " " + detail);
        }
    }
}
