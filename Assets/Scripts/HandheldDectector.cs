using UnityEngine;

public class HandheldDetector : MonoBehaviour
{
    public SignalDetector detector;

    [Header("Placement (relative to camera)")]
    public Vector3 localPosition = new Vector3(0.22f, -0.2f, 0.5f);
    public Vector3 localEuler = new Vector3(8f, -12f, 0f);

    [Header("Feel")]
    public float swayAmount = 0.004f;
    public float swaySpeed = 1.6f;
    [Range(3, 10)] public int ledCount = 5;
    public Gradient color;

    Transform root, antennaPivot;
    Material bodyMat, screenMat, bulbMat;
    Material[] ledMats;
    Light bulbLight;

    void Start()
    {
        if (!detector) detector = GetComponent<SignalDetector>();
        if (color == null || color.colorKeys.Length < 2)
        {
            color = new Gradient();
            color.SetKeys(
                new[] {
                    new GradientColorKey(new Color(0.1f, 0.9f, 0.3f), 0f),
                    new GradientColorKey(Color.yellow, 0.5f),
                    new GradientColorKey(new Color(1f, 0.15f, 0.1f), 1f) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) });
        }
        Build();
    }

    void Build()
    {
        root = new GameObject("HandheldDetector").transform;
        root.SetParent(transform, false);
        root.localPosition = Vector3.zero;
        root.localRotation = Quaternion.identity;

        bodyMat   = MakeMat(new Color(0.18f, 0.2f, 0.17f), false);
        screenMat = MakeMat(new Color(0.02f, 0.05f, 0.02f), true);
        bulbMat   = MakeMat(new Color(0.1f, 0.1f, 0.1f), true);
        var gripMat = MakeMat(new Color(0.07f, 0.07f, 0.07f), false);
        var metalMat = MakeMat(new Color(0.6f, 0.6f, 0.6f), false);

        // Body, grip, bezel
        Part(PrimitiveType.Cube, "Body", new Vector3(0, 0, 0), new Vector3(0.10f, 0.05f, 0.22f), bodyMat, root);
        Part(PrimitiveType.Cube, "Grip", new Vector3(0, -0.06f, -0.04f), new Vector3(0.045f, 0.09f, 0.05f), gripMat, root);
        Part(PrimitiveType.Cube, "Bezel", new Vector3(0, 0.0255f, -0.04f), new Vector3(0.082f, 0.003f, 0.092f), gripMat, root);

        // Screen
        Part(PrimitiveType.Cube, "Screen", new Vector3(0, 0.028f, -0.04f), new Vector3(0.07f, 0.003f, 0.08f), screenMat, root);

        // LED bar
        ledMats = new Material[ledCount];
        for (int i = 0; i < ledCount; i++)
        {
            float x = Mathf.Lerp(-0.032f, 0.032f, ledCount == 1 ? 0.5f : i / (float)(ledCount - 1));
            ledMats[i] = MakeMat(new Color(0.05f, 0.05f, 0.05f), true);
            Part(PrimitiveType.Cube, "LED" + i, new Vector3(x, 0.027f, 0.04f), new Vector3(0.01f, 0.005f, 0.014f), ledMats[i], root);
        }

        // Signal bulb at the tip
        var bulb = Part(PrimitiveType.Sphere, "Bulb", new Vector3(0, 0.02f, 0.115f), Vector3.one * 0.03f, bulbMat, root);
        bulbLight = bulb.gameObject.AddComponent<Light>();
        bulbLight.type = LightType.Point;
        bulbLight.range = 1.6f;
        bulbLight.intensity = 0f;
        bulbLight.shadows = LightShadows.None;

        // Antenna on a pivot so it can wobble
        antennaPivot = new GameObject("AntennaPivot").transform;
        antennaPivot.SetParent(root, false);
        antennaPivot.localPosition = new Vector3(0.04f, 0.025f, -0.09f);
        antennaPivot.localRotation = Quaternion.Euler(-12f, 0f, -14f);
        Part(PrimitiveType.Cylinder, "Antenna", new Vector3(0, 0.05f, 0), new Vector3(0.007f, 0.05f, 0.007f), metalMat, antennaPivot);
        Part(PrimitiveType.Sphere, "AntennaTip", new Vector3(0, 0.1f, 0), Vector3.one * 0.014f, metalMat, antennaPivot);
    }

    void Update()
    {
        if (!detector || root == null) return;

        if (!detector.IsActive)
        {
            SetEmission(screenMat, Color.black);
            SetEmission(bulbMat, Color.black);
            bulbLight.intensity = 0f;
            foreach (var m in ledMats) SetEmission(m, Color.black);
            return;
        }

        float s = detector.Signal;
        bool active = s > detector.threshold;
        Color c = color.Evaluate(s);

        
        float t = Time.time * swaySpeed;
        Vector3 sway = new Vector3(Mathf.Sin(t) * swayAmount, Mathf.Sin(t * 2f) * swayAmount * 0.7f, 0f);
        sway += Random.insideUnitSphere * (s * s * 0.0015f);
        root.localPosition = sway;


        float wob = s * 8f;
        antennaPivot.localRotation = Quaternion.Euler(
            -12f + (Mathf.PerlinNoise(Time.time * 6f, 0f) - 0.5f) * wob,
            0f,
            -14f + (Mathf.PerlinNoise(0f, Time.time * 6f) - 0.5f) * wob);

        
        Color screenCol = active ? c : new Color(0.1f, 0.7f, 0.25f);
        float screenBright = active ? 0.8f + s * 1.5f : 0.25f + 0.1f * Mathf.Sin(Time.time * 2f);
        SetEmission(screenMat, screenCol * screenBright);

        
        float pulse = 0f;
        if (active)
        {
            float interval = Mathf.Lerp(detector.maxBeepInterval, detector.minBeepInterval, s);
            pulse = Mathf.Pow(Mathf.Abs(Mathf.Sin(Time.time * Mathf.PI / interval)), 3f);
        }
        SetEmission(bulbMat, c * (pulse * 4f));
        bulbLight.color = c;
        bulbLight.intensity = pulse * s * 1.5f;

        
        for (int i = 0; i < ledMats.Length; i++)
        {
            bool on = s * ledMats.Length > i + 0.05f;
            Color lc = color.Evaluate((i + 1f) / ledMats.Length);
            SetEmission(ledMats[i], on ? lc * 3f : Color.black);
        }
    }

    void OnDestroy() { if (root) Destroy(root.gameObject); }

    
    static Transform Part(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        Destroy(go.GetComponent<Collider>());           
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        return go.transform;
    }

    static Material MakeMat(Color baseColor, bool emissive)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (!sh) sh = Shader.Find("HDRP/Lit");
        if (!sh) sh = Shader.Find("Standard");
        if (!sh) sh = Shader.Find("Sprites/Default");
        var m = new Material(sh);
        m.color = baseColor;
        if (emissive)
        {
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        }
        return m;
    }

    static void SetEmission(Material m, Color c)
    {
        if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c);  
        if (m.HasProperty("_EmissiveColor")) m.SetColor("_EmissiveColor", c);  
    }
}