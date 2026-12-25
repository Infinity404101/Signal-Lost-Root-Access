using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class HintPuzzle
{
    public string title = "Puzzle";
    [TextArea(2, 5)] public string[] hints = new string[3];
    public int[] costSeconds = { 30, 60, 90 };   // time lost for hint 1, 2, 3
    [NonSerialized] public bool[] revealed;

    public void Init()
    {
        if (hints == null || hints.Length != 3) Array.Resize(ref hints, 3);
        if (costSeconds == null || costSeconds.Length != 3) costSeconds = new[] { 30, 60, 90 };
        revealed = new bool[3];
    }
}

public class HintBook : MonoBehaviour
{
    public KeyCode key = KeyCode.H;
    public bool pauseTimerWhileOpen = false;   // true = reading the book is free
    public GameObject player;                  // leave empty to auto-find
    public List<HintPuzzle> puzzles = new List<HintPuzzle>();

    GameObject root;
    TMP_Text puzzleTitle;
    Button[] puzzleButtons;
    readonly Button[] slotButtons = new Button[3];
    readonly TMP_Text[] slotLabels = new TMP_Text[3];
    int selected;
    bool open;

    static readonly Color Normal = new Color(0.16f, 0.22f, 0.16f, 0.95f);
    static readonly Color Selected = new Color(0.25f, 0.5f, 0.25f, 1f);

    void Start()
    {
        if (!player)
        {
            var pc = FindAnyObjectByType<PlayerController>();
            if (pc) player = pc.gameObject;
        }
        if (puzzles.Count == 0) AddDefaults();
        foreach (var p in puzzles) p.Init();

        UIKit.EnsureEventSystem();
        Build();
        root.SetActive(false);
    }

    void Update()
    {
        var gt = GameTimer.Instance;
        if (gt != null && gt.IsOver)
        {
            if (open) Close();
            return;
        }

        if (Input.GetKeyDown(key) || (open && Input.GetKeyDown(KeyCode.Escape)))
        {
            if (open) Close();
            else if (Cursor.lockState == CursorLockMode.Locked) Open();   // not while at the switch panel
        }
    }

    void Open()
    {
        open = true;
        root.SetActive(true);
        GameTimer.SetPlayerControl(player, false);
        if (pauseTimerWhileOpen && GameTimer.Instance) GameTimer.Instance.paused = true;
        Refresh();
    }

    void Close()
    {
        open = false;
        root.SetActive(false);
        if (GameTimer.Instance) GameTimer.Instance.paused = false;
        GameTimer.SetPlayerControl(player, true);
    }

    void Reveal(int level)
    {
        var p = puzzles[selected];
        if (p.revealed[level]) return;
        if (level > 0 && !p.revealed[level - 1]) return;

        if (GameTimer.Instance) GameTimer.Instance.AddPenalty(p.costSeconds[level]);
        p.revealed[level] = true;
        Refresh();
    }

    void Refresh()
    {
        for (int i = 0; i < puzzleButtons.Length; i++)
            UIKit.SetNormal(puzzleButtons[i], i == selected ? Selected : Normal);

        var p = puzzles[selected];
        puzzleTitle.text = p.title;

        for (int i = 0; i < 3; i++)
        {
            bool shown = p.revealed[i];
            bool unlockable = i == 0 || p.revealed[i - 1];
            slotButtons[i].interactable = !shown && unlockable;

            if (shown)
            {
                slotLabels[i].text = "<b>Hint " + (i + 1) + "</b>\n" + p.hints[i];
                slotLabels[i].color = Color.white;
            }
            else if (unlockable)
            {
                slotLabels[i].text = "<b>Hint " + (i + 1) + "</b>   click to reveal (costs " + p.costSeconds[i] + " seconds)";
                slotLabels[i].color = new Color(0.8f, 1f, 0.8f);
            }
            else
            {
                slotLabels[i].text = "Hint " + (i + 1) + "   locked (reveal hint " + i + " first)";
                slotLabels[i].color = new Color(0.5f, 0.5f, 0.5f);
            }
        }
    }

