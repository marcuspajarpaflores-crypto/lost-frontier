using GooglePlayGames;
using GooglePlayGames.BasicApi;
using UnityEngine;

// Runs in the splashscreen scene. On a re-signed APK the Play Games SDK is not
// usable (certificate mismatch), and PlayGamesPlatform.Activate() can throw.
// That exception used to escape Awake() and abort the scene, leaving a black
// screen. Cloud saves are optional, so the whole setup is now best-effort.
public class GooglePlaySavedGameSetup : MonoBehaviour
{
    private void Awake()
    {
        try
        {
            PlayGamesClientConfiguration configuration =
                new PlayGamesClientConfiguration.Builder().EnableSavedGames().Build();
            PlayGamesPlatform.InitializeInstance(configuration);
            PlayGamesPlatform.DebugLogEnabled = true;
            PlayGamesPlatform.Activate();
        }
        catch (System.Exception e)
        {
            Debug.Log("Google Play Games saved-game setup unavailable: " + e.Message);
        }
    }
}
