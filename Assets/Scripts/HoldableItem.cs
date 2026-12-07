using UnityEngine;

public class HoldableItem : MonoBehaviour, IInteractable
{
    Rigidbody rb;
    Collider[] cols;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cols = GetComponentsInChildren<Collider>();
    }

    public void Interact()
    {
        PlayerHolder.Instance.Pick(this);
    }

    public void OnPicked()
    {
        if (rb) rb.isKinematic = true;
        foreach (var c in cols) c.enabled = false; // stops it blocking the interact ray and the player
    }

    public void OnDropped()
    {
        transform.SetParent(null);
        foreach (var c in cols) c.enabled = true;
        if (rb) rb.isKinematic = false;
    }
}
