using UnityEngine;

public class ReadableNote : MonoBehaviour
{
    public string title = "Security Log";
    [TextArea(4, 10)]
    public string body = "RECENT LOGIN ACTIVITY\n\nUser 01 - Dr. Harris - 08:15 PM\nUser 02 - Dr. Wilson - 09:40 PM\nUser 04 - Dr. Morgan - 11:10 PM\nUser 03 - Dr. Carter - 03:47 AM";
    public float interactDistance = 3f;

    bool lookingAt = false;
    bool panelOpen = false;
    CursorLockMode savedLock;
    bool savedVisible;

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

    void OnGUI()
    {
        if (!panelOpen)
        {
            if (lookingAt)
                GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height - 100, 300, 25),
                    "Press E to read");
            return;
        }

        float w = 500, h = 320;
        float x = (Screen.width - w) / 2;
        float y = (Screen.height - h) / 2;

        GUI.Box(new Rect(x, y, w, h), title);
        GUI.Label(new Rect(x + 20, y + 35, w - 40, h - 100), body);

        if (GUI.Button(new Rect(x + 20, y + h - 50, 100, 30), "Close"))
        {
            ClosePanel();
        }
    }
}