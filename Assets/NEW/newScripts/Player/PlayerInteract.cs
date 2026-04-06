using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    private Camera cam;
    [SerializeField] private float distance = 3f;
    [SerializeField] private LayerMask mask;

    private PlayerUi playerUi;
    private InputManager inputManager;

    void Start()
    {
        // Cache main camera from PlayerLook
        cam = GetComponent<PlayerLook>().cam;

        // Cache UI and input manager
        playerUi = GetComponent<PlayerUi>();
        inputManager = GetComponent<InputManager>();
    }

    void Update()
    {
        // Clear UI text each frame
        playerUi.UpdateText(string.Empty);

        // Raycast from camera forward
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * distance, Color.red);

        RaycastHit hitInfo;

        if (Physics.Raycast(ray, out hitInfo, distance, mask))
        {
            Interactable interactable = hitInfo.collider.GetComponent<Interactable>();

            if (interactable != null)
            {
                // Show prompt message on UI
                playerUi.UpdateText(interactable.promptMessage);

                // Trigger interaction when input is pressed
                if (inputManager.onFoot.Interact.triggered)
                {
                    interactable.BaseInteract();
                }
            }
        }
    }
}