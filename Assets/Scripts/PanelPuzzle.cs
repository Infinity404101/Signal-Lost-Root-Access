using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PanelPuzzle : MonoBehaviour, IInteractable
{
    [Header("Scene references")]
    public GameObject player;
    public Camera cam;
    public Transform focusPoint;          // empty object in front of the panel, facing it
    public Transform door;                // the warning-sign door (pivot at the hinge)
    public Vector3 doorOpenRotation = new Vector3(0, -110, 0);
    public float doorOpenTime = 0.8f;

    [Header("Puzzle")]
    public PanelSwitch[] switches;        // 0 Generator, 1 Main Power, 2 Cooling, 3 Server Rack
    public int[] correctOrder = { 0, 1, 2, 3 };   // indices into the array above
    public Renderer masterLamp;          // big status light on the panel
    public KeyCode exitKey = KeyCode.Q;
    public float moveTime = 0.7f;
    public float resetDelay = 1f;

    public UnityEvent onSolved;

    bool focused, accepting, locked, solved, doorOpen;
    int progress;
    Vector3 camLocalPos;
    Quaternion camLocalRot;

    void Start()
    {
        PanelSwitch.SetLamp(masterLamp, PanelSwitch.OffColour, 0f);
    }

    public void Interact()
    {
        if (focused || solved) return;
        StartCoroutine(EnterFocus());
    }

    // ---------- Focus in / out ----------
    IEnumerator EnterFocus()
    {
        focused = true;
        accepting = false;
        camLocalPos = cam.transform.localPosition;
        camLocalRot = cam.transform.localRotation;
        SetPlayerControl(false);

        yield return MoveCamera(focusPoint.position, focusPoint.rotation);

        if (!doorOpen)
        {
            doorOpen = true;
            yield return OpenDoor();
        }
        accepting = true;
    }

    IEnumerator ExitFocus()
    {
        accepting = false;
        Transform parent = cam.transform.parent;
        yield return MoveCamera(parent.TransformPoint(camLocalPos), parent.rotation * camLocalRot);
        cam.transform.localPosition = camLocalPos;
        cam.transform.localRotation = camLocalRot;
        SetPlayerControl(true);
        focused = false;
    }

    void SetPlayerControl(bool on)
    {
        var pc = player.GetComponent<PlayerController>();
        if (pc) pc.enabled = on;

        var pi = player.GetComponent<PlayerInteractor>();
        if (pi)
        {
            pi.enabled = on;
            if (!on && pi.prompt) pi.prompt.SetActive(false);
        }

        var ph = player.GetComponent<PlayerHolder>();
        if (ph)
        {
            ph.enabled = on;
            if (ph.Held) foreach (var r in ph.Held.GetComponentsInChildren<Renderer>()) r.enabled = on;
        }

        Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !on;
    }

    IEnumerator MoveCamera(Vector3 pos, Quaternion rot)
    {
        Vector3 p0 = cam.transform.position;
        Quaternion r0 = cam.transform.rotation;
        for (float t = 0; t < 1; t += Time.deltaTime / moveTime)
        {
            float k = Mathf.SmoothStep(0, 1, t);
            cam.transform.SetPositionAndRotation(Vector3.Lerp(p0, pos, k), Quaternion.Slerp(r0, rot, k));
            yield return null;
        }
        cam.transform.SetPositionAndRotation(pos, rot);
    }

    IEnumerator OpenDoor()
    {
        if (!door) yield break;
        Quaternion a = door.localRotation;
        Quaternion b = a * Quaternion.Euler(doorOpenRotation);
        for (float t = 0; t < 1; t += Time.deltaTime / doorOpenTime)
        {
            door.localRotation = Quaternion.Slerp(a, b, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
        door.localRotation = b;
    }

    // ---------- Mouse clicks ----------
    void Update()
    {
        if (!focused || !accepting || locked) return;

        if (Input.GetKeyDown(exitKey))
        {
            StartCoroutine(ExitFocus());
            return;
        }

        if (!Input.GetMouseButtonDown(0)) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out var hit, 5f, ~0, QueryTriggerInteraction.Ignore))
        {
            var sw = hit.collider.GetComponentInParent<PanelSwitch>();
            if (sw) Press(sw);
        }
    }

    void Press(PanelSwitch sw)
    {
        if (sw.IsOn) return;

        PanelSwitch expected = switches[correctOrder[progress]];
        if (sw == expected)
        {
            sw.TurnOn();
            progress++;
            if (progress >= correctOrder.Length) StartCoroutine(Solve());
        }
        else
        {
            StartCoroutine(Fail(sw));
        }
    }

    IEnumerator Fail(PanelSwitch wrong)
    {
        locked = true;
        wrong.ShowWrong();
        PanelSwitch.SetLamp(masterLamp, PanelSwitch.WrongColour, 3f);

        yield return new WaitForSeconds(resetDelay);

        foreach (var s in switches) s.TurnOff();        // all switches back to off
        PanelSwitch.SetLamp(masterLamp, PanelSwitch.OffColour, 0f);
        progress = 0;
        locked = false;
    }

    IEnumerator Solve()
    {
        locked = true;
        solved = true;
        PanelSwitch.SetLamp(masterLamp, PanelSwitch.OnColour, 3f);
        onSolved.Invoke();                              // unlock a door, turn on lights, etc.

        yield return new WaitForSeconds(1.2f);
        yield return ExitFocus();
    }
}
