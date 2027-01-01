using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance { get; private set; }

    [Header("Time")]
    public float totalSeconds = 900f;      // 15 minutes
    public float warningSeconds = 60f;     // timer flashes red below this
    public bool startOnPlay = true;

    [Header("References")]
    public GameObject player;              // leave empty to auto-find

    public UnityEvent onTimeUp;

    public float Remaining { get; private set; }
    public bool Running { get; private set; }
    public bool IsOver { get; private set; }
    [HideInInspector] public bool paused;

    TMP_Text timerText, popupText;
    GameObject gameOverRoot;
    float popupTimer;

    void Awake() { Instance = this; }

    void Start()
    {
        if (!player)
        {
            var pc = FindAnyObjectByType<PlayerController>();
            if (pc) player = pc.gameObject;
        }
        Remaining = totalSeconds;
        Running = startOnPlay;
        UIKit.EnsureEventSystem();
        BuildHUD();
        BuildGameOver();
    }

    void Update()
    {
        if (Running && !IsOver && !paused)
        {
            Remaining -= Time.deltaTime;
            if (Remaining <= 0f) { Remaining = 0f; TimeUp(); }
        }
        UpdateHUD();
    }

    // ---------- Public API ----------
    public void AddPenalty(float seconds)
    {
        if (IsOver || !Running) return;
        Remaining -= seconds;
        popupText.text = "-" + Mathf.RoundToInt(seconds) + "s";
        popupTimer = 2f;
        if (Remaining <= 0f) { Remaining = 0f; TimeUp(); }
    }

    public void StartTimer() { Running = true; }

    // Hook this to your final puzzle's On Solved event so the clock stops when the player wins
    public void StopTimer() { Running = false; }

    // Turns player scripts and the cursor on or off (used by the timer and the hint book)
    public static void SetPlayerControl(GameObject player, bool on)
    {
        if (player)
        {
            var pc = player.GetComponent<PlayerController>();
            if (pc) pc.enabled = on;
            var pi = player.GetComponent<PlayerInteractor>();
            if (pi)
            {
                pi.enabled = on;
                if (!on && pi.prompt) pi.prompt.SetActive(false);
            }
            var ph = player.GetComponent<PlayerHolder>();
            if (ph) ph.enabled = on;
        }
        Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !on;
    }

    // ---------- Time up ----------
    void TimeUp()
    {
        if (IsOver) return;
        IsOver = true;
        Running = false;
        onTimeUp.Invoke();
        SetPlayerControl(player, false);
        gameOverRoot.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    void Restart()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ---------- UI ----------
    void BuildHUD()
    {
        var canvas = UIKit.MakeCanvas("TimerCanvas", 90);
        var top = new Vector2(0.5f, 1f);
        UIKit.MakePanel("TimerBack", canvas.transform, top, new Vector2(300, 100), new Vector2(0, -55), new Color(0, 0, 0, 0.55f));
        timerText = UIKit.MakeText("Timer", canvas.transform, top, new Vector2(300, 70), new Vector2(0, -42), "00:00", 56, Color.white);
        timerText.fontStyle = FontStyles.Bold;
        UIKit.MakeText("HintReminder", canvas.transform, top, new Vector2(300, 28), new Vector2(0, -85), "[H] Hint book", 20, new Color(0.7f, 0.7f, 0.7f));
        popupText = UIKit.MakeText("Penalty", canvas.transform, top, new Vector2(300, 50), new Vector2(0, -135), "", 36, new Color(1f, 0.3f, 0.3f, 0f));
        popupText.fontStyle = FontStyles.Bold;
    }

    void UpdateHUD()
    {
        int total = Mathf.CeilToInt(Remaining);
        timerText.text = (total / 60).ToString("00") + ":" + (total % 60).ToString("00");

        if (Remaining <= warningSeconds && !IsOver)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 6f);
            timerText.color = Color.Lerp(Color.white, new Color(1f, 0.15f, 0.1f), pulse);
        }
        else timerText.color = IsOver ? new Color(1f, 0.15f, 0.1f) : Color.white;

        if (popupTimer > 0f)
        {
            popupTimer -= Time.unscaledDeltaTime;
            popupText.color = new Color(1f, 0.3f, 0.3f, Mathf.Clamp01(popupTimer));
        }
    }

    void BuildGameOver()
    {
        var canvas = UIKit.MakeCanvas("GameOverCanvas", 300);
        gameOverRoot = canvas.gameObject;
        var c = new Vector2(0.5f, 0.5f);
        UIKit.MakePanel("Dim", canvas.transform, c, new Vector2(5000, 3000), Vector2.zero, new Color(0, 0, 0, 0.88f));
        var title = UIKit.MakeText("Title", canvas.transform, c, new Vector2(1200, 160), new Vector2(0, 120), "TIME'S UP", 120, new Color(1f, 0.15f, 0.1f));
        title.fontStyle = FontStyles.Bold;
        UIKit.MakeText("Message", canvas.transform, c, new Vector2(1200, 80), Vector2.zero, "The signal is lost. You did not escape in time.", 40, Color.white);
        var btn = UIKit.MakeButton("Restart", canvas.transform, c, new Vector2(320, 80), new Vector2(0, -130), 36, out var label);
        label.text = "RESTART";
        btn.onClick.AddListener(Restart);
        gameOverRoot.SetActive(false);
    }
}

// ---------- Small UI helper shared by the timer and the hint book ----------
public static class UIKit
{
    public static Canvas MakeCanvas(string name, int order)
    {
        var go = new GameObject(name);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    public static RectTransform MakeRect(string name, Transform parent, Vector2 anchor, Vector2 size, Vector2 pos)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;
        return rt;
    }

    public static Image MakePanel(string name, Transform parent, Vector2 anchor, Vector2 size, Vector2 pos, Color c)
    {
        var rt = MakeRect(name, parent, anchor, size, pos);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = c;
        return img;
    }

    public static TMP_Text MakeText(string name, Transform parent, Vector2 anchor, Vector2 size, Vector2 pos,
                                    string s, float fontSize, Color color,
                                    TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var rt = MakeRect(name, parent, anchor, size, pos);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = s;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = align;
        t.raycastTarget = false;
        return t;
    }

    public static Button MakeButton(string name, Transform parent, Vector2 anchor, Vector2 size, Vector2 pos,
                                    float fontSize, out TMP_Text label)
    {
        var rt = MakeRect(name, parent, anchor, size, pos);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = Color.white;
        var b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        SetNormal(b, new Color(0.16f, 0.22f, 0.16f, 0.95f));
        label = MakeText("Label", rt, new Vector2(0.5f, 0.5f), size - new Vector2(30, 10), Vector2.zero, "", fontSize, Color.white);
        return b;
    }

    public static void SetNormal(Button b, Color normal)
    {
        var cb = b.colors;
        cb.normalColor = normal;
        cb.selectedColor = normal;
        cb.highlightedColor = Color.Lerp(normal, Color.white, 0.2f);
        cb.pressedColor = Color.Lerp(normal, Color.white, 0.35f);
        cb.disabledColor = new Color(0.1f, 0.1f, 0.1f, 0.9f);
        b.colors = cb;
    }

    public static void EnsureEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null) return;
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }
}
