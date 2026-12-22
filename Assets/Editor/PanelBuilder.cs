using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PanelBuilder
{
    const string Dir = "Assets/PanelPuzzle";

    [MenuItem("Tools/Escape Room/Build Switch Panel")]
    static void Build()
    {
        if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets", "PanelPuzzle");

        // ---------- Materials ----------
        var metal = Mat("PanelMetal", new Color(0.22f, 0.24f, 0.25f));
        var plate = Mat("PanelPlate", new Color(0.12f, 0.13f, 0.14f));
        var doorMat = Mat("PanelDoor", new Color(0.3f, 0.32f, 0.33f));
        var leverMat = Mat("PanelLever", new Color(0.75f, 0.75f, 0.78f));
        var lampMat = Mat("PanelLamp", PanelSwitch.OffColour);
        var yellow = Mat("PanelYellow", new Color(0.95f, 0.75f, 0.05f));
        var stripe = Mat("HazardStripes", Color.white);
        var tex = StripeTex();
        if (stripe.HasProperty("_BaseMap")) { stripe.SetTexture("_BaseMap", tex); stripe.SetTextureScale("_BaseMap", new Vector2(8f, 0.5f)); }
        if (stripe.HasProperty("_MainTex")) { stripe.SetTexture("_MainTex", tex); stripe.SetTextureScale("_MainTex", new Vector2(8f, 0.5f)); }
        EditorUtility.SetDirty(stripe);

        // ---------- Root (placed in front of the Scene view camera) ----------
        var rootGO = new GameObject("SwitchPanel");
        Undo.RegisterCreatedObjectUndo(rootGO, "Build Switch Panel");
        var sv = SceneView.lastActiveSceneView;
        if (sv)
        {
            rootGO.transform.position = sv.pivot + Vector3.up * 1.2f;
            rootGO.transform.rotation = Quaternion.Euler(0, sv.rotation.eulerAngles.y, 0);
        }
        Transform root = rootGO.transform;

        // ---------- Cabinet (front faces local -Z) ----------
        Prim(PrimitiveType.Cube, "Back", root, new Vector3(0, 0, 0.05f), new Vector3(1.26f, 0.96f, 0.1f), metal, true);
        Prim(PrimitiveType.Cube, "Top", root, new Vector3(0, 0.465f, -0.06f), new Vector3(1.26f, 0.03f, 0.12f), metal, true);
        Prim(PrimitiveType.Cube, "Bottom", root, new Vector3(0, -0.465f, -0.06f), new Vector3(1.26f, 0.03f, 0.12f), metal, true);
        Prim(PrimitiveType.Cube, "Left", root, new Vector3(-0.615f, 0, -0.06f), new Vector3(0.03f, 0.96f, 0.12f), metal, true);
        Prim(PrimitiveType.Cube, "Right", root, new Vector3(0.615f, 0, -0.06f), new Vector3(0.03f, 0.96f, 0.12f), metal, true);

        // ---------- Door with warning sign (pivot at the left hinge) ----------
        var pivot = new GameObject("DoorPivot").transform;
        pivot.SetParent(root, false);
        pivot.localPosition = new Vector3(-0.63f, 0, -0.14f);

        Prim(PrimitiveType.Cube, "Door", pivot, new Vector3(0.63f, 0, 0), new Vector3(1.26f, 0.96f, 0.03f), doorMat, true);
        Prim(PrimitiveType.Quad, "StripeTop", pivot, new Vector3(0.63f, 0.40f, -0.016f), new Vector3(1.2f, 0.08f, 1), stripe, false);
        Prim(PrimitiveType.Quad, "StripeBottom", pivot, new Vector3(0.63f, -0.40f, -0.016f), new Vector3(1.2f, 0.08f, 1), stripe, false);
        Prim(PrimitiveType.Quad, "SignPlate", pivot, new Vector3(0.63f, 0.04f, -0.016f), new Vector3(1.0f, 0.5f, 1), yellow, false);
        Text("WarningTitle", pivot, new Vector3(0.63f, 0.17f, -0.02f), new Vector2(0.95f, 0.2f),
             "WARNING", 6f, Color.black);
        Text("WarningText", pivot, new Vector3(0.63f, -0.05f, -0.02f), new Vector2(0.95f, 0.25f),
             "HIGH VOLTAGE\nAUTHORISED PERSONNEL ONLY", 4f, Color.black);

        // ---------- Switches ----------
        var s0 = BuildSwitch(root, "Generator", "GENERATOR", -0.42f, plate, leverMat, lampMat);
        var s1 = BuildSwitch(root, "MainPower", "MAIN POWER", -0.14f, plate, leverMat, lampMat);
        var s2 = BuildSwitch(root, "Cooling", "COOLING", 0.14f, plate, leverMat, lampMat);
        var s3 = BuildSwitch(root, "ServerRack", "SERVER RACK", 0.42f, plate, leverMat, lampMat);

        // ---------- Master lamp ----------
        var master = Prim(PrimitiveType.Sphere, "MasterLamp", root, new Vector3(0, -0.31f, -0.03f), Vector3.one * 0.1f, lampMat, false);
        Text("StatusLabel", root, new Vector3(0, -0.405f, -0.006f), new Vector2(0.5f, 0.07f), "SYSTEM STATUS", 4f, Color.white);

        // ---------- Focus point (in front of the panel, looking at it) ----------
        var focus = new GameObject("FocusPoint").transform;
        focus.SetParent(root, false);
        focus.localPosition = new Vector3(0, 0, -1.0f);
        focus.localRotation = Quaternion.identity;

        // ---------- Puzzle component ----------
        var pz = Undo.AddComponent<PanelPuzzle>(rootGO);
        var pc = Object.FindAnyObjectByType<PlayerController>();
        pz.player = pc ? pc.gameObject : null;
        pz.cam = Camera.main;
        pz.focusPoint = focus;
        pz.door = pivot;
        pz.doorOpenRotation = new Vector3(0, 110, 0);
        pz.switches = new[] { s0, s1, s2, s3 };
        pz.correctOrder = new[] { 0, 1, 2, 3 };
        pz.masterLamp = master.GetComponent<Renderer>();

        if (!pz.player) Debug.LogWarning("PanelBuilder: no PlayerController found. Assign the Player slot on PanelPuzzle.");
        if (!pz.cam) Debug.LogWarning("PanelBuilder: no Main Camera found. Assign the Cam slot on PanelPuzzle.");

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(rootGO.scene);
        Selection.activeGameObject = rootGO;
        Debug.Log("Switch panel built. Move it onto a wall or stand, then set Correct Order and On Solved.");
    }

    static PanelSwitch BuildSwitch(Transform parent, string name, string label, float x,
                                   Material plate, Material leverMat, Material lampMat)
    {
        var sw = new GameObject("Switch_" + name).transform;
        sw.SetParent(parent, false);
        sw.localPosition = new Vector3(x, 0, 0);

        Prim(PrimitiveType.Cube, "Base", sw, new Vector3(0, -0.04f, -0.015f), new Vector3(0.2f, 0.3f, 0.03f), plate, true);

        var lp = new GameObject("LeverPivot").transform;
        lp.SetParent(sw, false);
        lp.localPosition = new Vector3(0, -0.04f, -0.04f);
        Prim(PrimitiveType.Cube, "Lever", lp, new Vector3(0, 0.06f, 0), new Vector3(0.035f, 0.12f, 0.035f), leverMat, true);
        Prim(PrimitiveType.Sphere, "Knob", lp, new Vector3(0, 0.125f, 0), Vector3.one * 0.06f, leverMat, true);

        var lamp = Prim(PrimitiveType.Sphere, "Lamp", sw, new Vector3(0, 0.24f, -0.03f), Vector3.one * 0.07f, lampMat, false);
        Text("Label", sw, new Vector3(0, 0.36f, -0.006f), new Vector2(0.27f, 0.09f), label, 4f, Color.white);

        var ps = sw.gameObject.AddComponent<PanelSwitch>();
        ps.switchName = label;
        ps.lever = lp;
        ps.lamp = lamp.GetComponent<Renderer>();
        ps.offEuler = new Vector3(-150, 0, 0);   // lever pointing down
        ps.onEuler = new Vector3(-30, 0, 0);    // lever pointing up
        return ps;
    }

    // ---------- Helpers ----------
    static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool collider)
    {
        var g = GameObject.CreatePrimitive(type);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }

    static TextMeshPro Text(string name, Transform parent, Vector3 pos, Vector2 size, string s, float maxSize, Color c)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        var t = g.AddComponent<TextMeshPro>();
        t.text = s;
        t.color = c;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.enableAutoSizing = true;
        t.fontSizeMin = 0.3f;
        t.fontSizeMax = maxSize;
        t.rectTransform.sizeDelta = size;
        return t;
    }

    static Material Mat(string name, Color c)
    {
        string path = Dir + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m) return m;

        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (!sh) sh = Shader.Find("Standard");
        m = new Material(sh);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.25f);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.25f);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static Texture2D StripeTex()
    {
        string path = Dir + "/HazardStripes.png";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing) return existing;

        var t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
                t.SetPixel(x, y, ((x + y) / 16) % 2 == 0 ? new Color(0.95f, 0.75f, 0.05f) : new Color(0.05f, 0.05f, 0.05f));
        t.Apply();
        File.WriteAllBytes(path, t.EncodeToPNG());
        Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}