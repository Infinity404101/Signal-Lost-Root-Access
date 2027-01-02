using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class MemoryPuzzle : MonoBehaviour
{
    public enum State { Idle, Showing, Input, Solved }

    public static readonly Color[] DefaultColours = {
        new Color(1f, 0.15f, 0.15f),   // 1 red
        new Color(0.2f, 0.5f, 1f),     // 2 blue
        new Color(0.15f, 1f, 0.3f),    // 3 green
        new Color(1f, 0.85f, 0.1f) };  // 4 yellow

    [Header("Monitors (index 0-3)")]
    public Renderer[] monitorScreens = new Renderer[4];
    public Color[] colours = (Color[])DefaultColours.Clone();
    public TMP_Text messageText;

    [Header("Sequence (0 = monitor 1 ... 3 = monitor 4)")]
    public int[] sequence = { 0, 2, 1, 3 };
    public bool randomiseEachRun = false;
    public float startDelay = 1f;
    public float flashTime = 0.6f;
    public float gapTime = 0.3f;

    [Header("Emergency exit")]
    public GameObject emergencyExit;      // starts hidden
    public Transform exitDoor;            // pivot at the hinge
    public Vector3 exitDoorOpenRotation = new Vector3(0, 100, 0);
    public float exitOpenTime = 1.2f;
    public UnityEvent onSolved;

    State state = State.Idle;
    int progress;
    AudioSource audioSrc;
    AudioClip[] tones;
    AudioClip buzz, success;

    public bool startPowered = true;      // untick so it waits for the network
    bool powered;
    const string LockedMessage =
        "EMERGENCY ACCESS LOCKED \u2013 COMPLETE THE SECURITY MEMORY TEST.\n\n<size=70%>[E] START</size>";

    void Awake()
    {
        audioSrc = gameObject.AddComponent<AudioSource>();
        audioSrc.playOnAwake = false;
        audioSrc.spatialBlend = 1f;
        audioSrc.minDistance = 3f;
        audioSrc.maxDistance = 20f;

        float[] freqs = { 330f, 440f, 554f, 659f };
        tones = new AudioClip[4];
        for (int i = 0; i < 4; i++) tones[i] = MakeTone(freqs[i], 0.35f, false);
        buzz = MakeTone(110f, 0.7f, true);
        success = MakeTone(880f, 0.7f, false);
    }

    void Start()
    {
        powered = startPowered;
        if (emergencyExit) emergencyExit.SetActive(false);

        if (powered) { SetMessage(LockedMessage); DimAll(); }
        else
        {
            SetMessage("NO NETWORK SIGNAL\n<size=70%>CAMERA FEEDS OFFLINE</size>");
            for (int i = 0; i < monitorScreens.Length; i++) Glow(monitorScreens[i], Color.black, 0f);
        }
    }

    public void PowerOn()
    {
        if (powered) return;
        powered = true;
        SetMessage(LockedMessage);
        DimAll();
        audioSrc.PlayOneShot(success);
    }

    void Update()
    {
        if (!powered || state != State.Idle) return;
        for (int i = 0; i < monitorScreens.Length; i++)       // slow idle pulse
            Glow(monitorScreens[i], colours[i], 0.3f + 0.25f * Mathf.Sin(Time.time * 2f + i * 1.5f));
    }

    // Called by the terminal monitor
    public void StartOrReplay()
    {
        if (!powered) return;

        if (state == State.Idle)
        {
            if (randomiseEachRun)
                for (int i = 0; i < sequence.Length; i++) sequence[i] = Random.Range(0, monitorScreens.Length);
            StartCoroutine(PlaySequence());
        }
        else if (state == State.Input)
        {
            StartCoroutine(PlaySequence());                  // replay
        }
    }

    // Called by the control panel buttons
    public void Press(int index)
    {
        if (!powered || state != State.Input) return;

        if (index == sequence[progress])
        {
            progress++;
            StartCoroutine(Flash(index, 0.25f));
            if (progress >= sequence.Length)
            {
                state = State.Solved;
                StartCoroutine(Solve());
            }
            else SetInputMessage();
        }
        else
        {
            StartCoroutine(Fail());
        }
    }

    IEnumerator PlaySequence()
    {
        state = State.Showing;
        progress = 0;
        SetMessage("WATCH THE SEQUENCE");
        DimAll();
        yield return new WaitForSeconds(startDelay);

        foreach (int i in sequence)
        {
            yield return Flash(i, flashTime);
            yield return new WaitForSeconds(gapTime);
        }

        state = State.Input;
        SetInputMessage();
    }

    IEnumerator Flash(int i, float duration)
    {
        Glow(monitorScreens[i], colours[i], 3f);
        audioSrc.PlayOneShot(tones[i % tones.Length]);
        yield return new WaitForSeconds(duration);
        Glow(monitorScreens[i], colours[i], 0.15f);
    }

    IEnumerator Fail()
    {
        state = State.Showing;                               // blocks input
        SetMessage("INCORRECT \u2013 ACCESS DENIED");
        audioSrc.PlayOneShot(buzz);
        for (int i = 0; i < monitorScreens.Length; i++) Glow(monitorScreens[i], DefaultColours[0], 3f);
        yield return new WaitForSeconds(1.2f);
        yield return PlaySequence();                         // replay the same sequence
    }

    IEnumerator Solve()
    {
        yield return new WaitForSeconds(0.4f);
        SetMessage("ACCESS GRANTED\n<size=70%>EMERGENCY EXIT OPEN</size>");
        for (int i = 0; i < monitorScreens.Length; i++) Glow(monitorScreens[i], DefaultColours[2], 2.5f);
        audioSrc.PlayOneShot(success);

        if (emergencyExit)
        {
            var t = emergencyExit.transform;
            Vector3 full = t.localScale;
            emergencyExit.SetActive(true);
            for (float k = 0; k < 1; k += Time.deltaTime / 0.5f)
            {
                t.localScale = new Vector3(full.x, Mathf.Max(0.01f, full.y * k), full.z);
                yield return null;
            }
            t.localScale = full;
        }

        if (exitDoor)
        {
            Quaternion a = exitDoor.localRotation;
            Quaternion b = a * Quaternion.Euler(exitDoorOpenRotation);
            for (float k = 0; k < 1; k += Time.deltaTime / exitOpenTime)
            {
                exitDoor.localRotation = Quaternion.Slerp(a, b, Mathf.SmoothStep(0, 1, k));
                yield return null;
            }
            exitDoor.localRotation = b;
        }

        onSolved.Invoke();
    }

    // ---------- helpers ----------
    void SetInputMessage()
    {
        SetMessage("REPEAT THE SEQUENCE\n" + progress + " / " + sequence.Length +
                   "\n\n<size=60%>[E] on this screen to replay</size>");
    }

    void SetMessage(string s) { if (messageText) messageText.text = s; }

    void DimAll()
    {
        for (int i = 0; i < monitorScreens.Length; i++) Glow(monitorScreens[i], colours[i], 0.15f);
    }

    static void Glow(Renderer r, Color c, float e)
    {
        if (!r) return;
        var m = r.material;
        var baseCol = new Color(c.r * 0.25f, c.g * 0.25f, c.b * 0.25f, 1f);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", baseCol);
        if (m.HasProperty("_Color")) m.SetColor("_Color", baseCol);
        if (m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", new Color(c.r * e, c.g * e, c.b * e, 1f));
        }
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
            data[i] = s * env * 0.6f;
        }
        var clip = AudioClip.Create("Tone", n, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}