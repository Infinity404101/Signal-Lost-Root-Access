using UnityEngine;

public class PlayerHolder : MonoBehaviour
{
    public static PlayerHolder Instance;

    public Transform holdPoint;
    public float moveSpeed = 12f;
    public KeyCode dropKey = KeyCode.G;

    public HoldableItem Held { get; private set; }

    void Awake() { Instance = this; }

    public void Pick(HoldableItem item)
    {
        Held = item;
        item.OnPicked();
        item.transform.SetParent(holdPoint.parent);   // the camera
        item.transform.localPosition = holdPoint.localPosition + item.holdPositionOffset;
        item.transform.localRotation = holdPoint.localRotation * Quaternion.Euler(item.holdRotationOffset);
    }

    void Update()
    {
        if (Held == null) return;

        float t = moveSpeed * Time.deltaTime;
        Held.transform.localPosition = Vector3.Lerp(Held.transform.localPosition, holdPoint.localPosition + Held.holdPositionOffset, t);
        Held.transform.localRotation = Quaternion.Slerp(Held.transform.localRotation, holdPoint.localRotation * Quaternion.Euler(Held.holdRotationOffset), t);

        if (Input.GetKeyDown(dropKey)) Drop();
    }

    void Drop()
    {
        var item = Held;
        Held = null;
        item.transform.SetParent(null);
        item.transform.position = holdPoint.position;
        item.OnDropped();
    }
}
