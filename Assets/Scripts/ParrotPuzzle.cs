using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ParrotPuzzle : MonoBehaviour
{
    [Tooltip("Colour IDs in the correct order, e.g. 0=Red 1=Green 2=Yellow 3=Blue")]
    public int[] correctSequence = { 0, 1, 2, 3 };
    public Chest chest;
    public bool clearOnWrongSubmit = true;

    public UnityEvent onCorrect;
    public UnityEvent onWrong;

    readonly List<int> input = new();
    bool solved;

    public void PressColour(int id)
    {
        if (solved || input.Count >= correctSequence.Length) return;
        input.Add(id);
        Debug.Log("Input: " + string.Join(",", input));
    }

    public void Submit()
    {
        if (solved) return;

        bool correct = input.Count == correctSequence.Length;
        for (int i = 0; correct && i < correctSequence.Length; i++)
            if (input[i] != correctSequence[i]) correct = false;

        if (correct)
        {
            solved = true;
            onCorrect.Invoke();
            chest.Unlock();
        }
        else
        {
            onWrong.Invoke();
            if (clearOnWrongSubmit) input.Clear();
        }
    }

    public void ResetInput()
    {
        if (solved) return;
        input.Clear();
    }
}