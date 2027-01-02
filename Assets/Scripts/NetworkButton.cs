using System.Collections;
using UnityEngine;

public class NetworkButton : MonoBehaviour, IInteractable
{
    public NetworkPuzzle puzzle;
    public Vector3 pressOffset = new Vector3(0, 0, 0.015f);
    public float pressTime = 0.15f;

    bool pressing;

    public void Interact()
    {
        if (puzzle) puzzle.PressRestore();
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