using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform cam;
    public float speed = 5f;
    public float sprintMultiplier = 1.6f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;
    public float mouseSensitivity = 2f;

    CharacterController cc;
    float yVelocity;
    float pitch;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Look
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(0, mx, 0);
        pitch = Mathf.Clamp(pitch - my, -85f, 85f);
        cam.localRotation = Quaternion.Euler(pitch, 0, 0);

        // Move
        Vector3 move = transform.right * Input.GetAxis("Horizontal")
                     + transform.forward * Input.GetAxis("Vertical");
        float s = Input.GetKey(KeyCode.LeftShift) ? speed * sprintMultiplier : speed;

        // Gravity and jump
        if (cc.isGrounded && yVelocity < 0) yVelocity = -2f;
        if (cc.isGrounded && Input.GetButtonDown("Jump"))
            yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        yVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move.normalized * s + Vector3.up * yVelocity;
        cc.Move(velocity * Time.deltaTime);
    }
}
