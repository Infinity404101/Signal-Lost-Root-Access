using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SecurityLogBuilder
{
    const string Dir = "Assets/SecurityLog";

    // Edit these here, or later on the TitleText and LogText objects
    const string TitleStr = "<b>SECURITY LOG</b>\n<size=60%>FACILITY 7 - NIGHT SHIFT</size>";

    const string LogStr =
        "<b>TIME<pos=22%>EVENT<pos=80%>STATUS</b>\n" +
        "02:14<pos=22%>Generator offline<pos=80%><color=#b00000>FAULT</color>\n" +
        "02:19<pos=22%>Generator restart<pos=80%>OK\n" +
        "02:21<pos=22%>Main power restored<pos=80%>OK\n" +
        "02:26<pos=22%>Cooling online<pos=80%>OK\n" +
        "02:31<pos=22%>Server rack online<pos=80%>OK\n" +
        "02:40<pos=22%>Memory test failed x3<pos=80%><color=#b00000>LOCKED</color>\n" +
        "03:05<pos=22%>Emergency exit sealed<pos=80%><color=#b00000>LOCKED</color>\n\n" +
        "<i>Signed: Night Guard</i>";

    [MenuItem("Tools/Escape Room/Build Security Log")]
    static void Build()
    {
        if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets", "SecurityLog");

        var board = Mat("LogBoard", new Color(0.28f, 0.18f, 0.1f), 0.25f);
        var paper = Mat("LogPaper", new Color(0.94f, 0.93f, 0.88f), 0.05f);
        var metal = Mat("LogClip", new Color(0.6f, 0.62f, 0.65f), 0.8f);
        var header = Mat("LogHeader", new Color(0.55f, 0.05f, 0.05f), 0.2f);

        // ---------- Root (placed on the ground in front of the Scene view) ----------
        var rootGO = new GameObject("SecurityLog");
        Undo.RegisterCreatedObjectUndo(rootGO, "Build Security Log");
        var sv = SceneView.lastActiveSceneView;
        if (sv)
        {
            Vector3 pos = sv.pivot;
            if (Physics.Raycast(pos + Vector3.up * 50f, Vector3.down, out var hit, 200f)) pos = hit.point;
            rootGO.transform.position = pos + Vector3.up * 0.01f;
            rootGO.transform.rotation = Quaternion.Euler(0, sv.rotation.eulerAngles.y, 0);
        }
        Transform root = rootGO.transform;

        // ---------- Clipboard (reader stands at -Z, top of the page is +Z) ----------
        Prim(PrimitiveType.Cube, "Board", root, new Vector3(0, 0.006f, 0), new Vector3(0.25f, 0.012f, 0.36f), board);
        Prim(PrimitiveType.Cube, "Paper", root, new Vector3(0, 0.0125f, -0.01f), new Vector3(0.22f, 0.003f, 0.30f), paper);
        Prim(PrimitiveType.Cube, "HeaderBar", root, new Vector3(0, 0.0145f, 0.115f), new Vector3(0.22f, 0.001f, 0.045f), header);

        // metal clip at the top edge
        Prim(PrimitiveType.Cube, "ClipBase", root, new Vector3(0, 0.017f, 0.165f), new Vector3(0.09f, 0.012f, 0.035f), metal);
        Prim(PrimitiveType.Cube, "ClipTop", root, new Vector3(0, 0.025f, 0.155f), new Vector3(0.05f, 0.006f, 0.02f), metal);
        Prim(PrimitiveType.Cylinder, "ClipRing", root, new Vector3(0, 0.017f, 0.185f), new Vector3(0.018f, 0.005f, 0.018f), metal);

        // ---------- Text (lies flat, facing up) ----------
        var title = Text("TitleText", root, new Vector3(0, 0.0158f, 0.115f), new Vector2(0.2f, 0.04f), TitleStr,
                         Color.white, TextAlignmentOptions.Center, 0.9f);
        var log = Text("LogText", root, new Vector3(0, 0.0148f, -0.03f), new Vector2(0.2f, 0.2f), LogStr,
                       new Color(0.1f, 0.1f, 0.12f), TextAlignmentOptions.TopLeft, 0.8f);

        var stamp = Text("ConfidentialStamp", root, new Vector3(0.03f, 0.0152f, -0.095f), new Vector2(0.18f, 0.05f),
                         "CONFIDENTIAL", new Color(0.7f, 0.05f, 0.05f, 0.6f), TextAlignmentOptions.Center, 1.2f);
        stamp.fontStyle = FontStyles.Bold;
        stamp.transform.localRotation = Quaternion.Euler(90, -18, 0);

        // ---------- One collider so the whole log can be looked at ----------
        var col = rootGO.AddComponent<BoxCollider>();
        col.center = new Vector3(0, 0.014f, 0.0f);
        col.size = new Vector3(0.25f, 0.04f, 0.38f);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(rootGO.scene);
        Selection.activeGameObject = rootGO;
        Debug.Log("Security log built. Edit the text on TitleText and LogText.");
    }

    // ---------- Helpers ----------
    static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        var g = GameObject.CreatePrimitive(type);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(g.GetComponent<Collider>());   // the root has the collider
        return g;
    }

    static TextMeshPro Text(string name, Transform parent, Vector3 pos, Vector2 size, string s, Color c,
                            TextAlignmentOptions align, float maxSize)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var t = g.AddComponent<TextMeshPro>();
        t.text = s;
        t.color = c;
        t.alignment = align;
        t.enableAutoSizing = true;
        t.fontSizeMin = 0.2f;
        t.fontSizeMax = maxSize;
        t.rectTransform.sizeDelta = size;
        return t;
    }

    static Material Mat(string name, Color c, float smooth)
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
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}