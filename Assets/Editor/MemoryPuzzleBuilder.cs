using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MemoryPuzzleBuilder
{
    const string Dir = "Assets/MemoryPuzzle";

    [MenuItem("Tools/Escape Room/Build Memory Puzzle")]
    static void Build()
    {
        if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets", "MemoryPuzzle");

        // ---------- Materials ----------
        var wallMat = Mat("MemWall", new Color(0.16f, 0.17f, 0.19f));
        var deskMat = Mat("MemDesk", new Color(0.2f, 0.22f, 0.24f));
        var plateMat = Mat("MemPlate", new Color(0.07f, 0.07f, 0.08f));
        var frameMat = Mat("MemFrame", new Color(0.05f, 0.05f, 0.06f));
        var metalMat = Mat("MemMetal", new Color(0.35f, 0.37f, 0.4f));
        var screenOff = Mat("MemScreen", new Color(0.02f, 0.02f, 0.03f));
        var termMat = Mat("MemTerminalScreen", new Color(0.02f, 0.06f, 0.03f), new Color(0.04f, 0.3f, 0.1f));
        var exitGlow = Mat("MemExitGlow", new Color(0.05f, 0.4f, 0.1f), new Color(0.2f, 1.5f, 0.4f));
        var signMat = Mat("MemSign", new Color(0.03f, 0.08f, 0.04f));
        var btnMats = new Material[4];
        for (int i = 0; i < 4; i++)
        {
            var c = MemoryPuzzle.DefaultColours[i];
            btnMats[i] = Mat("MemButton" + (i + 1), new Color(c.r * 0.8f, c.g * 0.8f, c.b * 0.8f, 1f),
                                                     new Color(c.r * 0.4f, c.g * 0.4f, c.b * 0.4f, 1f));
        }

        // ---------- Root (dropped on the ground in front of the Scene view) ----------
        var rootGO = new GameObject("MemoryPuzzle");
        Undo.RegisterCreatedObjectUndo(rootGO, "Build Memory Puzzle");
        var sv = SceneView.lastActiveSceneView;
        if (sv)
        {
            Vector3 pos = sv.pivot;
            if (Physics.Raycast(pos + Vector3.up * 50f, Vector3.down, out var hit, 200f)) pos = hit.point;
            rootGO.transform.position = pos;
            rootGO.transform.rotation = Quaternion.Euler(0, sv.rotation.eulerAngles.y, 0);
        }
        Transform root = rootGO.transform;
        var pz = rootGO.AddComponent<MemoryPuzzle>();

        // ---------- Back wall (front face at local Z = 0, players stand at -Z) ----------
        Prim(PrimitiveType.Cube, "Backdrop", root, new Vector3(1f, 1.5f, 0.1f), new Vector3(6.4f, 3f, 0.2f), wallMat, true);

        // ---------- Four flashing wall monitors ----------
        var screens = new Renderer[4];
        for (int i = 0; i < 4; i++)
        {
            var holder = new GameObject("Monitor" + (i + 1)).transform;
            holder.SetParent(root, false);
            holder.localPosition = new Vector3(-1.5f + i, 2.1f, 0);
            Prim(PrimitiveType.Cube, "Frame", holder, new Vector3(0, 0, -0.03f), new Vector3(0.9f, 0.6f, 0.06f), frameMat, true);
            var scr = Prim(PrimitiveType.Cube, "Screen", holder, new Vector3(0, 0, -0.07f), new Vector3(0.78f, 0.48f, 0.02f), screenOff, false);
            screens[i] = scr.GetComponent<Renderer>();
            Text("Number", holder, new Vector3(0, -0.4f, -0.01f), new Vector2(0.3f, 0.2f), (i + 1).ToString(), 3f, Color.white, Vector3.zero);
        }

        // ---------- Desk and terminal monitor ----------
        Prim(PrimitiveType.Cube, "Desk", root, new Vector3(0, 0.45f, -0.9f), new Vector3(2.0f, 0.9f, 0.8f), deskMat, true);
        Prim(PrimitiveType.Cube, "TerminalStand", root, new Vector3(0, 1.0f, -0.62f), new Vector3(0.12f, 0.2f, 0.06f), frameMat, false);
        var termFrame = Prim(PrimitiveType.Cube, "TerminalMonitor", root, new Vector3(0, 1.4f, -0.62f), new Vector3(1.1f, 0.7f, 0.06f), frameMat, true);
        Prim(PrimitiveType.Cube, "TerminalScreen", root, new Vector3(0, 1.4f, -0.655f), new Vector3(1.0f, 0.6f, 0.02f), termMat, false);
        var msg = Text("TerminalText", root, new Vector3(0, 1.4f, -0.672f), new Vector2(0.92f, 0.52f), "", 3f,
                       new Color(0.4f, 1f, 0.5f), Vector3.zero);
        var term = termFrame.AddComponent<MemoryTerminal>();
        term.puzzle = pz;

        // ---------- Control panel with 4 buttons ----------
        Prim(PrimitiveType.Cube, "ControlPlate", root, new Vector3(0, 0.915f, -1.05f), new Vector3(1.5f, 0.03f, 0.4f), plateMat, false);
        for (int i = 0; i < 4; i++)
        {
            float x = -0.45f + i * 0.3f;
            var b = Prim(PrimitiveType.Cube, "Button" + (i + 1), root, new Vector3(x, 0.95f, -1.0f), new Vector3(0.16f, 0.04f, 0.16f), btnMats[i], true);
            var mb = b.AddComponent<MemoryButton>();
            mb.index = i;
            mb.puzzle = pz;
            Text("ButtonNumber", root, new Vector3(x, 0.932f, -1.17f), new Vector2(0.2f, 0.12f), (i + 1).ToString(), 2.5f, Color.white, new Vector3(90, 0, 0));
        }

        // ---------- Emergency exit (hidden until solved) ----------
        var exit = new GameObject("EmergencyExit").transform;
        exit.SetParent(root, false);
        exit.localPosition = new Vector3(3.2f, 0, 0);
        Prim(PrimitiveType.Cube, "PostL", exit, new Vector3(-0.58f, 1.1f, -0.06f), new Vector3(0.12f, 2.2f, 0.12f), metalMat, true);
        Prim(PrimitiveType.Cube, "PostR", exit, new Vector3(0.58f, 1.1f, -0.06f), new Vector3(0.12f, 2.2f, 0.12f), metalMat, true);
        Prim(PrimitiveType.Cube, "Top", exit, new Vector3(0, 2.26f, -0.06f), new Vector3(1.28f, 0.12f, 0.12f), metalMat, true);
        Prim(PrimitiveType.Cube, "GlowPanel", exit, new Vector3(0, 1.1f, -0.005f), new Vector3(1.04f, 2.2f, 0.01f), exitGlow, false);
        Prim(PrimitiveType.Cube, "SignPlate", exit, new Vector3(0, 2.6f, -0.04f), new Vector3(1.1f, 0.25f, 0.04f), signMat, false);
        Text("ExitText", exit, new Vector3(0, 2.6f, -0.065f), new Vector2(1.0f, 0.2f), "EMERGENCY EXIT", 3f, new Color(0.3f, 1f, 0.4f), Vector3.zero);

        var doorPivot = new GameObject("DoorPivot").transform;
        doorPivot.SetParent(exit, false);
        doorPivot.localPosition = new Vector3(-0.52f, 0, -0.05f);
        Prim(PrimitiveType.Cube, "Door", doorPivot, new Vector3(0.52f, 1.1f, 0), new Vector3(1.04f, 2.2f, 0.05f), metalMat, true);

        var lightGO = new GameObject("ExitLight");
        lightGO.transform.SetParent(exit, false);
        lightGO.transform.localPosition = new Vector3(0, 1.1f, -0.7f);
        var l = lightGO.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(0.3f, 1f, 0.4f);
        l.range = 5f;
        l.intensity = 2f;

        // ---------- Wire the puzzle ----------
        pz.monitorScreens = screens;
        pz.messageText = msg;
        pz.emergencyExit = exit.gameObject;
        pz.exitDoor = doorPivot;
        pz.sequence = new[] { 0, 2, 1, 3 };

        exit.gameObject.SetActive(false);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(rootGO.scene);
        Selection.activeGameObject = rootGO;
        Debug.Log("Memory puzzle built. Move it where you want, set the Sequence, and add your On Solved actions.");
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

    static TextMeshPro Text(string name, Transform parent, Vector3 pos, Vector2 size, string s, float maxSize, Color c, Vector3 euler)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(euler);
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

    static Material Mat(string name, Color c, Color? emission = null)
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
        if (emission.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission.Value);
        }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}
