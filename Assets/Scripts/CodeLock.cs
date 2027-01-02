using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class CodeLock : MonoBehaviour, IInteractable
{
    [Header("Code")]
    public string correctCode = "SIGNAL";
    public bool ignoreCase = true;
    public int maxLength = 12;
    public bool autoSubmitAtLength = false;   // true = checks as soon as the code length is reached

    [Header("What to hide")]
    public GameObject[] hideObjects;
    public bool fullyDisable = true;          // true = SetActive(false); false = hide the visuals only

    [Header("Other")]
    public string title = "ENTER ACCESS CODE";
    public GameObject player;                 // leave empty to auto-find
    public UnityEvent onSolved;

    string input = "";
    bool open, locked, solved;
    GameObject root;
    TMP_Text codeText, statusText;

    void Start()
    {
        if (!player)
        {
            var pc = FindAnyObjectByType<PlayerController>();
            if (pc) player = pc.gameObject;
        }
        UIKit.EnsureEventSystem();
        Build();
        root.SetActive(false);
    }

    public void Interact()
    {
        if (open || solved) return;
        open = true;
        input = "";
        statusText.text = "";
        Refresh();
        root.SetActive(true);
        GameTimer.SetPlayerControl(player, false);
    }

    void Update()
    {
        if (!open) return;

        if (GameTimer.Instance != null && GameTimer.Instance.IsOver)
        {
            open = false;
            root.SetActive(false);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape)) { Close(); return; }
        if (locked) return;

        foreach (char c in Input.inputString)
        {
            if (c == '\b') { if (input.Length > 0) input = input.Substring(0, input.Length - 1); }
            else if (c == '\n' || c == '\r') { Submit(); return; }
            else if (char.IsLetterOrDigit(c) && input.Length < maxLength) input += c;
        }
        Refresh();

        if (autoSubmitAtLength && input.Length == correctCode.Length) Submit();
    }

    public void Submit()
    {
        if (locked || solved || input.Length == 0) return;
        StartCoroutine(Check());
    }

    IEnumerator Check()
    {
        locked = true;
        var cmp = ignoreCase ? System.StringComparison.OrdinalIgnoreCase : System.StringComparison.Ordinal;

        if (string.Equals(input, correctCode, cmp))
        {
            solved = true;
            statusText.color = new Color(0.3f, 1f, 0.4f);
            statusText.text = "ACCESS GRANTED";
            yield return new WaitForSeconds(1f);
            HideTargets();
            onSolved.Invoke();
            Close();
        }
        else
        {
            statusText.color = new Color(1f, 0.25f, 0.2f);
            statusText.text = "INCORRECT CODE";
            yield return new WaitForSeconds(1f);
            input = "";
            statusText.text = "";
            Refresh();
            locked = false;
        }
    }

    void HideTargets()
    {
        foreach (var go in hideObjects)
        {
            if (!go) continue;
            if (fullyDisable) go.SetActive(false);
            else
            {
                foreach (var r in go.GetComponentsInChildren<Renderer>()) r.enabled = false;
            }
        }
    }

    void Close()
    {
        open = false;
        root.SetActive(false);
        GameTimer.SetPlayerControl(player, true);
    }

    void Refresh()
    {
        codeText.text = input.Length == 0 ? "_" : input.ToUpperInvariant() + "_";
    }

    void Build()
    {
        var canvas = UIKit.MakeCanvas("CodeLockCanvas", 250);
        root = canvas.gameObject;
        var c = new Vector2(0.5f, 0.5f);
        var green = new Color(0.5f, 1f, 0.55f);

        UIKit.MakePanel("Dim", canvas.transform, c, new Vector2(5000, 3000), Vector2.zero, new Color(0, 0, 0, 0.75f));
        var panel = UIKit.MakePanel("Panel", canvas.transform, c, new Vector2(800, 440), Vector2.zero,
                                    new Color(0.03f, 0.07f, 0.04f, 0.98f)).transform;

        var t = UIKit.MakeText("Title", panel, c, new Vector2(700, 50), new Vector2(0, 150), title, 38, green);
        t.fontStyle = FontStyles.Bold;

        UIKit.MakePanel("CodeBack", panel, c, new Vector2(600, 100), new Vector2(0, 50), new Color(0.08f, 0.14f, 0.09f, 1f));
        codeText = UIKit.MakeText("Code", panel, c, new Vector2(580, 90), new Vector2(0, 50), "_", 60, Color.white);
        codeText.fontStyle = FontStyles.Bold;

        statusText = UIKit.MakeText("Status", panel, c, new Vector2(700, 50), new Vector2(0, -30), "", 34, Color.white);

        var ok = UIKit.MakeButton("Enter", panel, c, new Vector2(240, 70), new Vector2(-140, -110), 30, out var l1);
        l1.text = "ENTER";
        ok.onClick.AddListener(Submit);

        var cancel = UIKit.MakeButton("Cancel", panel, c, new Vector2(240, 70), new Vector2(140, -110), 30, out var l2);
        l2.text = "CANCEL (ESC)";
        cancel.onClick.AddListener(Close);

        UIKit.MakeText("Help", panel, c, new Vector2(700, 30), new Vector2(0, -185),
                       "Type the code, then press Enter", 22, new Color(0.6f, 0.6f, 0.6f));
    }
}
