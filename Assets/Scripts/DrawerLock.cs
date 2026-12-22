using UnityEngine;

public class DrawerLock : MonoBehaviour
{
    public GameObject notebook;
    public string correctCode = "LOCK";
    public float interactDistance = 3f;

    // Optional: the part that slides out. Leave empty to slide this object.
    public Transform drawerToMove;
    // How far it slides. Leave at 0, 0, 0 for nothing to move.
    public Vector3 slideAmount = new Vector3(0, 0, 0);

    string typed = "";
    string message = "";
    bool opened = false;
    bool panelOpen = false;
    bool lookingAtDrawer = false;
    int hintsShown = 0;
    float messageUntil = 0f;

    CursorLockMode savedLock;
    bool savedVisible;

    string[] hints = new string[]
    {
        "Have you noticed the four fruits?",
        "Take the first letter of each fruit. What does it spell?",
        "Lemon begins with L, orange begins with O. Spell LOCK."
    };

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
        if (opened || panelOpen) return;

        lookingAtDrawer = false;
        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                lookingAtDrawer = true;
                if (PressedE()) OpenPanel();
            }
        }
    }

    void OpenPanel()
    {
        panelOpen = true;
        lookingAtDrawer = false;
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

    void OnGUI()
    {
        if (opened)
        {
            if (Time.time < messageUntil)
                GUI.Label(new Rect(20, 20, 400, 25), "The drawer is open. You got the notebook!");
            return;
        }

        if (!panelOpen)
        {
            if (lookingAtDrawer)
                GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height - 100, 300, 25),
                    "Press E to open the drawer");
            return;
        }

        GUI.Label(new Rect(20, 20, 300, 25), "Click the box, then type the code:");
        typed = GUI.TextField(new Rect(20, 50, 200, 30), typed, 4);

        if (GUI.Button(new Rect(20, 90, 100, 30), "Enter"))
        {
            if (typed.ToUpper() == correctCode)
            {
                opened = true;
                if (notebook != null) notebook.SetActive(true);

                Transform mover = drawerToMove != null ? drawerToMove : transform;
                mover.localPosition += slideAmount;

                ClosePanel();
                messageUntil = Time.time + 4f;
                return;
            }
            else
            {
                typed = "";
                message = "Wrong code, try again";
            }
        }

        if (GUI.Button(new Rect(130, 90, 100, 30), "Close"))
        {
            ClosePanel();
            return;
        }

        GUI.Label(new Rect(20, 130, 300, 25), message);

        if (GUI.Button(new Rect(20, 170, 100, 30), "Hint"))
        {
            if (hintsShown < hints.Length) hintsShown++;
        }

        for (int i = 0; i < hintsShown; i++)
        {
            GUI.Label(new Rect(20, 210 + i * 25, 700, 25),
                "Hint " + (i + 1) + ": " + hints[i]);
        }
    }
}