using UnityEngine;

public class MemoryTerminal : MonoBehaviour, IInteractable
{
    public MemoryPuzzle puzzle;
    public void Interact() { if (puzzle) puzzle.StartOrReplay(); }
}
