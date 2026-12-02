using System.Collections;
using UnityEngine;

public enum ButtonType { Colour, Submit, Reset }

public class ParrotButton : MonoBehaviour, IInteractable
{
    public ButtonType type;
    public int colourId;               // only used for Colour buttons
    public ParrotPuzzle puzzle;
    public Vector3 pressOffset = new Vector3(0, -0.05f, 0); // local space
    public float pressTime = 0.15f;

    bool pressing;

    public void Interact()
    {
        switch (type)
        {
            case ButtonType.Colour: puzzle.PressColour(colourId); break;
            case ButtonType.Submit: puzzle.Submit(); break;
            case ButtonType.Reset: puzzle.ResetInput(); break;
        }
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
