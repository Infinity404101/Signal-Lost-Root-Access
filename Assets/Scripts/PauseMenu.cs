using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public KeyCode key = KeyCode.Escape;
    public GameObject player;          // leave empty to auto-find

    GameObject root;
    bool open, wasLocked;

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

    void Update()
    {
        bool locked = Cursor.lockState == CursorLockMode.Locked;

        if (Input.GetKeyDown(key))
        {
            if (open) Resume();
            // Only open during normal play: not while another screen has the cursor,
            // not while the game is frozen (start menu, game over, win)
            else if (locked && wasLocked && Time.timeScale > 0f) Pause();
        }

        wasLocked = locked;
    }

    void Pause()
    {
        open = true;
        root.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;
        GameTimer.SetPlayerControl(player, false);
    }

    void Resume()
    {
        open = false;
        root.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        GameTimer.SetPlayerControl(player, true);
    }

    void Reload()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void MainMenu()
    {
        StartMenu.ShowMenuOnNextLoad();
        Reload();
    }

    void QuitGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Build()
    {
        var canvas = UIKit.MakeCanvas("PauseCanvas", 450);
        root = canvas.gameObject;
        var c = new Vector2(0.5f, 0.5f);

        UIKit.MakePanel("Dim", canvas.transform, c, new Vector2(5000, 3000), Vector2.zero, new Color(0, 0, 0, 0.8f));
        var title = UIKit.MakeText("Title", canvas.transform, c, new Vector2(1000, 120), new Vector2(0, 250),
                                   "PAUSED", 90, new Color(0.5f, 1f, 0.55f));
        title.fontStyle = FontStyles.Bold;

        string[] names = { "RESUME", "MAIN MENU", "RESTART", "QUIT" };
        System.Action[] actions = { Resume, MainMenu, Reload, QuitGame };
        for (int i = 0; i < names.Length; i++)
        {
            var act = actions[i];
            var b = UIKit.MakeButton("Btn" + i, canvas.transform, c, new Vector2(420, 90),
                                     new Vector2(0, 100 - i * 110), 40, out var label);
            label.text = names[i];
            b.onClick.AddListener(() => act());
        }
    }
}