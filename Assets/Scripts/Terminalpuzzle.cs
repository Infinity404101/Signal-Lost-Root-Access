using UnityEngine;

public class TerminalPuzzle : MonoBehaviour
{
    public GameObject door;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public float interactDistance = 3f;
    public int compromisedAccount = 2; // 0 = first account, so 2 = User 03

    string[] accounts = new string[]
    {
        "User 01 - Dr. Harris",
        "User 02 - Dr. Wilson",
        "User 03 - Dr. Carter",
        "User 04 - Dr. Morgan"
    };

    string[] hints = new string[]
    {
        "Something unusual happened on the security system. Check the recent activity.",
        "Compare the login times with the information in the scientist's notebook.",
        "User 03 - Dr. Carter accessed the system at 03:47 AM, after all employees had left."
    };

    int selected = -1;
    string message = "";
    bool solved = false;
    bool panelOpen = false;
    bool lookingAt = false;
    int hintsShown = 0;

    AudioSource audioSource;
    CursorLockMode savedLock;
    bool savedVisible;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    bool PressedE()
    {
#if ENABLE_INPUT_SYSTEM
        return UnityEngine.InputSystem.Keyboard.current != null &&
               UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    void Update()
    {
        if (panelOpen) return;

        lookingAt = false;
        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                lookingAt = true;
                if (PressedE()) OpenPanel();
            }
        }
    }

    void OpenPanel()
    {
        panelOpen = true;
        lookingAt = false;
        savedLock = Cursor.lockState;
        savedVisible = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    void ClosePanel()
    {
        panelOpen = false;
        Cursor.lockState = savedLock;
        Cursor.visible = savedVisible;
        Time.timeScale = 1f;
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null) audioSource.PlayOneShot(clip);
    }

    void CheckAnswer()
    {
        if (selected < 0)
        {
            message = "Select an account first.";
            return;
        }

        if (selected == compromisedAccount)
        {
            solved = true;
            message = "";
            PlaySound(correctSound);
            if (door != null) door.SetActive(false);
        }
        else
        {
            message = "Incorrect Account - Try Again";
            PlaySound(wrongSound);
            selected = -1;
        }
    }

    void OnGUI()
    {
        if (!panelOpen)
        {
            if (lookingAt)
                GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height - 100, 300, 25),
                    "Press E to use the terminal");
            return;
        }

        float w = 520, h = 500;
        float x = (Screen.width - w) / 2;
        float y = (Screen.height - h) / 2;

        GUI.Box(new Rect(x, y, w, h), "SECURITY TERMINAL");

        if (solved)
        {
            GUI.Label(new Rect(x + 20, y + 40, w - 40, 60),
                "THREAT REMOVED - SECURITY SYSTEM RESTORED");
            if (GUI.Button(new Rect(x + 20, y + 110, 100, 30), "Close"))
            {
                ClosePanel();
            }
            return;
        }

        GUI.Label(new Rect(x + 20, y + 35, w - 40, 30),
            "BREACH DETECTED - UNAUTHORISED USER ACCESS");

        selected = GUI.SelectionGrid(new Rect(x + 20, y + 75, w - 40, 140),
            selected, accounts, 1);

        if (GUI.Button(new Rect(x + 20, y + 230, 160, 35), "Disable Account"))
        {
            CheckAnswer();
        }

        if (GUI.Button(new Rect(x + 200, y + 230, 100, 35), "Close"))
        {
            ClosePanel();
            return;
        }

        GUI.Label(new Rect(x + 20, y + 280, w - 40, 25), message);

        if (GUI.Button(new Rect(x + 20, y + 320, 100, 30), "Hint"))
        {
            if (hintsShown < hints.Length) hintsShown++;
        }

        for (int i = 0; i < hintsShown; i++)
        {
            GUI.Label(new Rect(x + 20, y + 360 + i * 40, w - 40, 40),
                "Hint " + (i + 1) + ": " + hints[i]);
        }
    }
}