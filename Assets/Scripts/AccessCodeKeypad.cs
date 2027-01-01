
using System.Collections;
using UnityEngine;

public class AccessCodeKeypad : MonoBehaviour, IInteractable
{
    [Header("Access Code")]
    public string correctCode = "0347";
    public GameObject door;

    [Header("Door Animation")]
    public Vector3 doorOpenOffset = new Vector3(0, 3, 0);
    public float doorOpenDuration = 1.5f;

    [Header("Audio")]
    public AudioClip incorrectSound;
    public AudioClip correctSound;

    private string enteredCode = "";
    private bool panelOpen = false;
    private bool unlocked = false;
    private AudioSource audioSource;

    public void Interact()
    {
        if (!unlocked)
        {
            panelOpen = true;
            enteredCode = "";
        }
    }

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (!panelOpen) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            panelOpen = false;
            enteredCode = "";
            return;
        }


        for (int i = 0; i <= 9; i++)
        {
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0 + i)) ||
                Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad0 + i)))
            {
                if (enteredCode.Length < 4)
                    enteredCode += i.ToString();
            }
        }

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            if (enteredCode.Length > 0)
                enteredCode = enteredCode.Substring(0, enteredCode.Length - 1);
        }

        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            SubmitCode();
        }
    }

    void SubmitCode()
    {
        if (enteredCode == correctCode)
        {
            unlocked = true;
            panelOpen = false;

            if (correctSound != null)
                audioSource.PlayOneShot(correctSound);

            if (door != null)
                StartCoroutine(OpenDoor());
            else
                Debug.LogWarning("No door has been assigned to the Access Code Keypad.");
        }
        else
        {
            if (incorrectSound != null)
                audioSource.PlayOneShot(incorrectSound);

            enteredCode = "";
            Debug.Log("Incorrect access code. Try again.");
        }
    }

    IEnumerator OpenDoor()
    {
        Vector3 startPosition = door.transform.localPosition;
        Vector3 targetPosition = startPosition + doorOpenOffset;

        float elapsed = 0f;

        while (elapsed < doorOpenDuration)
        {
            elapsed += Time.deltaTime;

            door.transform.localPosition = Vector3.Lerp(
                startPosition,
                targetPosition,
                elapsed / doorOpenDuration
            );

            yield return null;
        }

        door.transform.localPosition = targetPosition;
    }

    void OnGUI()
    {
        if (!panelOpen) return;

        float width = 360;
        float height = 240;

        Rect panel = new Rect(
            (Screen.width - width) / 2,
            (Screen.height - height) / 2,
            width,
            height
        );

        GUI.Box(panel, "SECURITY ACCESS");

        GUI.Label(
            new Rect(panel.x + 25, panel.y + 45, 310, 30),
            "ENTER TIME OF BREACH"
        );

        GUI.Label(
            new Rect(panel.x + 25, panel.y + 85, 310, 35),
            "CODE: " + enteredCode.PadRight(4, '_')
        );

        if (GUI.Button(
            new Rect(panel.x + 25, panel.y + 145, 95, 35),
            "SUBMIT"))
        {
            SubmitCode();
        }

        if (GUI.Button(
            new Rect(panel.x + 135, panel.y + 145, 95, 35),
            "CLEAR"))
        {
            enteredCode = "";
        }

        if (GUI.Button(
            new Rect(panel.x + 245, panel.y + 145, 90, 35),
            "CLOSE"))
        {
            panelOpen = false;
            enteredCode = "";
        }

        GUI.Label(
            new Rect(panel.x + 25, panel.y + 190, 310, 25),
            "Press ENTER to submit | ESC to close"
        );
    }
}
