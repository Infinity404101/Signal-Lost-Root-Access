using UnityEngine;

public class NetworkPort : MonoBehaviour, IInteractable
{
    public int index;              // 0 = port 1, 1 = port 2, 2 = port 3
    public NetworkPuzzle puzzle;
    public Transform socket;       // where a plug ends up
    public Renderer lamp;          // indicator light

    public void Interact() { if (puzzle) puzzle.PressPort(index); }
}
