using UnityEngine;
using UnityEngine.Events;

public class SignalDetector : MonoBehaviour
{
    [Header("Detection")]
    [Tooltip("Leave empty to use the main camera (best for first/third person)")]
    public Transform origin;
    public bool useCone = false;
    [Range(10f, 360f)] public float coneAngle = 90f;
    public AnimationCurve falloff = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public bool flatDistance = false;         
    public bool requireLineOfSight = false;
    public LayerMask obstructionMask;         

    [Header("Response")]
    public float smoothing = 0.15f;
    public float minBeepInterval = 0.08f;
    public float maxBeepInterval = 1.2f;
    public Vector2 pitchRange = new Vector2(0.8f, 1.6f);
    public float threshold = 0.02f;
    [Range(0f, 1f)] public float volume = 0.6f;

    [Header("Audio (optional)")]
    [Tooltip("Leave empty to use a generated beep")]
    public AudioClip beepClip;

    [Header("HUD")]
    public bool autoCreateHUD = true;
    public bool autoCreateHandheld = true;

    [Header("Pickup")]
    public HoldableItem holdable;
    public bool requireHeld = true;

    public bool IsActive =>
        !requireHeld ||
        (holdable != null && PlayerHolder.Instance != null && PlayerHolder.Instance.Held == holdable);

    public UnityEvent<float> onSignalChanged;

    public float Signal { get; private set; }
    public SignalSource Strongest { get; private set; }
    public SignalSource NearestInRange { get; private set; }   

    AudioSource audioSrc;
    float velocity, beepTimer;

    void Awake()
    {
        if (!holdable) holdable = GetComponent<HoldableItem>();

        if (!origin) origin = Camera.main ? Camera.main.transform : transform;

        audioSrc = gameObject.AddComponent<AudioSource>();
        audioSrc.playOnAwake = false;
        audioSrc.spatialBlend = 0f;            
        audioSrc.volume = volume;
        audioSrc.clip = beepClip ? beepClip : MakeBeep();

        if (autoCreateHUD && !GetComponent<SignalHUD>())
            gameObject.AddComponent<SignalHUD>().detector = this;

        if (autoCreateHandheld && !GetComponent<HandheldDetector>())
            gameObject.AddComponent<HandheldDetector>().detector = this;
    }

    void Update()
    {
        if (!IsActive)
        {
            Signal = 0f; velocity = 0f; beepTimer = 0f;
            return;
        }

        float raw = Sample();
        Signal = Mathf.SmoothDamp(Signal, raw, ref velocity, smoothing);
        onSignalChanged?.Invoke(Signal);
        HandleBeep();
    }

    float Sample()
    {
        Strongest = null;
        NearestInRange = null;
        float bestValue = 0f, nearest = float.MaxValue;
        Vector3 pos = origin.position;

        foreach (var s in SignalSource.All)
        {
            Vector3 to = s.transform.position - pos;
            if (flatDistance) to.y = 0f;
            float dist = to.magnitude;
            if (dist > s.radius) continue;

            if (dist < nearest) { nearest = dist; NearestInRange = s; }

            float value = falloff.Evaluate(1f - dist / s.radius) * s.strength;

            if (useCone)
            {
                float angle = Vector3.Angle(origin.forward, to);
                float half = coneAngle * 0.5f;
                if (angle > half) continue;
                value *= 1f - (angle / half) * 0.5f;
            }

            if (requireLineOfSight && Physics.Raycast(pos, to.normalized, dist, obstructionMask))
                value *= 0.25f;

            if (value > bestValue) { bestValue = value; Strongest = s; }
        }
        return bestValue;
    }

    void HandleBeep()
    {
        if (Signal < threshold) { beepTimer = 0f; return; }

        beepTimer += Time.deltaTime;
        float interval = Mathf.Lerp(maxBeepInterval, minBeepInterval, Signal);
        if (beepTimer >= interval)
        {
            beepTimer = 0f;
            audioSrc.pitch = Mathf.Lerp(pitchRange.x, pitchRange.y, Signal);
            audioSrc.Play();
        }
    }

    static AudioClip MakeBeep()
    {
        const int rate = 44100;
        int n = (int)(rate * 0.07f);
        var data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)rate;
            float env = Mathf.Clamp01(1f - i / (float)n);       
            data[i] = Mathf.Sin(2f * Mathf.PI * 1400f * t) * env;
        }
        var clip = AudioClip.Create("GeneratedBeep", n, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}