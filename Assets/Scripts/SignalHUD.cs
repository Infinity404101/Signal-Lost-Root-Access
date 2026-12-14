using UnityEngine;
using UnityEngine.UI;


public class SignalHUD : MonoBehaviour
{
    public SignalDetector detector;
    public Vector2 barSize = new Vector2(360, 26);
    public float bottomMargin = 70f;
    public bool showArrow = true;
    public Gradient color;

    Image fill, arrow;
    GameObject canvasGO;

    void Start()
    {
        if (!detector) detector = GetComponent<SignalDetector>();

        if (color == null || color.colorKeys.Length < 2)
        {
            color = new Gradient();
            color.SetKeys(
                new[] {
                    new GradientColorKey(new Color(0.1f, 0.8f, 0.3f), 0f),
                    new GradientColorKey(Color.yellow, 0.5f),
                    new GradientColorKey(new Color(1f, 0.2f, 0.1f), 1f) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) });
        }
        Build();
    }

    void Build()
    {
        canvasGO = new GameObject("SignalHUD_Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        Sprite square = MakeSquare();
        Sprite tri = MakeTriangle();

        MakeImage("Frame", square, barSize + new Vector2(8, 8), new Vector2(0, bottomMargin), new Color(0, 0, 0, 0.7f));
        MakeImage("Back", square, barSize, new Vector2(0, bottomMargin), new Color(0.15f, 0.15f, 0.15f, 0.9f));

        fill = MakeImage("Fill", square, barSize, new Vector2(0, bottomMargin), Color.green);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = 0;
        fill.fillAmount = 0f;

        arrow = MakeImage("Arrow", tri, new Vector2(48, 48), new Vector2(0, bottomMargin + 55), Color.white);
        arrow.gameObject.SetActive(false);
    }

    Image MakeImage(string name, Sprite sprite, Vector2 size, Vector2 pos, Color c)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(canvasGO.transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = c;
        img.raycastTarget = false;
        return img;
    }

    void Update()
    {
        if (!detector || !fill) return;

        bool on = detector.IsActive;
        if (canvasGO.activeSelf != on) canvasGO.SetActive(on);
        if (!on) return;

        float s = detector.Signal;
        fill.fillAmount = s;
        fill.color = color.Evaluate(s);

        var target = detector.NearestInRange;
        bool show = showArrow && target != null && s > detector.threshold;
        arrow.gameObject.SetActive(show);
        if (show)
        {
            Vector3 local = detector.origin.InverseTransformPoint(target.transform.position);
            float angle = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
            arrow.rectTransform.localRotation = Quaternion.Euler(0, 0, -angle);
            arrow.color = color.Evaluate(s);
        }
    }

    void OnDestroy() { if (canvasGO) Destroy(canvasGO); }

    static Sprite MakeSquare()
    {
        var t = new Texture2D(4, 4);
        var px = new Color[16];
        for (int i = 0; i < 16; i++) px[i] = Color.white;
        t.SetPixels(px); t.Apply();
        return Sprite.Create(t, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
    }

    static Sprite MakeTriangle()
    {
        const int n = 64;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float half = (1f - y / (float)n) * 0.5f * n;   
                bool inside = Mathf.Abs(x - n * 0.5f) <= half;
                t.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
    }
}