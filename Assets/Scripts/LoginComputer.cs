using System;
using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class LoginComputer : MonoBehaviour, IInteractable
{
    [Header("Answer")]
    public string correctId = "03";
    public int idLength = 2;
    public string officerName = "Dr. Carter";

    [Header("Computer clock (the weekday is worked out from the date)")]
    public int year = 2027;
    public int month = 1;
    public int day = 6;            // a Wednesday
    public int hour = 3;
    public int minute = 12;
    public float clockSpeed = 1f;  // 1 = real time
    public bool staticTime = true;   // true = the time never changes

    [Header("References")]
    public GameObject player;      // leave empty to auto-find
    public TMP_Text screenText;    // text on the 3D monitor

    public UnityEvent onSolved;
    public bool startPowered = false;     // false = dead until PowerOn() is called
    public Renderer screenRenderer;       // the glowing "Screen" cube (found automatically if empty)
    bool powered;

    DateTime start;
    double elapsed;
    string input = "";
    bool open, locked, solved;

    GameObject root;
    TMP_Text dateText, timeText, statusText;
    TMP_Text[] digitText;
    Image[] digitBox;
    AudioSource audioSrc;
    AudioClip keyClip, buzzClip, okClip;

    static readonly Color BoxEmpty = new Color(0.08f, 0.14f, 0.09f, 1f);
    static readonly Color BoxFilled = new Color(0.16f, 0.32f, 0.18f, 1f);

    void Awake()
    {
        audioSrc = gameObject.AddComponent<AudioSource>();
        audioSrc.playOnAwake = false;
        audioSrc.spatialBlend = 0f;
        keyClip = MakeTone(900f, 0.05f, false);
        buzzClip = MakeTone(110f, 0.6f, true);
        okClip = MakeTone(880f, 0.5f, false);
    }

    void Start()
    {
        if (!player)
        {
            var pc = FindAnyObjectByType<PlayerController>();
            if (pc) player = pc.gameObject;
        }
        start = new DateTime(year, month, day, hour, minute, 0);
        powered = startPowered;
        if (!screenRenderer && transform.parent)
        {
            var s = transform.parent.Find("Screen");
            if (s) screenRenderer = s.GetComponent<Renderer>();
        }
        SetScreenPower(powered);
        UIKit.EnsureEventSystem();
        BuildUI();
        root.SetActive(false);
    }

    public void Interact()
    {
        if (!powered) return;
        if (open || solved) return;
        open = true;
        input = "";
        statusText.text = "";
        Refresh();
        root.SetActive(true);
        GameTimer.SetPlayerControl(player, false);
    }

    public void PowerOn()
    {
        if (powered) return;
        powered = true;
        SetScreenPower(true);
        Beep(okClip);
    }

    void SetScreenPower(bool on)
    {
        if (!screenRenderer) return;
        var m = screenRenderer.material;
        if (m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", on ? new Color(0.03f, 0.22f, 0.08f) : Color.black);
        }
    }

    void Update()
    {
        if (!staticTime) elapsed += Time.deltaTime * clockSpeed;
        DateTime now = start.AddSeconds(elapsed);
        string date = now.ToString("dddd dd MMMM yyyy", CultureInfo.InvariantCulture).ToUpperInvariant();
        string time = now.ToString("HH:mm", CultureInfo.InvariantCulture);

        if (screenText)
        {
            if (!powered) screenText.text = "";
            else screenText.text = solved
                ? "<b>LOGGED IN</b>\n" + officerName.ToUpperInvariant()
                : "<b>NIGHT SHIFT SECURITY</b>\nSTAFF LOGIN REQUIRED\n\n" + date + "\n" + time +
                  "\n\n<size=70%>[E] LOG IN</size>";
        }

        if (!open) return;
        dateText.text = date;
        timeText.text = time;

        // Time ran out while the login screen was open
        if (GameTimer.Instance != null && GameTimer.Instance.IsOver)
        {
            open = false;
            root.SetActive(false);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape)) { Close(); return; }
        if (locked || solved) return;

        foreach (char c in Input.inputString)
        {
            if (c >= '0' && c <= '9') AddDigit(c);
            else if (c == '\b') Backspace();
        }
    }

    // ---------- Input ----------
    void AddDigit(char c)
    {
        if (locked || solved || input.Length >= idLength) return;
        input += c;
        Beep(keyClip);
        Refresh();
        if (input.Length == idLength) StartCoroutine(Check());
    }

    void Backspace()
    {
        if (locked || solved || input.Length == 0) return;
        input = input.Substring(0, input.Length - 1);
        Refresh();
    }

    void Clear()
    {
        if (locked || solved) return;
        input = "";
        Refresh();
    }

    IEnumerator Check()
    {
        locked = true;
        yield return new WaitForSeconds(0.3f);

        if (input == correctId)
        {
            solved = true;
            statusText.color = new Color(0.3f, 1f, 0.4f);
            statusText.text = "ACCESS GRANTED\nWELCOME, " + officerName.ToUpperInvariant();
            Beep(okClip);
            onSolved.Invoke();
            yield return new WaitForSeconds(1.8f);
            Close();
        }
        else
        {
            statusText.color = new Color(1f, 0.25f, 0.2f);
            statusText.text = "ACCESS DENIED - INCORRECT USER ID";
            Beep(buzzClip);
            yield return new WaitForSeconds(1f);
            input = "";                 // the login clears
            statusText.text = "";
            Refresh();
            locked = false;
        }
    }

    void Close()
    {
        open = false;
        root.SetActive(false);
        if (Time.timeScale > 0f) GameTimer.SetPlayerControl(player, true);
    }

    void Refresh()
    {
        for (int i = 0; i < idLength; i++)
        {
            bool filled = i < input.Length;
            digitText[i].text = filled ? input[i].ToString() : "";
            digitBox[i].color = filled ? BoxFilled : BoxEmpty;
        }
    }

    void Beep(AudioClip c) { audioSrc.PlayOneShot(c); }

    // ---------- UI ----------
    void BuildUI()
    {
        var canvas = UIKit.MakeCanvas("LoginCanvas", 250);
        root = canvas.gameObject;
        var c = new Vector2(0.5f, 0.5f);
        var green = new Color(0.5f, 1f, 0.55f);

        UIKit.MakePanel("Dim", canvas.transform, c, new Vector2(5000, 3000), Vector2.zero, new Color(0, 0, 0, 0.75f));
        var screen = UIKit.MakePanel("Screen", canvas.transform, c, new Vector2(1000, 900), Vector2.zero,
                                     new Color(0.03f, 0.07f, 0.04f, 0.98f)).transform;

        var title = UIKit.MakeText("Title", screen, c, new Vector2(900, 50), new Vector2(0, 390),
                                   "NIGHT SHIFT SECURITY SYSTEM", 38, green);
        title.fontStyle = FontStyles.Bold;

        dateText = UIKit.MakeText("Date", screen, c, new Vector2(900, 50), new Vector2(0, 330), "", 40, Color.white);
        timeText = UIKit.MakeText("Time", screen, c, new Vector2(900, 90), new Vector2(0, 270), "", 72, Color.white);
        timeText.fontStyle = FontStyles.Bold;

        UIKit.MakeText("Prompt", screen, c, new Vector2(900, 40), new Vector2(0, 205),
               "ENTER " + idLength + "-DIGIT USER ID", 32, green);

        digitText = new TMP_Text[idLength];
        digitBox = new Image[idLength];
        for (int i = 0; i < idLength; i++)
        {
            float x = (i - (idLength - 1) / 2f) * 120f;
            digitBox[i] = UIKit.MakePanel("Box" + i, screen, c, new Vector2(100, 120), new Vector2(x, 130), BoxEmpty);
            digitText[i] = UIKit.MakeText("Digit" + i, digitBox[i].transform, c, new Vector2(100, 120), Vector2.zero,
                                          "", 72, Color.white);
            digitText[i].fontStyle = FontStyles.Bold;
        }

        statusText = UIKit.MakeText("Status", screen, c, new Vector2(900, 80), new Vector2(0, 40), "", 30, Color.white);

        string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "CLR", "0", "DEL" };
        for (int i = 0; i < keys.Length; i++)
        {
            string k = keys[i];
            Vector2 pos = new Vector2(((i % 3) - 1) * 110f, -20f - (i / 3) * 85f);
            var b = UIKit.MakeButton("Key" + k, screen, c, new Vector2(100, 75), pos, 34, out var label);
            label.text = k;
            b.onClick.AddListener(() =>
            {
                if (k == "CLR") Clear();
                else if (k == "DEL") Backspace();
                else AddDigit(k[0]);
            });
        }

        var close = UIKit.MakeButton("LogOff", screen, c, new Vector2(300, 60), new Vector2(0, -385), 28, out var cl);
        cl.text = "LOG OFF  (ESC)";
        close.onClick.AddListener(Close);
    }

    static AudioClip MakeTone(float freq, float seconds, bool square)
    {
        const int rate = 44100;
        int n = (int)(rate * seconds);
        var data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)rate;
            float env = Mathf.Clamp01(1f - i / (float)n);
            float s = Mathf.Sin(2f * Mathf.PI * freq * t);
            if (square) s = Mathf.Sign(s) * 0.6f;
            data[i] = s * env * 0.5f;
        }
        var clip = AudioClip.Create("Tone", n, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
