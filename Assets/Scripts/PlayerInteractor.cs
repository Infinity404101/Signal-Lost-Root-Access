using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public Camera cam;
    public float range = 3f;
    public GameObject prompt;   // optional "Press E" object

    public IInteractable CurrentTarget { get; private set; }   // NEW

    void Start()
    {
        if (prompt) prompt.SetActive(false);
    }

    void OnDisable()
    {                                          // NEW
        CurrentTarget = null;
        if (prompt) prompt.SetActive(false);
    }

    void Update()
    {
        IInteractable target = null;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out var hit, range, ~0, QueryTriggerInteraction.Ignore))
            target = hit.collider.GetComponentInParent<IInteractable>();

        CurrentTarget = target;                                 // NEW

        if (prompt) prompt.SetActive(target != null);

        if (target != null && Input.GetKeyDown(KeyCode.E))
            target.Interact();
    }
}