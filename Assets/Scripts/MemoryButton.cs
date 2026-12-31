using System.Collections;
using UnityEngine;

public class MemoryButton : MonoBehaviour, IInteractable
{
    public int index;                       // 0-3
    public MemoryPuzzle puzzle;
    public Vector3 pressOffset = new Vector3(0, -0.02f, 0);
    public float pressTime = 0.12f;

    bool pressing;

    public void Interact()
    {
        if (puzzle) puzzle.Press(index);
        if (!pressing) StartCoroutine(PressAnim());
    }

    IEnumerator PressAnim()
    {
        pressing = true;
        Vector3 start = transform.localPosition;
        transform.localPosition = start + pressOffset;
        yield return new WaitForSeconds(pressTime);
        transform.localPosition = start;
        pressing = false;
    }
}
