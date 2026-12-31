using System.Collections;
using UnityEngine;

public class NotebookReader : MonoBehaviour, IInteractable
{
    public GameObject player;            // leave empty to auto-find
    public Camera cam;                   // leave empty to use Main Camera
    public float viewDistance = 0.32f;   // smaller = closer
    public float minDistance = 0.2f;
    public float maxDistance = 0.5f;
    public float moveTime = 0.6f;

    bool reading, accepting;
    float distance;
    Vector3 camLocalPos;
    Quaternion camLocalRot;

    void Start()
    {
        if (!cam) cam = Camera.main;
        if (!player)
        {
            var pc = FindAnyObjectByType<PlayerController>();
            if (pc) player = pc.gameObject;
        }
        distance = viewDistance;
    }

    public void Interact()
    {
        if (reading) return;
        StartCoroutine(Enter());
    }

    Vector3 ViewPos() { return transform.position + transform.up * distance; }
    // Camera looks straight down, with the top of the page at the top of the screen
    Quaternion ViewRot() { return Quaternion.LookRotation(-transform.up, transform.forward); }

    IEnumerator Enter()
    {
        reading = true;
        accepting = false;
        camLocalPos = cam.transform.localPosition;
        camLocalRot = cam.transform.localRotation;
        SetControl(false);

        yield return Move(ViewPos(), ViewRot());
        accepting = true;
    }

    IEnumerator Exit()
    {
        accepting = false;
        Transform parent = cam.transform.parent;
        yield return Move(parent.TransformPoint(camLocalPos), parent.rotation * camLocalRot);
        cam.transform.localPosition = camLocalPos;
        cam.transform.localRotation = camLocalRot;
        SetControl(true);
        reading = false;
    }

    void Update()
    {
        if (!reading || !accepting) return;

        if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape))
        {
            StartCoroutine(Exit());
            return;
        }

        // Mouse wheel to zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            distance = Mathf.Clamp(distance - scroll * 0.5f, minDistance, maxDistance);
            cam.transform.position = ViewPos();
        }
    }

    IEnumerator Move(Vector3 pos, Quaternion rot)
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

    void SetControl(bool on)
    {
        if (!player) return;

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
            if (ph.Held)
                foreach (var r in ph.Held.GetComponentsInChildren<Renderer>()) r.enabled = on;   // hide held item
        }
    }
}