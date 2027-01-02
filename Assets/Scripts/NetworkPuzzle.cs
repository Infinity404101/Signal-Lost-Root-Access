using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class NetworkPuzzle : MonoBehaviour
{
    [Header("Parts (index 0-2 = cable A, B, C / port 1, 2, 3)")]
    public NetworkCable[] cables = new NetworkCable[3];
    public NetworkPort[] ports = new NetworkPort[3];
    public TMP_Text statusText;
    public Renderer networkLamp;

    [Header("Solution: the port number (1-3) for cable A, B, C")]
    public int[] correctPort = { 2, 3, 1 };
    public float resetDelay = 1.8f;

    public bool startPowered = false;     // false = dead until PowerOn() is called
    bool powered;

    public UnityEvent onSolved;

    static readonly Color Off = new Color(0.25f, 0.03f, 0.03f);
    static readonly Color Amber = new Color(1f, 0.6f, 0.1f);
    static readonly Color Green = new Color(0.1f, 1f, 0.3f);
    static readonly Color Red = new Color(1f, 0.1f, 0.1f);

    readonly int[] cableInPort = { -1, -1, -1 };   // which cable sits in each port
    int selected = -1;
    bool locked, solved;
    AudioSource audioSrc;
    AudioClip plugClip, buzz, success;

    void Awake()
    {
        audioSrc = gameObject.AddComponent<AudioSource>();
        audioSrc.playOnAwake = false;
        audioSrc.spatialBlend = 1f;
        audioSrc.minDistance = 3f;
        audioSrc.maxDistance = 20f;
        plugClip = MakeTone(600f, 0.08f, false);
        buzz = MakeTone(110f, 0.7f, true);
        success = MakeTone(880f, 0.6f, false);
    }

    void Start()
    {
        powered = startPowered;
        if (powered)
        {
            Glow(networkLamp, Red, 2f);
            RefreshPorts();
            ShowIdle();
        }
        else
        {
            Glow(networkLamp, Off, 0f);
            PaintPorts(Off, 0f);
            SetStatus("NO POWER\n<size=65%>LOG IN AT THE SECURITY DESK</size>");
        }
    }

    public void PowerOn()
    {
        if (powered) return;
        powered = true;
        Glow(networkLamp, Red, 2f);
        RefreshPorts();
        ShowIdle();
        Play(success);
    }

    // ---------- Called by cables, ports and the button ----------
    public void SelectCable(int c)
    {
        if (!powered || locked || solved) return;

        int p = PortOf(c);
        if (p >= 0) Unplug(p);                       // pressing a plugged cable pulls it out
        else if (selected == c)                      // pressing the selected cable again cancels
        {
            cables[c].SetSelected(false);
            selected = -1;
            UpdateStatus();
            return;
        }

        if (selected >= 0 && selected != c) cables[selected].SetSelected(false);
        selected = c;
        cables[c].SetSelected(true);
        Play(plugClip);
        SetStatus("CABLE " + Letter(c) + " SELECTED\n<size=65%>choose a port</size>");
    }

    public void PressPort(int p)
    {
        if (!powered || locked || solved) return;

        if (selected >= 0)
        {
            if (cableInPort[p] >= 0) { SetStatus("PORT " + (p + 1) + " IS IN USE"); return; }
            cableInPort[p] = selected;
            cables[selected].SetSelected(false);
            cables[selected].MoveTo(ports[p].socket);
            selected = -1;
            Play(plugClip);
            RefreshPorts();
            UpdateStatus();
        }
        else if (cableInPort[p] >= 0)
        {
            Unplug(p);
            Play(plugClip);
            UpdateStatus();
        }
    }

    public void PressRestore()
    {
        if (!powered || locked || solved) return;

        if (PluggedCount() < 3)
        {
            Play(buzz);
            SetStatus("CONNECT ALL 3 CABLES FIRST");
            return;
        }

        bool ok = true;
        for (int p = 0; p < 3; p++)
            if (correctPort[cableInPort[p]] - 1 != p) ok = false;

        StartCoroutine(ok ? Solve() : Fail());
    }

    // ---------- Results ----------
    IEnumerator Solve()
    {
        locked = true;
        solved = true;
        PaintPorts(Green, 3f);
        Glow(networkLamp, Green, 3f);
        SetStatus("NETWORK RESTORED\n<size=65%>SECURITY CAMERAS ONLINE</size>");
        Play(success);
        yield return new WaitForSeconds(0.6f);
        onSolved.Invoke();
    }

    IEnumerator Fail()
    {
        locked = true;
        PaintPorts(Red, 3f);
        SetStatus("WRONG CONFIGURATION\n<size=65%>RESETTING...</size>");
        Play(buzz);
        yield return new WaitForSeconds(resetDelay);

        for (int i = 0; i < 3; i++) cables[i].ReturnHome();
        for (int p = 0; p < 3; p++) cableInPort[p] = -1;
        selected = -1;
        RefreshPorts();
        ShowIdle();
        locked = false;
    }

    // ---------- Helpers ----------
    void Unplug(int p)
    {
        cables[cableInPort[p]].ReturnHome();
        cableInPort[p] = -1;
        RefreshPorts();
    }

    int PortOf(int c)
    {
        for (int p = 0; p < 3; p++) if (cableInPort[p] == c) return p;
        return -1;
    }

    int PluggedCount()
    {
        int n = 0;
        foreach (int c in cableInPort) if (c >= 0) n++;
        return n;
    }

    void UpdateStatus()
    {
        int n = PluggedCount();
        if (n == 3) SetStatus("ALL CABLES CONNECTED\n<size=65%>press RESTORE NETWORK</size>");
        else if (n == 0) ShowIdle();
        else SetStatus(n + " / 3 CABLES CONNECTED");
    }

    void ShowIdle()
    {
        SetStatus("NETWORK OFFLINE\n<size=65%>Connect cables A, B and C to ports 1-3,\nthen press RESTORE NETWORK</size>");
    }

    void SetStatus(string s) { if (statusText) statusText.text = s; }

    void RefreshPorts()
    {
        for (int p = 0; p < 3; p++)
        {
            bool plugged = cableInPort[p] >= 0;
            Glow(ports[p].lamp, plugged ? Amber : Off, plugged ? 2.5f : 0f);
        }
    }

    void PaintPorts(Color c, float e)
    {
        foreach (var port in ports) Glow(port.lamp, c, e);
    }

    void Play(AudioClip c) { audioSrc.PlayOneShot(c); }

    static string Letter(int c) { return ((char)('A' + c)).ToString(); }

    public static void Glow(Renderer r, Color c, float e)
    {
        if (!r) return;
        var m = r.material;
        var b = new Color(c.r * 0.3f, c.g * 0.3f, c.b * 0.3f, 1f);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", b);
        if (m.HasProperty("_Color")) m.SetColor("_Color", b);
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
            data[i] = s * env * 0.5f;
        }
        var clip = AudioClip.Create("Tone", n, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
