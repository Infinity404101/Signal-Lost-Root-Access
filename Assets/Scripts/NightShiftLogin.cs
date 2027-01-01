
using UnityEngine;
using UnityEngine.Events;

public class NightShiftLogin : MonoBehaviour, IInteractable
{
    [Header("Login Settings")]
    public string correctUserID = "2244";
    public string terminalDay = "WEDNESDAY";
    public bool terminalPowered = true;

    [Header("Login Event")]
    public UnityEvent onLoginGranted;

    private string enteredID = "";
    private bool loginScreenOpen = false;
    private bool loggedIn = false;
    private bool successScreenOpen = false;
    private bool accessDenied = false;

    public void Interact()
    {
        if (!terminalPowered || loggedIn)
            return;

        loginScreenOpen = true;
        enteredID = "";
        accessDenied = false;
    }

    void Update()
    {
        if (!loginScreenOpen || loggedIn)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            loginScreenOpen = false;
            enteredID = "";
            return;
        }

        for (int i = 0; i <= 9; i++)
        {
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0 + i)) ||
                Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad0 + i)))
            {
                if (enteredID.Length < 4)
                {
                    enteredID += i.ToString();
                    accessDenied = false;
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            if (enteredID.Length > 0)
                enteredID = enteredID.Substring(0, enteredID.Length - 1);

            accessDenied = false;
        }

        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            SubmitLogin();
        }
    }

    void SubmitLogin()
    {
        if (enteredID == correctUserID)
        {
            loggedIn = true;
            loginScreenOpen = false;
            successScreenOpen = true;
            accessDenied = false;

            Debug.Log("LOGIN GRANTED - Dr Carter authenticated.");

            onLoginGranted?.Invoke();
        }
        else
        {
            enteredID = "";
            accessDenied = true;

            Debug.Log("ACCESS DENIED - Incorrect user ID.");
        }
    }

    void OnGUI()
    {
        if (!loginScreenOpen && !successScreenOpen)
            return;

        float width = 440;
        float height = 300;

        Rect panel = new Rect(
            (Screen.width - width) / 2,
            (Screen.height - height) / 2,
            width,
            height
        );

        GUI.Box(panel, "CYBER FACILITY - STAFF LOGIN");

        if (successScreenOpen)
        {
            GUI.Label(
                new Rect(panel.x + 30, panel.y + 65, 380, 40),
                "LOGIN GRANTED!"
            );

            GUI.Label(
                new Rect(panel.x + 30, panel.y + 110, 380, 30),
                "USER: DR CARTER"
            );

            GUI.Label(
                new Rect(panel.x + 30, panel.y + 145, 380, 30),
                "USER ID: 2244"
            );

            GUI.Label(
                new Rect(panel.x + 30, panel.y + 180, 380, 30),
                "ACCESS LEVEL: AUTHORISED"
            );

            GUI.Label(
                new Rect(panel.x + 30, panel.y + 210, 380, 25),
                "SECURITY FILES UNLOCKED"
            );

            if (GUI.Button(
                new Rect(panel.x + 140, panel.y + 250, 160, 35),
                "CONTINUE"))
            {
                successScreenOpen = false;
            }

            return;
        }

        GUI.Label(
            new Rect(panel.x + 30, panel.y + 50, 380, 25),
            "DATE: " + terminalDay
        );

        GUI.Label(
            new Rect(panel.x + 30, panel.y + 85, 380, 25),
            "NIGHT SHIFT TERMINAL"
        );

        GUI.Label(
            new Rect(panel.x + 30, panel.y + 120, 380, 25),
            "ENTER STAFF USER ID:"
        );

        GUI.Label(
            new Rect(panel.x + 30, panel.y + 155, 380, 30),
            "USER ID: " + enteredID.PadRight(4, '_')
        );

        if (accessDenied)
        {
            GUI.Label(
                new Rect(panel.x + 30, panel.y + 185, 380, 25),
                "ACCESS DENIED - TRY AGAIN"
            );
        }

        if (GUI.Button(
            new Rect(panel.x + 30, panel.y + 220, 110, 35),
            "LOGIN"))
        {
            SubmitLogin();
        }

        if (GUI.Button(
            new Rect(panel.x + 160, panel.y + 220, 110, 35),
            "CLEAR"))
        {
            enteredID = "";
            accessDenied = false;
        }

        if (GUI.Button(
            new Rect(panel.x + 290, panel.y + 220, 110, 35),
            "CLOSE"))
        {
            loginScreenOpen = false;
            enteredID = "";
            accessDenied = false;
        }
    }
}
