using UnityEngine;

public class PlayerHolder : MonoBehaviour
{
    public static PlayerHolder Instance;

    public Transform holdPoint;
    public Transform readPoint;
    public float moveSpeed = 12f;
    public KeyCode readKey = KeyCode.F;
    public KeyCode dropKey = KeyCode.G;

    public HoldableItem Held { get; private set; }

    void Awake() { Instance = this; }

    public void Pick(HoldableItem item)
    {
        if (Held != null) return;
        Held = item;
        item.OnPicked();
        item.transform.SetParent(holdPoint);
    }

    void Drop()
    {
        Held.OnDropped();
        Held = null;
    }

    void Update()
    {
        if (Held == null) return;

        if (Input.GetKeyDown(dropKey)) { Drop(); return; }

        Transform target = Input.GetKey(readKey) ? readPoint : holdPoint;
        float t = moveSpeed * Time.deltaTime;
        Held.transform.localPosition = Vector3.Lerp(Held.transform.localPosition, target.localPosition, t);
        Held.transform.localRotation = Quaternion.Slerp(Held.transform.localRotation, target.localRotation, t);
    }
}
