using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public Camera cam;
    public float range = 3f;
    public GameObject prompt;   // the InteractPrompt object

    void Start()
    {
        if (prompt) prompt.SetActive(false);
    }

    void Update()
    {
        IInteractable target = null;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out var hit, range, ~0, QueryTriggerInteraction.Ignore))
            target = hit.collider.GetComponentInParent<IInteractable>();

        if (prompt) prompt.SetActive(target != null);

        if (target != null && Input.GetKeyDown(KeyCode.E))
            target.Interact();
    }
}
