using System.Collections;
using UnityEngine;

public class NetworkCable : MonoBehaviour, IInteractable
{
    public int index;                    // 0 = A, 1 = B, 2 = C
    public NetworkPuzzle puzzle;
    public Transform anchor;             // where the cable leaves the wall
    public Renderer plugRenderer;
    public Color colour = Color.white;
    public float sag = 0.1f;
    public float moveTime = 0.35f;

    Vector3 homePos;
    Quaternion homeRot;
    LineRenderer line;
    Coroutine mover;
    const int Points = 18;

    void Start()
    {
        homePos = transform.localPosition;
        homeRot = transform.localRotation;

        var wire = new GameObject("Wire" + index);
        wire.transform.SetParent(transform.parent, false);
        line = wire.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = Points;
        line.startWidth = line.endWidth = 0.028f;
        line.numCapVertices = 4;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.sharedMaterial = plugRenderer.material;    // same instance, so it glows with the plug

        SetSelected(false);
    }

    public void Interact() { if (puzzle) puzzle.SelectCable(index); }

    void LateUpdate()
    {
        if (!anchor || line == null) return;

        Vector3 a = anchor.position;
        Vector3 b = transform.position + Vector3.up * 0.04f;
        Vector3 control = (a + b) * 0.5f + Vector3.down * sag * 2f;

        for (int i = 0; i < Points; i++)
        {
            float t = i / (float)(Points - 1);
            line.SetPosition(i, (1 - t) * (1 - t) * a + 2 * (1 - t) * t * control + t * t * b);
        }
    }

    public void SetSelected(bool on)
    {
        var m = plugRenderer.material;
        if (m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", on ? colour * 1.6f : Color.black);
        }
    }

    public void MoveTo(Transform socket)
    {
        Move(transform.parent.InverseTransformPoint(socket.position), homeRot);
    }

    public void ReturnHome() { Move(homePos, homeRot); }

    void Move(Vector3 localPos, Quaternion localRot)
    {
        if (mover != null) StopCoroutine(mover);
        mover = StartCoroutine(MoveRoutine(localPos, localRot));
    }

    IEnumerator MoveRoutine(Vector3 p1, Quaternion r1)
    {
        Vector3 p0 = transform.localPosition;
        Quaternion r0 = transform.localRotation;
        for (float t = 0; t < 1; t += Time.deltaTime / moveTime)
        {
            float k = Mathf.SmoothStep(0, 1, t);
            transform.localPosition = Vector3.Lerp(p0, p1, k);
            transform.localRotation = Quaternion.Slerp(r0, r1, k);
            yield return null;
        }
        transform.localPosition = p1;
        transform.localRotation = r1;
        mover = null;
    }
}
