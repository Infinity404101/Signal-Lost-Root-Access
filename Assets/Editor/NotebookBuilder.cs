using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class NotebookBuilder
{
    const string Dir = "Assets/Notebook";

    // Edit these, or change the text later on the LeftPageText and RightPageText objects
    const string LeftText =
        "<b>SERVER ROOM LOG</b>\n\n" +
        "Day 14\n" +
        "Power failed again. The whole wing went dark for an hour.\n\n" +
        "Do NOT touch the panel out of order. Last time the cooling tripped and the racks overheated.";

    const string RightText =
        "<b>STARTUP PROCEDURE</b>\n\n" +
        "1. Generator\n" +
        "2. Main Power\n" +
        "3. Cooling\n" +
        "4. Server Rack\n\n" +
        "Wrong order = full reset.";

    [MenuItem("Tools/Escape Room/Build Notebook")]
    static void Build()
    {
        if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets", "Notebook");

        var cover = Mat("NotebookCover", new Color(0.35f, 0.07f, 0.07f), 0.35f);
        var paper = Mat("NotebookPaper", new Color(0.93f, 0.89f, 0.76f), 0.05f);
        var edge = Mat("NotebookEdge", new Color(0.82f, 0.78f, 0.64f), 0.05f);
        var ribbon = Mat("NotebookRibbon", new Color(0.75f, 0.6f, 0.1f), 0.3f);
        var penMat = Mat("NotebookPen", new Color(0.05f, 0.08f, 0.2f), 0.6f);
        var tipMat = Mat("NotebookPenTip", new Color(0.7f, 0.7f, 0.72f), 0.8f);

        // ---------- Root (placed on the ground in front of the Scene view) ----------
        var rootGO = new GameObject("Notebook");
        Undo.RegisterCreatedObjectUndo(rootGO, "Build Notebook");
        var sv = SceneView.lastActiveSceneView;
        if (sv)
        {
            Vector3 pos = sv.pivot;
            if (Physics.Raycast(pos + Vector3.up * 50f, Vector3.down, out var hit, 200f)) pos = hit.point;
            rootGO.transform.position = pos + Vector3.up * 0.01f;
            rootGO.transform.rotation = Quaternion.Euler(0, sv.rotation.eulerAngles.y, 0);
        }
        Transform root = rootGO.transform;

        // ---------- Cover, spine, pages (reader stands at -Z, top of page is +Z) ----------
        Prim(PrimitiveType.Cube, "Cover", root, new Vector3(0, 0.005f, 0), new Vector3(0.47f, 0.01f, 0.32f), cover);
        Prim(PrimitiveType.Cube, "Spine", root, new Vector3(0, 0.014f, 0), new Vector3(0.016f, 0.028f, 0.32f), cover);

        Prim(PrimitiveType.Cube, "LeftPages", root, new Vector3(-0.108f, 0.016f, 0), new Vector3(0.212f, 0.012f, 0.29f), paper);
        Prim(PrimitiveType.Cube, "RightPages", root, new Vector3(0.108f, 0.016f, 0), new Vector3(0.212f, 0.012f, 0.29f), paper);

        // page edges (thin darker bands) so the stack looks layered
        Prim(PrimitiveType.Cube, "LeftEdge", root, new Vector3(-0.2125f, 0.014f, 0), new Vector3(0.003f, 0.008f, 0.288f), edge);
        Prim(PrimitiveType.Cube, "RightEdge", root, new Vector3(0.2125f, 0.014f, 0), new Vector3(0.003f, 0.008f, 0.288f), edge);

        // bookmark ribbon running down the gutter and off the bottom
        Prim(PrimitiveType.Cube, "Ribbon", root, new Vector3(0.006f, 0.0225f, -0.17f), new Vector3(0.008f, 0.001f, 0.08f), ribbon);

        // pen lying on the lower right page
        var pen = Prim(PrimitiveType.Cylinder, "Pen", root, new Vector3(0.12f, 0.031f, -0.115f), new Vector3(0.008f, 0.07f, 0.008f), penMat);
        pen.transform.localRotation = Quaternion.Euler(0, 20f, 90f);
        var tip = Prim(PrimitiveType.Cylinder, "PenTip", root, new Vector3(0.0625f, 0.031f, -0.1347f), new Vector3(0.004f, 0.006f, 0.004f), tipMat);
        tip.transform.localRotation = Quaternion.Euler(0, 20f, 90f);

        // ---------- Text on the pages (lies flat, facing up) ----------
        Text("LeftPageText", root, new Vector3(-0.108f, 0.0225f, 0), new Vector2(0.175f, 0.255f), LeftText, new Color(0.08f, 0.1f, 0.3f));
        Text("RightPageText", root, new Vector3(0.108f, 0.0225f, 0), new Vector2(0.175f, 0.255f), RightText, new Color(0.08f, 0.1f, 0.3f));

        // ---------- One collider so the whole notebook can be looked at ----------
        var col = rootGO.AddComponent<BoxCollider>();
        col.center = new Vector3(0, 0.02f, 0);
        col.size = new Vector3(0.47f, 0.05f, 0.32f);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(rootGO.scene);
        Selection.activeGameObject = rootGO;
        Debug.Log("Notebook built. Edit the text on LeftPageText and RightPageText.");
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

    static TextMeshPro Text(string name, Transform parent, Vector3 pos, Vector2 size, string s, Color c)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var t = g.AddComponent<TextMeshPro>();
        t.text = s;
        t.color = c;
        t.alignment = TextAlignmentOptions.TopLeft;
        t.enableAutoSizing = true;
        t.fontSizeMin = 0.2f;
        t.fontSizeMax = 1.0f;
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
