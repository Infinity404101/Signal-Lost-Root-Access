using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Drawer : MonoBehaviour, IInteractable
{
    public Vector3 openOffset = new Vector3(0, 0, -0.35f);   // local direction it slides
    public float moveTime = 0.4f;
    public bool locked = false;                              // tick for a drawer a puzzle must unlock

    public UnityEvent onOpened;
    public UnityEvent onClosed;

    public bool IsOpen { get; private set; }

    Vector3 closedPos;
    Coroutine mover;

    void Start() { closedPos = transform.localPosition; }

    public void Interact()
    {
        if (locked) { Rattle(); return; }
        if (IsOpen) Close(); else Open();
    }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;
        Slide(closedPos + openOffset);
        onOpened.Invoke();
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        Slide(closedPos);
        onClosed.Invoke();
    }

    // Hook this to a puzzle's On Solved event to unlock the drawer
    public void Unlock() { locked = false; }

    void Slide(Vector3 target)
    {
        if (mover != null) StopCoroutine(mover);
        mover = StartCoroutine(SlideRoutine(target));
    }

    IEnumerator SlideRoutine(Vector3 target)
    {
        Vector3 start = transform.localPosition;
        for (float t = 0; t < 1; t += Time.deltaTime / moveTime)
        {
            transform.localPosition = Vector3.Lerp(start, target, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
        transform.localPosition = target;
        mover = null;
    }

    void Rattle()
    {
        if (mover != null) return;
        mover = StartCoroutine(RattleRoutine());
    }

    IEnumerator RattleRoutine()
    {
        Vector3 start = transform.localPosition;
        for (float t = 0; t < 0.25f; t += Time.deltaTime)
        {
            transform.localPosition = start + new Vector3(0, 0, Mathf.Sin(t * 70f) * 0.006f);
            yield return null;
        }
        transform.localPosition = start;
        mover = null;
    }
}
