using TMPro;
using UnityEngine;

public class StartMenu : MonoBehaviour
{
    public string gameTitle = "NIGHT SHIFT";
    public string subtitle = "FACILITY 7";
    public GameObject player;                 // leave empty to auto-find
    public bool skipAfterRestart = true;      // Restart from Game Over / Win goes straight into the game

    static bool alreadyPlayed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetFlag() { alreadyPlayed = false; }

    public static void ShowMenuOnNextLoad() { alreadyPlayed = false; }

    GameObject menuRoot, controlsRoot;
    bool open;

    void Start()
    {
        if (!player)
        {
            var pc = FindAnyObjectByType<PlayerController>();
            if (pc) player = pc.gameObject;
        }

        if (skipAfterRestart && alreadyPlayed) { enabled = false; return; }

        UIKit.EnsureEventSystem();
        BuildMenu();
        BuildControls();

        open = true;
        Time.timeScale = 0f;                       // also freezes the countdown
        GameTimer.SetPlayerControl(player, false);
        menuRoot.SetActive(true);
        controlsRoot.SetActive(false);
    }

    void Update()
    {
        if (!open) return;

        // Other scripts lock the cursor on start, so keep it free while the menu is up
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (controlsRoot.activeSelf && Input.GetKeyDown(KeyCode.Escape)) ShowControls(false);
    }

    void StartGame()
    {
        alreadyPlayed = true;
        open = false;
        menuRoot.SetActive(false);
        controlsRoot.SetActive(false);
        Time.timeScale = 1f;
        GameTimer.SetPlayerControl(player, true);
    }

    void ShowControls(bool show)
    {
        controlsRoot.SetActive(show);
        menuRoot.SetActive(!show);
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- UI ----------
    void BuildMenu()
    {
        var canvas = UIKit.MakeCanvas("StartMenuCanvas", 500);
        menuRoot = canvas.gameObject;
        var c = new Vector2(0.5f, 0.5f);

        UIKit.MakePanel("Bg", canvas.transform, c, new Vector2(5000, 3000), Vector2.zero, new Color(0.02f, 0.04f, 0.03f, 0.96f));

        var title = UIKit.MakeText("Title", canvas.transform, c, new Vector2(1400, 160), new Vector2(0, 260),
                                   gameTitle, 120, new Color(0.5f, 1f, 0.55f));
        title.fontStyle = FontStyles.Bold;
        UIKit.MakeText("Subtitle", canvas.transform, c, new Vector2(1000, 60), new Vector2(0, 170),
                       subtitle, 44, new Color(0.7f, 0.7f, 0.7f));

        var start = UIKit.MakeButton("Start", canvas.transform, c, new Vector2(420, 90), new Vector2(0, 30), 40, out var l1);
        l1.text = "START";
        start.onClick.AddListener(StartGame);

        var controls = UIKit.MakeButton("Controls", canvas.transform, c, new Vector2(420, 90), new Vector2(0, -80), 40, out var l2);
        l2.text = "CONTROLS";
        controls.onClick.AddListener(() => ShowControls(true));

        var quit = UIKit.MakeButton("Quit", canvas.transform, c, new Vector2(420, 90), new Vector2(0, -190), 40, out var l3);
        l3.text = "QUIT";
        quit.onClick.AddListener(QuitGame);
    }

    void BuildControls()
    {
        var canvas = UIKit.MakeCanvas("ControlsCanvas", 501);
        controlsRoot = canvas.gameObject;
        var c = new Vector2(0.5f, 0.5f);

        UIKit.MakePanel("Bg", canvas.transform, c, new Vector2(5000, 3000), Vector2.zero, new Color(0.02f, 0.04f, 0.03f, 0.97f));

        var title = UIKit.MakeText("Title", canvas.transform, c, new Vector2(1000, 90), new Vector2(0, 380),
                                   "CONTROLS", 72, new Color(0.5f, 1f, 0.55f));
        title.fontStyle = FontStyles.Bold;

        string[] keys =
        {
            "W A S D", "Mouse", "Shift", "Space", "E", "G", "Left click", "H", "Q / Esc", "Keyboard"
        };
        string[] actions =
        {
            "Move", "Look around", "Sprint", "Jump", "Interact, pick up, press buttons",
            "Drop the item you are holding", "Flip switches at the warning panel",
            "Open the hint book (hints cost time)", "Leave the panel or close the screen", "Type codes and IDs"
        };

        for (int i = 0; i < keys.Length; i++)
        {
            float y = 300f - i * 75f;
            var k = UIKit.MakeText("Key" + i, canvas.transform, c, new Vector2(380, 50), new Vector2(-380, y),
                       keys[i], 34, new Color(1f, 0.85f, 0.3f), TextAlignmentOptions.Right);
            k.fontStyle = FontStyles.Bold;
            UIKit.MakeText("Action" + i, canvas.transform, c, new Vector2(800, 50), new Vector2(230, y),
                           actions[i], 34, Color.white, TextAlignmentOptions.Left);
        }

        var bottomLeft = new Vector2(0f, 0f);
        var back = UIKit.MakeButton("Back", canvas.transform, bottomLeft, new Vector2(320, 80), new Vector2(200, 70), 36, out var l);
        l.text = "BACK  (ESC)";
        back.onClick.AddListener(() => ShowControls(false));
    }
}
