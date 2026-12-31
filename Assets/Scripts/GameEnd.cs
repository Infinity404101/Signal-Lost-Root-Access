using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEnd : MonoBehaviour
{
    public static GameEnd Instance { get; private set; }

    public GameObject player;          // leave empty to auto-find
    public bool IsWon { get; private set; }

    GameObject root;
    TMP_Text timeText;

    void Awake() { Instance = this; }

    void Start()
    {
        if (!player)
        {
            var pc = FindAnyObjectByType<PlayerController>();
            if (pc) player = pc.gameObject;
        }
        UIKit.EnsureEventSystem();
        Build();
    }

    public void Win()
    {
        var gt = GameTimer.Instance;
        if (IsWon || (gt != null && gt.IsOver)) return;   // too late if time ran out
        IsWon = true;

        float left = 0f;
        if (gt != null) { left = gt.Remaining; gt.StopTimer(); }

        int t = Mathf.CeilToInt(left);
        timeText.text = "Time remaining  " + (t / 60).ToString("00") + ":" + (t % 60).ToString("00");

        GameTimer.SetPlayerControl(player, false);
        root.SetActive(true);
        Time.timeScale = 0f;
    }

    void Restart()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Build()
    {
        var canvas = UIKit.MakeCanvas("WinCanvas", 400);
        root = canvas.gameObject;
        var c = new Vector2(0.5f, 0.5f);

        UIKit.MakePanel("Dim", canvas.transform, c, new Vector2(5000, 3000), Vector2.zero, new Color(0, 0, 0, 0.88f));
        var title = UIKit.MakeText("Title", canvas.transform, c, new Vector2(1400, 160), new Vector2(0, 150),
            "YOU ESCAPED", 120, new Color(0.3f, 1f, 0.4f));
        title.fontStyle = FontStyles.Bold;
        UIKit.MakeText("Message", canvas.transform, c, new Vector2(1200, 70), new Vector2(0, 40),
            "The emergency exit is open. You made it out.", 38, Color.white);
        timeText = UIKit.MakeText("Time", canvas.transform, c, new Vector2(1200, 70), new Vector2(0, -30),
            "", 42, new Color(1f, 0.85f, 0.3f));

        var restart = UIKit.MakeButton("Restart", canvas.transform, c, new Vector2(320, 80), new Vector2(-190, -150), 36, out var l1);
        l1.text = "RESTART";
        restart.onClick.AddListener(Restart);

        var quit = UIKit.MakeButton("Quit", canvas.transform, c, new Vector2(320, 80), new Vector2(190, -150), 36, out var l2);
        l2.text = "QUIT";
        quit.onClick.AddListener(QuitGame);

        root.SetActive(false);
    }
}