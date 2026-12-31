using UnityEngine;

/// <summary>
/// Camera zoom for every in-game mode (campaign, challenge, custom, online).
///
/// The game uses an orthographic camera pair (cameraLens for day, cameraLensNight
/// for night). Zooming changes orthographicSize on both, clamped to a sensible
/// range around the size the game computed for the current aspect ratio.
///
/// The HUD in this game is world-space (there is no Canvas): MotherBrain places
/// the anchor transforms (UIBottomRight, UIBottomLeft, UITopLeft, UITopRight,
/// UIBottomMid) once in Awake with cameraLens.ViewportToWorldPoint. Changing
/// orthographicSize moves those viewport corners in world space, so the HUD
/// would drift and scale with the map. To keep the HUD fixed in screen space we
/// re-place the anchors after every zoom change and counter-scale them by
/// currentSize / baseSize.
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

    // HUD anchors that must stay fixed in screen space.
    private Transform uiBottomRight;
    private Transform uiBottomLeft;
    private Transform uiTopLeft;
    private Transform uiTopRight;
    private Transform uiBottomMid;

    private Vector3 uiBottomRightScale;
    private Vector3 uiBottomLeftScale;
    private Vector3 uiTopLeftScale;
    private Vector3 uiTopRightScale;
    private Vector3 uiBottomMidScale;

    private bool anchorsCached;
    private MotherBrain brain;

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
        CacheAnchors();
    }

    /// <summary>
    /// Grab the HUD anchor transforms and their original local scales from the
    /// MotherBrain on the same GameObject. Called once; safe to call again.
    /// </summary>
    private void CacheAnchors()
    {
        if (anchorsCached)
        {
            return;
        }
        if (brain == null)
        {
            brain = GetComponent<MotherBrain>();
        }
        if (brain == null)
        {
            return;
        }
        uiBottomRight = brain.UIBottomRight;
        uiBottomLeft = brain.UIBottomLeft;
        uiTopLeft = brain.UITopLeft;
        uiTopRight = brain.UITopRight;
        uiBottomMid = brain.UIBottomMid;

        if (uiBottomRight != null) uiBottomRightScale = uiBottomRight.localScale;
        if (uiBottomLeft != null) uiBottomLeftScale = uiBottomLeft.localScale;
        if (uiTopLeft != null) uiTopLeftScale = uiTopLeft.localScale;
        if (uiTopRight != null) uiTopRightScale = uiTopRight.localScale;
        if (uiBottomMid != null) uiBottomMidScale = uiBottomMid.localScale;

        anchorsCached = true;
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
        // Only touch the HUD when the zoom actually changed. Re-placing the
        // world-space anchors every frame fought MotherBrain's own camera
        // clamp and left the whole HUD off-screen (black screen, only the
        // OnGUI +/- buttons visible).
        KeepHudInScreenSpace();
    }

    /// <summary>
    /// Re-place the HUD anchors at the current viewport corners and counter-scale
    /// them so they keep the same on-screen size at any zoom level.
    /// </summary>
    private void KeepHudInScreenSpace()
    {
        if (main == null || baseSize <= 0f)
        {
            return;
        }
        CacheAnchors();
        if (!anchorsCached)
        {
            return;
        }

        // At the default zoom the HUD is already where MotherBrain put it in
        // Awake; touching it here would only risk moving it off-screen.
        if (Mathf.Abs(currentSize - baseSize) < 0.0001f)
        {
            return;
        }

        float scale = currentSize / baseSize;

        if (uiBottomRight != null)
        {
            uiBottomRight.position = main.ViewportToWorldPoint(new Vector3(1f, 0f, 4f));
            uiBottomRight.localScale = uiBottomRightScale * scale;
        }
        if (uiBottomLeft != null)
        {
            uiBottomLeft.position = main.ViewportToWorldPoint(new Vector3(0f, 0f, 3f));
            uiBottomLeft.localScale = uiBottomLeftScale * scale;
        }
        if (uiTopLeft != null)
        {
            uiTopLeft.position = main.ViewportToWorldPoint(new Vector3(0f, 1f, 3f));
            uiTopLeft.localScale = uiTopLeftScale * scale;
        }
        if (uiTopRight != null)
        {
            uiTopRight.position = main.ViewportToWorldPoint(new Vector3(1f, 1f, 3f));
            uiTopRight.localScale = uiTopRightScale * scale;
        }
        if (uiBottomMid != null)
        {
            uiBottomMid.position = main.ViewportToWorldPoint(new Vector3(0.5f, 0f, 3f));
            uiBottomMid.localScale = uiBottomMidScale * scale;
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
