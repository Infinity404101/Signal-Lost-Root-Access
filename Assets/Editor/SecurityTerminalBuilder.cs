using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SecurityTerminalBuilder
{
    const string Dir = "Assets/SecurityTerminal";

    // Edit this text, or change it later on the ScreenText object
    const string ScreenStr =
        "<b>SECURITY TERMINAL</b>\n<size=70%>FACILITY 7</size>\n\n" +
        "<color=#ff5040>BREACH DETECTED</color>\n<size=60%>UNAUTHORISED USER ACCESS</size>";

    [MenuItem("Tools/Escape Room/Build Security Terminal")]
    static void Build()
    {
        if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets", "SecurityTerminal");

        var desk = Mat("STDesk", new Color(0.2f, 0.22f, 0.24f), 0.25f, null);
        var frame = Mat("STFrame", new Color(0.05f, 0.05f, 0.06f), 0.3f, null);
        var keys = Mat("STKeys", new Color(0.12f, 0.12f, 0.14f), 0.3f, null);
        var metal = Mat("STMetal", new Color(0.35f, 0.37f, 0.4f), 0.7f, null);
        var screen = Mat("STScreen", new Color(0.02f, 0.06f, 0.03f), 0.3f, new Color(0.03f, 0.22f, 0.08f));
        var red = Mat("STRed", new Color(0.7f, 0.05f, 0.05f), 0.3f, new Color(1.5f, 0.1f, 0.1f));
        var green = Mat("STGreen", new Color(0.1f, 0.6f, 0.2f), 0.3f, new Color(0.1f, 1.2f, 0.3f));

        // ---------- Root (players stand at -Z, the monitor faces them) ----------
        var rootGO = new GameObject("SecurityTerminal");
        Undo.RegisterCreatedObjectUndo(rootGO, "Build Security Terminal");
        var sv = SceneView.lastActiveSceneView;
        if (sv)
        {
            Vector3 pos = sv.pivot;
            if (Physics.Raycast(pos + Vector3.up * 50f, Vector3.down, out var hit, 200f)) pos = hit.point;
            rootGO.transform.position = pos;
            rootGO.transform.rotation = Quaternion.Euler(0, sv.rotation.eulerAngles.y, 0);
        }
        Transform root = rootGO.transform;

        // ---------- Console desk ----------
        Prim(PrimitiveType.Cube, "DeskTop", root, new Vector3(0, 0.74f, 0), new Vector3(1.5f, 0.04f, 0.75f), desk, true);
        foreach (float x in new[] { -0.7f, 0.7f })
            foreach (float z in new[] { -0.32f, 0.32f })
                Prim(PrimitiveType.Cube, "Leg", root, new Vector3(x, 0.36f, z), new Vector3(0.05f, 0.72f, 0.05f), desk, true);
        Prim(PrimitiveType.Cube, "Shelf", root, new Vector3(0, 0.25f, 0), new Vector3(1.4f, 0.02f, 0.65f), desk, true);

        // ---------- Main monitor ----------
        Prim(PrimitiveType.Cube, "StandBase", root, new Vector3(0, 0.765f, 0.2f), new Vector3(0.26f, 0.02f, 0.18f), frame, false);
        Prim(PrimitiveType.Cube, "StandNeck", root, new Vector3(0, 0.86f, 0.22f), new Vector3(0.05f, 0.18f, 0.04f), frame, false);
        Prim(PrimitiveType.Cube, "Monitor", root, new Vector3(0, 1.18f, 0.2f), new Vector3(0.85f, 0.52f, 0.05f), frame, true);
        Prim(PrimitiveType.Cube, "Screen", root, new Vector3(0, 1.18f, 0.172f), new Vector3(0.79f, 0.46f, 0.01f), screen, false);

        var t = new GameObject("ScreenText");
        t.transform.SetParent(root, false);
        t.transform.localPosition = new Vector3(0, 1.18f, 0.165f);
        var tmp = t.AddComponent<TextMeshPro>();
        tmp.text = ScreenStr;
        tmp.color = new Color(0.4f, 1f, 0.5f);
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 0.1f;
        tmp.fontSizeMax = 1.6f;
        tmp.rectTransform.sizeDelta = new Vector2(0.72f, 0.4f);

        // ---------- Side monitors (camera feeds) ----------
        foreach (float x in new[] { -0.6f, 0.6f })
        {
            var side = new GameObject(x < 0 ? "SideLeft" : "SideRight").transform;
            side.SetParent(root, false);
            side.localPosition = new Vector3(x, 1.05f, 0.2f);
            side.localRotation = Quaternion.Euler(0, x < 0 ? 22f : -22f, 0);
            Prim(PrimitiveType.Cube, "Frame", side, Vector3.zero, new Vector3(0.42f, 0.3f, 0.04f), frame, true);
            Prim(PrimitiveType.Cube, "Screen", side, new Vector3(0, 0, -0.022f), new Vector3(0.38f, 0.26f, 0.01f), screen, false);
            Prim(PrimitiveType.Cube, "Post", side, new Vector3(0, -0.2f, 0.02f), new Vector3(0.04f, 0.14f, 0.03f), frame, false);
        }

        // ---------- Keyboard, mouse, button panel ----------
        Prim(PrimitiveType.Cube, "Keyboard", root, new Vector3(0, 0.765f, -0.14f), new Vector3(0.45f, 0.02f, 0.15f), keys, false);
        Prim(PrimitiveType.Cube, "Mouse", root, new Vector3(0.34f, 0.762f, -0.14f), new Vector3(0.06f, 0.02f, 0.1f), keys, false);
        Prim(PrimitiveType.Cube, "ControlPlate", root, new Vector3(-0.5f, 0.765f, -0.12f), new Vector3(0.3f, 0.015f, 0.2f), frame, false);
        for (int i = 0; i < 3; i++)
            Prim(PrimitiveType.Cylinder, "Knob" + (i + 1), root, new Vector3(-0.6f + i * 0.1f, 0.78f, -0.12f),
                 new Vector3(0.05f, 0.012f, 0.05f), metal, false);

        // ---------- Alert lights ----------
        Prim(PrimitiveType.Sphere, "AlertLight", root, new Vector3(0.34f, 1.47f, 0.2f), Vector3.one * 0.06f, red, false);
        Prim(PrimitiveType.Sphere, "StatusLight", root, new Vector3(-0.34f, 1.47f, 0.2f), Vector3.one * 0.06f, green, false);

        // ---------- Server tower under the desk ----------
        Prim(PrimitiveType.Cube, "Tower", root, new Vector3(0.5f, 0.52f, 0.05f), new Vector3(0.22f, 0.4f, 0.5f), frame, true);
        for (int i = 0; i < 4; i++)
            Prim(PrimitiveType.Cube, "TowerLed" + (i + 1), root, new Vector3(0.5f, 0.66f - i * 0.07f, -0.2f),
                 new Vector3(0.12f, 0.012f, 0.005f), i % 2 == 0 ? green : red, false);

        // ---------- Nameplate ----------
        var plate = Prim(PrimitiveType.Cube, "Nameplate", root, new Vector3(0, 0.81f, -0.33f), new Vector3(0.4f, 0.05f, 0.01f), metal, false);
        var pt = new GameObject("NameplateText");
        pt.transform.SetParent(root, false);
        pt.transform.localPosition = new Vector3(0, 0.81f, -0.3375f);
        var ptm = pt.AddComponent<TextMeshPro>();
        ptm.text = "<b>SECURITY</b>";
        ptm.color = Color.black;
        ptm.alignment = TextAlignmentOptions.Center;
        ptm.enableAutoSizing = true;
        ptm.fontSizeMin = 0.1f;
        ptm.fontSizeMax = 0.6f;
        ptm.rectTransform.sizeDelta = new Vector2(0.38f, 0.04f);
        ptm.transform.localRotation = Quaternion.Euler(0, 180, 0);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(rootGO.scene);
        Selection.activeGameObject = rootGO;
        Debug.Log("Security terminal built. Move it into place and rotate it so the monitor faces the player.");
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

    static Material Mat(string name, Color c, float smooth, Color? emission)
    {
        string path = Dir + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m) return m;

        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (!sh) sh = Shader.Find("Standard");
        m = new Material(sh);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
        if (emission.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission.Value);
        }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}
