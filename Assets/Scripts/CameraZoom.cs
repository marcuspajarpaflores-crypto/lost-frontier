using UnityEngine;

/// <summary>
/// Camera zoom for every in-game mode (campaign, challenge, custom, online).
///
/// The game uses an orthographic camera pair (cameraLens for day, cameraLensNight
/// for night). Zooming changes orthographicSize on both, clamped to a sensible
/// range around the size the game computed for the current aspect ratio.
///
/// Controls:
///   - Mouse wheel (desktop)
///   - Two-finger pinch (touch)
///   - "+" / "-" keys
///   - On-screen + / - buttons (touch players)
/// </summary>
public class CameraZoom : MonoBehaviour
{
    public Camera main;
    public Camera night;

    /// <summary>Zoom range as a multiplier of the initial orthographic size.</summary>
    public float minFactor = 0.6f;
    public float maxFactor = 1.8f;

    private float baseSize;
    private float currentSize;
    private float lastPinchDistance;
    private bool pinchActive;

    private void Start()
    {
        if (main == null)
        {
            main = Camera.main;
        }
        if (main != null)
        {
            baseSize = main.orthographicSize;
            currentSize = baseSize;
        }
    }

    private void Update()
    {
        if (main == null)
        {
            return;
        }
        if (baseSize <= 0f)
        {
            baseSize = main.orthographicSize;
            currentSize = baseSize;
        }

        float delta = 0f;

        // Mouse wheel.
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            delta -= scroll * 0.1f;
        }

        // Two-finger pinch.
        if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);
            float dist = Vector2.Distance(t0.position, t1.position);
            if (!pinchActive)
            {
                pinchActive = true;
                lastPinchDistance = dist;
            }
            else
            {
                float diff = dist - lastPinchDistance;
                delta -= diff * 0.01f;
                lastPinchDistance = dist;
            }
        }
        else
        {
            pinchActive = false;
        }

        // Keyboard.
        if (Input.GetKeyDown("+") || Input.GetKeyDown("="))
        {
            delta -= 0.15f;
        }
        if (Input.GetKeyDown("-"))
        {
            delta += 0.15f;
        }

        if (Mathf.Abs(delta) > 0.0001f)
        {
            Apply(currentSize + delta * baseSize);
        }
    }

    private void Apply(float size)
    {
        float min = baseSize * minFactor;
        float max = baseSize * maxFactor;
        currentSize = Mathf.Clamp(size, min, max);
        main.orthographicSize = currentSize;
        if (night != null)
        {
            night.orthographicSize = currentSize;
        }
    }

    private void OnGUI()
    {
        if (main == null)
        {
            return;
        }
        float size = 56f;
        float margin = 16f;
        float x = Screen.width - size - margin;
        float y = Screen.height - (size * 2f) - margin - 8f;

        if (GUI.Button(new Rect(x, y, size, size), "+"))
        {
            Apply(currentSize - baseSize * 0.15f);
        }
        if (GUI.Button(new Rect(x, y + size + 8f, size, size), "-"))
        {
            Apply(currentSize + baseSize * 0.15f);
        }
    }
}
