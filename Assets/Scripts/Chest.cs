using System.Collections;
using UnityEngine;

public class Chest : MonoBehaviour
{
    public Transform lid;
    public Vector3 openRotation = new Vector3(-100, 0, 0); // tweak to match your model
    public float openTime = 1f;
    public GameObject item;   // child of the chest, starts hidden

    bool opened;

    void Start() { if (item) item.SetActive(false); }

    public void Unlock()
    {
        if (opened) return;
        opened = true;
        StartCoroutine(Open());
    }

    IEnumerator Open()
    {
        Quaternion start = lid.localRotation;
        Quaternion end = start * Quaternion.Euler(openRotation);
        for (float t = 0; t < 1; t += Time.deltaTime / openTime)
        {
            lid.localRotation = Quaternion.Slerp(start, end, t);
            yield return null;
        }
        lid.localRotation = end;
        if (item) item.SetActive(true);
    }
}