using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class NightShiftBuilder
{
    const string Dir = "Assets/NightShift";

    // Edit these here, or later on the RotaTitle, RotaTable and RotaKey objects
    const string TitleStr = "<b>STAFF ROTA - SECURITY</b>\n<size=60%>FACILITY 7 - NIGHT COVER</size>";

    const string TableStr =
    "<line-height=160%>" +
    "<b>NAME<pos=27%>ID<pos=40%>MON<pos=53%>TUE<pos=66%>WED<pos=79%>THU<pos=92%>FRI</b>\n" +
    "Dr. Harris<pos=27%>4172<pos=40%>06-14<pos=53%>14-22<pos=66%>06-14<pos=79%>22-06<pos=92%>OFF\n" +
    "Dr. Wilson<pos=27%>5830<pos=40%>22-06<pos=53%>06-14<pos=66%>14-22<pos=79%>OFF<pos=92%>22-06\n" +
    "Dr. Carter<pos=27%>2904<pos=40%>14-22<pos=53%>22-06<pos=66%>OFF<pos=79%>06-14<pos=92%>14-22\n" +
    "Dr. Morgan<pos=27%>7315<pos=40%>OFF<pos=53%>OFF<pos=66%>22-06<pos=79%>14-22<pos=92%>06-14";

    const string KeyStr =
        "Shift times are 24-hour, start to end.     OFF = day off\n" +
        "A shift that runs past midnight belongs to the day it starts.";

    [MenuItem("Tools/Escape Room/Build Night Shift Login")]
    static void Build()
    {
        if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets", "NightShift");

        var desk = Mat("NSDesk", new Color(0.25f, 0.2f, 0.15f), 0.2f, null);
        var frame = Mat("NSFrame", new Color(0.05f, 0.05f, 0.06f), 0.3f, null);
        var keys = Mat("NSKeys", new Color(0.12f, 0.12f, 0.14f), 0.3f, null);
        var screen = Mat("NSScreen", new Color(0.02f, 0.06f, 0.03f), 0.3f, new Color(0.03f, 0.22f, 0.08f));
        var board = Mat("NSBoard", new Color(0.28f, 0.18f, 0.1f), 0.25f, null);
        var paper = Mat("NSPaper", new Color(0.94f, 0.93f, 0.88f), 0.05f, null);
        var header = Mat("NSHeader", new Color(0.1f, 0.2f, 0.45f), 0.2f, null);
        var metal = Mat("NSClip", new Color(0.6f, 0.62f, 0.65f), 0.8f, null);

        // ---------- Root ----------
        var rootGO = new GameObject("NightShiftDesk");
        Undo.RegisterCreatedObjectUndo(rootGO, "Build Night Shift Login");
        var sv = SceneView.lastActiveSceneView;
        if (sv)
        {
            Vector3 pos = sv.pivot;
            if (Physics.Raycast(pos + Vector3.up * 50f, Vector3.down, out var hit, 200f)) pos = hit.point;
            rootGO.transform.position = pos;
            rootGO.transform.rotation = Quaternion.Euler(0, sv.rotation.eulerAngles.y, 0);
        }
        Transform root = rootGO.transform;

        // ---------- Desk (players stand at -Z, the monitor faces them) ----------
        Prim(PrimitiveType.Cube, "DeskTop", root, new Vector3(0, 0.74f, 0), new Vector3(1.7f, 0.04f, 0.8f), desk, true);
        foreach (float x in new[] { -0.78f, 0.78f })
            foreach (float z in new[] { -0.34f, 0.34f })
                Prim(PrimitiveType.Cube, "Leg", root, new Vector3(x, 0.36f, z), new Vector3(0.05f, 0.72f, 0.05f), desk, true);

        // ---------- Computer ----------
        Prim(PrimitiveType.Cube, "StandBase", root, new Vector3(0.3f, 0.765f, 0.1f), new Vector3(0.22f, 0.02f, 0.16f), frame, false);
        Prim(PrimitiveType.Cube, "StandNeck", root, new Vector3(0.3f, 0.84f, 0.12f), new Vector3(0.04f, 0.15f, 0.04f), frame, false);
        var monitor = Prim(PrimitiveType.Cube, "Monitor", root, new Vector3(0.3f, 1.07f, 0.1f), new Vector3(0.62f, 0.38f, 0.04f), frame, true);
        Prim(PrimitiveType.Cube, "Screen", root, new Vector3(0.3f, 1.07f, 0.077f), new Vector3(0.56f, 0.32f, 0.01f), screen, false);
        var txt = Text("ScreenText", root, new Vector3(0.3f, 1.07f, 0.071f), new Vector2(0.52f, 0.28f), "", 2f,
                       new Color(0.4f, 1f, 0.5f), TextAlignmentOptions.Center, Vector3.zero);
        Prim(PrimitiveType.Cube, "Keyboard", root, new Vector3(0.3f, 0.765f, -0.15f), new Vector3(0.42f, 0.02f, 0.14f), keys, false);
        Prim(PrimitiveType.Cube, "PCTower", root, new Vector3(0.7f, 0.89f, 0.2f), new Vector3(0.18f, 0.28f, 0.32f), frame, false);

        var lc = monitor.AddComponent<LoginComputer>();
        lc.screenText = txt;
        var pc = Object.FindAnyObjectByType<PlayerController>();
        lc.player = pc ? pc.gameObject : null;
        if (!lc.player) Debug.LogWarning("NightShiftBuilder: no PlayerController found. Assign the Player slot on LoginComputer.");

        // ---------- Staff rota (lies flat on the desk) ----------
        var rota = new GameObject("StaffRota").transform;
        rota.SetParent(root, false);
        rota.localPosition = new Vector3(-0.42f, 0.76f, -0.02f);

        Prim(PrimitiveType.Cube, "Board", rota, new Vector3(0, 0.006f, 0), new Vector3(0.44f, 0.012f, 0.32f), board, false);
        Prim(PrimitiveType.Cube, "Paper", rota, new Vector3(0, 0.0125f, -0.005f), new Vector3(0.41f, 0.003f, 0.28f), paper, false);
        Prim(PrimitiveType.Cube, "HeaderBar", rota, new Vector3(0, 0.0143f, 0.105f), new Vector3(0.41f, 0.001f, 0.045f), header, false);
        Prim(PrimitiveType.Cube, "ClipBase", rota, new Vector3(0, 0.017f, 0.15f), new Vector3(0.09f, 0.012f, 0.03f), metal, false);
        Prim(PrimitiveType.Cube, "ClipTop", rota, new Vector3(0, 0.025f, 0.142f), new Vector3(0.05f, 0.006f, 0.018f), metal, false);

        Text("RotaTitle", rota, new Vector3(0, 0.0152f, 0.105f), new Vector2(0.38f, 0.04f), TitleStr, 0.9f,
             Color.white, TextAlignmentOptions.Center, new Vector3(90, 0, 0));
        Text("RotaTable", rota, new Vector3(0, 0.0148f, -0.005f), new Vector2(0.38f, 0.16f), TableStr, 0.9f,
             new Color(0.08f, 0.08f, 0.12f), TextAlignmentOptions.TopLeft, new Vector3(90, 0, 0));
        Text("RotaKey", rota, new Vector3(0, 0.0148f, -0.105f), new Vector2(0.38f, 0.05f), KeyStr, 0.5f,
             new Color(0.25f, 0.25f, 0.3f), TextAlignmentOptions.TopLeft, new Vector3(90, 0, 0));

        var col = rota.gameObject.AddComponent<BoxCollider>();
        col.center = new Vector3(0, 0.014f, 0);
        col.size = new Vector3(0.44f, 0.04f, 0.32f);

        var reader = rota.gameObject.AddComponent<NotebookReader>();   // press E to read up close
        reader.viewDistance = 0.3f;

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(rootGO.scene);
        Selection.activeGameObject = rootGO;
        Debug.Log("Night shift login built. Move it into place and add your On Solved actions on the Monitor.");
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

    static TextMeshPro Text(string name, Transform parent, Vector3 pos, Vector2 size, string s, float maxSize,
                            Color c, TextAlignmentOptions align, Vector3 euler)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(euler);
        var t = g.AddComponent<TextMeshPro>();
        t.text = s;
        t.color = c;
        t.alignment = align;
        t.enableAutoSizing = true;
        t.fontSizeMin = 0.1f;
        t.fontSizeMax = maxSize;
        t.rectTransform.sizeDelta = size;
        return t;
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