    // ---------- UI ----------
    void Build()
    {
        var canvas = UIKit.MakeCanvas("HintBookCanvas", 200);
        root = canvas.gameObject;

        var center = new Vector2(0.5f, 0.5f);
        var top = new Vector2(0.5f, 1f);
        var topLeft = new Vector2(0f, 1f);
        var bottom = new Vector2(0.5f, 0f);

        UIKit.MakePanel("Dim", canvas.transform, center, new Vector2(5000, 3000), Vector2.zero, new Color(0, 0, 0, 0.6f));
        var book = UIKit.MakePanel("Book", canvas.transform, center, new Vector2(1200, 720), Vector2.zero, new Color(0.07f, 0.09f, 0.07f, 0.97f)).transform;

        var title = UIKit.MakeText("Title", book, top, new Vector2(1000, 60), new Vector2(0, -40), "FIELD GUIDE", 48, new Color(0.7f, 1f, 0.7f));
        title.fontStyle = FontStyles.Bold;
        UIKit.MakeText("Sub", book, top, new Vector2(1000, 34), new Vector2(0, -85),
            "Each hint costs time. Later hints cost more.", 24, new Color(1f, 0.75f, 0.3f));

        // Puzzle list (left)
        puzzleButtons = new Button[puzzles.Count];
        for (int i = 0; i < puzzles.Count; i++)
        {
            int idx = i;
            var b = UIKit.MakeButton("Puzzle" + i, book, topLeft, new Vector2(300, 60), new Vector2(190, -240 - i * 75), 26, out var label);
            label.text = puzzles[i].title;
            b.onClick.AddListener(() => { selected = idx; Refresh(); });
            puzzleButtons[i] = b;
        }

        // Selected puzzle name and the 3 hint slots (right)
        puzzleTitle = UIKit.MakeText("PuzzleTitle", book, topLeft, new Vector2(780, 40), new Vector2(770, -150), "", 34, Color.white);
        for (int i = 0; i < 3; i++)
        {
            int level = i;
            var b = UIKit.MakeButton("Hint" + i, book, topLeft, new Vector2(780, 140), new Vector2(770, -240 - i * 165), 24, out var label);
            label.alignment = TextAlignmentOptions.Left;
            label.enableAutoSizing = true;
            label.fontSizeMin = 14;
            label.fontSizeMax = 24;
            b.onClick.AddListener(() => Reveal(level));
            slotButtons[i] = b;
            slotLabels[i] = label;
        }

        UIKit.MakeText("Footer", book, bottom, new Vector2(800, 30), new Vector2(0, 28), "Press H or Esc to close", 22, new Color(0.6f, 0.6f, 0.6f));
    }

    // ---------- Default hints (edit these in the Inspector) ----------
    void AddDefaults()
    {
        puzzles.Add(new HintPuzzle
        {
            title = "Colour Buttons",
            hints = new[] {
                "Something in the room shows a colour order. Check the walls and props.",
                "Press the four coloured buttons in the order you found, then press Submit. Reset clears your input.",
                "EDIT ME: write the exact colour order here." }
        });
        puzzles.Add(new HintPuzzle
        {
            title = "Signal Detector",
            hints = new[] {
                "The map shows a route and a code. Find the detector too.",
                "Hold the detector (E to pick up). The beeps get faster as you near the transmitter.",
                "Walk until the beeps are very fast and the bar is almost full, then stand still for a few seconds." }
        });
        puzzles.Add(new HintPuzzle
        {
            title = "Switch Panel",
            hints = new[] {
                "The warning panel needs a startup sequence. Open it with E.",
                "Think about which system must be running before the one that depends on it.",
                "EDIT ME: write the exact switch order here." }
        });
    }
}
