using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class NetworkPuzzleBuilder
{
    const string Dir = "Assets/NetworkPuzzle";

    // Cable A, B, C -> port number. The diagram is drawn from this.
    static readonly int[] Solution = { 2, 3, 1 };
    static readonly string[] Letters = { "A", "B", "C" };
    static readonly string[] PortNames = { "UPLINK", "CAMERA SERVER", "DOOR CONTROL" };
    static readonly Color[] CableColours =
    {
        new Color(1f, 0.5f, 0.1f),     // A orange
        new Color(0.2f, 0.55f, 1f),    // B blue
        new Color(0.75f, 0.3f, 1f)     // C purple
    };

    [MenuItem("Tools/Escape Room/Build Network Puzzle")]
    static void Build()
    {
        if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets", "NetworkPuzzle");

        // ---------- Materials ----------
        var wall = Mat("NetWall", new Color(0.16f, 0.17f, 0.19f), 0.2f, null);
        var board = Mat("NetBoard", new Color(0.05f, 0.06f, 0.08f), 0.3f, null);
        var metal = Mat("NetMetal", new Color(0.35f, 0.37f, 0.4f), 0.7f, null);
        var body = Mat("NetSwitch", new Color(0.12f, 0.13f, 0.15f), 0.4f, null);
        var portM = Mat("NetPort", new Color(0.02f, 0.02f, 0.03f), 0.2f, null);
        var lampM = Mat("NetLamp", new Color(0.25f, 0.03f, 0.03f), 0.3f, null);
        var screen = Mat("NetScreen", new Color(0.02f, 0.06f, 0.03f), 0.3f, new Color(0.03f, 0.2f, 0.07f));
        var btnM = Mat("NetButton", new Color(0.7f, 0.05f, 0.05f), 0.4f, new Color(0.5f, 0.02f, 0.02f));
        var cableM = new Material[3];
        for (int i = 0; i < 3; i++) cableM[i] = Mat("NetCable" + Letters[i], CableColours[i], 0.35f, null);

        // ---------- Root (front faces -Z, players stand at -Z) ----------
        var rootGO = new GameObject("NetworkPuzzle");
        Undo.RegisterCreatedObjectUndo(rootGO, "Build Network Puzzle");
        var sv = SceneView.lastActiveSceneView;
        if (sv)
        {
            Vector3 pos = sv.pivot;
            if (Physics.Raycast(pos + Vector3.up * 50f, Vector3.down, out var hit, 200f)) pos = hit.point;
            rootGO.transform.position = pos;
            rootGO.transform.rotation = Quaternion.Euler(0, sv.rotation.eulerAngles.y, 0);
        }
        Transform root = rootGO.transform;
        var pz = rootGO.AddComponent<NetworkPuzzle>();

        Prim(PrimitiveType.Cube, "Backdrop", root, new Vector3(0, 1.5f, 0.1f), new Vector3(4.8f, 3f, 0.2f), wall, true);

        // ---------- Configuration diagram ----------
        var diag = new GameObject("Diagram").transform;
        diag.SetParent(root, false);
        diag.localPosition = new Vector3(-1.4f, 1.75f, -0.02f);

        Prim(PrimitiveType.Cube, "DiagramBoard", diag, Vector3.zero, new Vector3(1.6f, 1.15f, 0.04f), board, true);
        Text("DiagramTitle", diag, new Vector3(0, 0.47f, -0.0215f), new Vector2(1.4f, 0.1f),
             "<b>NETWORK CONFIGURATION</b>", 2f, Color.white, TextAlignmentOptions.Center);
        Text("HeadCable", diag, new Vector3(-0.55f, 0.32f, -0.0215f), new Vector2(0.3f, 0.06f),
             "CABLE", 1f, new Color(0.7f, 0.7f, 0.7f), TextAlignmentOptions.Center);
        Text("HeadPort", diag, new Vector3(0.15f, 0.32f, -0.0215f), new Vector2(0.3f, 0.06f),
             "PORT", 1f, new Color(0.7f, 0.7f, 0.7f), TextAlignmentOptions.Center);

        float[] ys = { 0.15f, -0.07f, -0.29f };
        for (int i = 0; i < 3; i++)
        {
            Prim(PrimitiveType.Cube, "CableNode" + Letters[i], diag, new Vector3(-0.55f, ys[i], -0.025f),
                 new Vector3(0.14f, 0.1f, 0.01f), cableM[i], false);
            Text("CableLetter" + Letters[i], diag, new Vector3(-0.55f, ys[i], -0.0305f), new Vector2(0.14f, 0.1f),
                 "<b>" + Letters[i] + "</b>", 2.5f, Color.white, TextAlignmentOptions.Center);

            Prim(PrimitiveType.Cube, "PortNode" + (i + 1), diag, new Vector3(0.15f, ys[i], -0.025f),
                 new Vector3(0.14f, 0.1f, 0.01f), portM, false);
            Text("PortNumber" + (i + 1), diag, new Vector3(0.15f, ys[i], -0.0305f), new Vector2(0.14f, 0.1f),
                 "<b>" + (i + 1) + "</b>", 2.5f, Color.white, TextAlignmentOptions.Center);
            Text("PortName" + (i + 1), diag, new Vector3(0.47f, ys[i], -0.0215f), new Vector2(0.42f, 0.09f),
                 PortNames[i], 1f, new Color(0.7f, 0.9f, 0.7f), TextAlignmentOptions.Left);
        }

        for (int i = 0; i < 3; i++)
        {
            int port = Solution[i] - 1;
            Line(diag, new Vector2(-0.48f, ys[i]), new Vector2(0.08f, ys[port]), -0.023f - 0.004f * i, 0.014f, cableM[i]);
        }

        Text("DiagramNote", diag, new Vector3(0, -0.49f, -0.0215f), new Vector2(1.45f, 0.08f),
             "Connect each cable to the port it points to, then press RESTORE NETWORK.",
             0.8f, new Color(0.6f, 0.6f, 0.6f), TextAlignmentOptions.Center);

        // ---------- Network switch with 3 ports ----------
        Prim(PrimitiveType.Cube, "SwitchBody", root, new Vector3(0.9f, 1.9f, -0.04f), new Vector3(1.3f, 0.6f, 0.08f), body, true);
        Text("SwitchTitle", root, new Vector3(0.9f, 2.14f, -0.081f), new Vector2(1.1f, 0.08f),
             "<b>CORE SWITCH</b>", 1.2f, new Color(0.8f, 0.8f, 0.8f), TextAlignmentOptions.Center);

        var ports = new NetworkPort[3];
        for (int p = 0; p < 3; p++)
        {
            float x = 0.6f + 0.3f * p;

            var socketGO = Prim(PrimitiveType.Cube, "Port" + (p + 1), root, new Vector3(x, 1.85f, -0.085f),
                                new Vector3(0.15f, 0.1f, 0.02f), portM, true);
            var point = new GameObject("SocketPoint" + (p + 1)).transform;
            point.SetParent(root, false);
            point.localPosition = new Vector3(x, 1.85f, -0.12f);

            var lamp = Prim(PrimitiveType.Sphere, "PortLamp" + (p + 1), root, new Vector3(x, 1.97f, -0.085f),
                            Vector3.one * 0.04f, lampM, false);
            Text("PortLabel" + (p + 1), root, new Vector3(x, 2.05f, -0.081f), new Vector2(0.26f, 0.07f),
                 "PORT " + (p + 1), 1f, Color.white, TextAlignmentOptions.Center);

            var port = socketGO.AddComponent<NetworkPort>();
            port.index = p;
            port.puzzle = pz;
            port.socket = point;
            port.lamp = lamp.GetComponent<Renderer>();
            ports[p] = port;
        }

        // ---------- Status screen and network lamp ----------
        Prim(PrimitiveType.Cube, "StatusFrame", root, new Vector3(0.9f, 2.65f, -0.03f), new Vector3(1.3f, 0.42f, 0.05f), body, false);
        Prim(PrimitiveType.Cube, "StatusScreen", root, new Vector3(0.9f, 2.65f, -0.0575f), new Vector3(1.22f, 0.34f, 0.01f), screen, false);
        var status = Text("StatusText", root, new Vector3(0.9f, 2.65f, -0.066f), new Vector2(1.16f, 0.3f),
                          "", 2.2f, new Color(0.4f, 1f, 0.5f), TextAlignmentOptions.Center);

        var netLamp = Prim(PrimitiveType.Sphere, "NetworkLamp", root, new Vector3(1.5f, 2.35f, -0.03f),
                           Vector3.one * 0.07f, lampM, false);
        Text("NetworkLabel", root, new Vector3(1.24f, 2.35f, -0.004f), new Vector2(0.3f, 0.07f),
             "NETWORK", 1f, Color.white, TextAlignmentOptions.Right);

        // ---------- Cable clamp and the three cables ----------
        Prim(PrimitiveType.Cube, "CableClamp", root, new Vector3(0.9f, 1.45f, -0.03f), new Vector3(1.3f, 0.08f, 0.06f), metal, false);

        var cables = new NetworkCable[3];
        for (int i = 0; i < 3; i++)
        {
            float x = 0.6f + 0.3f * i;

            var anchor = new GameObject("Anchor" + Letters[i]).transform;
            anchor.SetParent(root, false);
            anchor.localPosition = new Vector3(x, 1.45f, -0.065f);

            var plug = new GameObject("Cable_" + Letters[i]).transform;
            plug.SetParent(root, false);
            plug.localPosition = new Vector3(x, 1.12f, -0.2f);

            var plugBody = Prim(PrimitiveType.Cube, "PlugBody", plug, Vector3.zero, new Vector3(0.09f, 0.07f, 0.05f), cableM[i], false);
            Prim(PrimitiveType.Cube, "Tag", plug, new Vector3(0, -0.085f, -0.02f), new Vector3(0.11f, 0.08f, 0.012f), cableM[i], false);
            Text("TagLetter", plug, new Vector3(0, -0.085f, -0.0265f), new Vector2(0.1f, 0.075f),
                 "<b>" + Letters[i] + "</b>", 2f, Color.white, TextAlignmentOptions.Center);

            var col = plug.gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0, -0.05f, -0.01f);
            col.size = new Vector3(0.12f, 0.2f, 0.07f);

            var cable = plug.gameObject.AddComponent<NetworkCable>();
            cable.index = i;
            cable.puzzle = pz;
            cable.anchor = anchor;
            cable.plugRenderer = plugBody.GetComponent<Renderer>();
            cable.colour = CableColours[i];
            cables[i] = cable;
        }

        // ---------- Restore button ----------
        Prim(PrimitiveType.Cube, "ButtonPlate", root, new Vector3(1.85f, 1.5f, -0.02f), new Vector3(0.36f, 0.5f, 0.04f), board, false);
        var btn = Prim(PrimitiveType.Cylinder, "RestoreButton", root, new Vector3(1.85f, 1.5f, -0.055f),
                       new Vector3(0.16f, 0.02f, 0.16f), btnM, true);
        btn.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var nb = btn.AddComponent<NetworkButton>();
        nb.puzzle = pz;
        Text("RestoreLabel", root, new Vector3(1.85f, 1.73f, -0.041f), new Vector2(0.33f, 0.1f),
             "<b>RESTORE\nNETWORK</b>", 1.2f, Color.white, TextAlignmentOptions.Center);

        // ---------- Wire the puzzle ----------
        pz.cables = cables;
        pz.ports = ports;
        pz.statusText = status;
        pz.networkLamp = netLamp.GetComponent<Renderer>();
        pz.correctPort = (int[])Solution.Clone();

        // ---------- Link to the memory puzzle, if there is one ----------
        var mp = Object.FindAnyObjectByType<MemoryPuzzle>();
        if (mp)
        {
            mp.startPowered = false;
            EditorUtility.SetDirty(mp);
            UnityEventTools.AddPersistentListener(pz.onSolved, mp.PowerOn);
            Debug.Log("Network puzzle linked: solving it calls MemoryPuzzle.PowerOn().");
        }
        else
        {
            Debug.LogWarning("NetworkPuzzleBuilder: no MemoryPuzzle in the scene. Add MemoryPuzzle > PowerOn to On Solved later.");
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(rootGO.scene);
        Selection.activeGameObject = rootGO;
        Debug.Log("Network puzzle built. Move it where you want it.");
    }

    // ---------- Helpers ----------
    static void Line(Transform parent, Vector2 a, Vector2 b, float z, float thick, Material m)
    {
        var g = Prim(PrimitiveType.Cube, "Line", parent,
                     new Vector3((a.x + b.x) / 2f, (a.y + b.y) / 2f, z),
                     new Vector3(Vector2.Distance(a, b), thick, 0.003f), m, false);
        float ang = Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg;
        g.transform.localRotation = Quaternion.Euler(0, 0, ang);
    }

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
                            Color c, TextAlignmentOptions align)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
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
