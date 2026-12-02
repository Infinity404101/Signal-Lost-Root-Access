using UnityEngine;

public class ParrotCircle : MonoBehaviour
{
    public Transform center;          // what they circle around
    public float radius = 5f;
    public float speed = 40f;         // degrees per second
    public float startAngle = 0f;     // different for each parrot
    public float height = 3f;         // height above the center
    public float bobAmount = 0.4f;    // gentle up/down flapping motion
    public float bobSpeed = 2f;
    public bool clockwise = true;
    public float turnSmoothing = 8f;

    float angle;

    void Start()
    {
        angle = startAngle;
    }

    void Update()
    {
        angle += (clockwise ? -1f : 1f) * speed * Time.deltaTime;
        float rad = angle * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(Mathf.Cos(rad), 0, Mathf.Sin(rad)) * radius;
        float y = height + Mathf.Sin(Time.time * bobSpeed + startAngle) * bobAmount;
        Vector3 newPos = center.position + offset + Vector3.up * y;

        // Face the direction of travel
        Vector3 dir = newPos - transform.position;
        transform.position = newPos;
        if (dir.sqrMagnitude > 0.00001f)
        {
            Quaternion look = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSmoothing * Time.deltaTime);
        }
    }
}