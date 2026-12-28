using UnityEngine;

// Lost Frontier 1.0.5 shipped with Google Play Games sign-in wired into the
// DBload scene. On a re-signed / sideloaded APK the Play Games SDK cannot
// authenticate (the signing certificate no longer matches the one registered
// with the Play Console), and the old code let that failure propagate out of
// Awake() — which aborts the scene load and leaves the game on a black screen.
//
// The sign-in is now best-effort: it is attempted inside a try/catch and any
// failure is logged and ignored. The game is fully playable offline, so no
// gameplay depends on this succeeding.
public class GPGSignIn : MonoBehaviour
{
    private void Awake()
    {
        try
        {
            Social.localUser.Authenticate(success =>
            {
                if (success)
                {
                    Debug.Log("Authentication successful");
                }
                else
                {
                    Debug.Log("Authentication failed (ignored)");
                }
            });
        }
        catch (System.Exception e)
        {
            Debug.Log("Google Play Games sign-in unavailable: " + e.Message);
        }
    }
}
