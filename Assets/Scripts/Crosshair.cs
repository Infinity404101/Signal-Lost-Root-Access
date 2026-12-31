using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    public PlayerInteractor interactor;       // leave empty to auto-find
    public float size = 8f;                   // dot size in pixels
    public float activeSize = 16f;            // size when looking at something interactable
    public Color idleColour = new Color(1f, 1f, 1f, 0.6f);
    public Color activeColour = new Color(0.3f, 1f, 0.4f, 1f);
    public bool showRing = true;
    public float smoothing = 14f;

    Image dot, ring;
    float current;

    void Start()
    {
        if (!interactor) interactor = FindAnyObjectByType<PlayerInteractor>();
        current = size;
        Build();
    }

    void Build()
    {
        var canvas = UIKit.MakeCanvas("CrosshairCanvas", 80);
        var c = new Vector2(0.5f, 0.5f);

        if (showRing)
        {
            ring = UIKit.MakePanel("Ring", canvas.transform, c, Vector2.one * 40f, Vector2.zero, Color.white);
            ring.sprite = MakeRing();
            ring.raycastTarget = false;
        }
        dot = UIKit.MakePanel("Dot", canvas.transform, c, Vector2.one * size, Vector2.zero, idleColour);
        dot.sprite = MakeCircle();
        dot.raycastTarget = false;
    }

    void Update()
    {
        if (!dot) return;

        // Hide while the cursor is free (switch panel, hint book, notebook reading, game over)
        bool cursorLocked = Cursor.lockState == CursorLockMode.Locked;
        bool ready = cursorLocked && interactor != null && interactor.enabled;
        dot.gameObject.SetActive(ready);
        if (ring) ring.gameObject.SetActive(ready);
        if (!ready) return;

        bool hovering = interactor.CurrentTarget != null;
        float target = hovering ? activeSize : size;
        current = Mathf.Lerp(current, target, smoothing * Time.deltaTime);

        dot.rectTransform.sizeDelta = Vector2.one * current;
        dot.color = hovering ? activeColour : idleColour;

        if (ring)
        {
            ring.color = hovering ? activeColour : new Color(1f, 1f, 1f, 0f);
            ring.rectTransform.sizeDelta = Vector2.one * (current * 2.4f);
        }
    }

    static Sprite MakeCircle()
    {
        const int n = 64;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01((1f - d) * 8f)));
            }
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
    }

    static Sprite MakeRing()
    {
        const int n = 64;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                float a = Mathf.Clamp01((1f - Mathf.Abs(d - 0.85f) * 12f));
                t.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
    }
}