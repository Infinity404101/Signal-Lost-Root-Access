using UnityEngine;
using UnityEngine.Events;

public class HoldableItem : MonoBehaviour, IInteractable
{
    public GameObject codeText;   // the "SIGNAL" text (leave empty for the detector)

    [Header("Hold offset")]                 
    public Vector3 holdPositionOffset;      
    public Vector3 holdRotationOffset;       

    Rigidbody rb;
    Collider[] cols;

    public UnityEvent onPickedUp;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cols = GetComponentsInChildren<Collider>();
        if (codeText) codeText.SetActive(false);
    }

    void Start()
    {
        if (rb) rb.isKinematic = true;   // stays still in the chest
    }

    public void Interact()
    {
        if (PlayerHolder.Instance.Held == null)
            PlayerHolder.Instance.Pick(this);
    }

    public void OnPicked()
    {
        if (rb) rb.isKinematic = true;
        foreach (var c in cols) c.enabled = false;
        onPickedUp.Invoke();
    }

    public void OnDropped()
    {
        foreach (var c in cols) c.enabled = true;
        if (rb) rb.isKinematic = false;
        if (codeText) codeText.SetActive(false);
    }

    public void SetInspecting(bool inspecting)
    {
        if (codeText) codeText.SetActive(inspecting);
    }
}