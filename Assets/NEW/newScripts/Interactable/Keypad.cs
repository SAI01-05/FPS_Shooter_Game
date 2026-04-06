using UnityEngine;

public class Keypad : Interactable
{
    // Reference to the door that will be controlled
    [SerializeField]
    private GameObject door;

    // Tracks current door state (open/closed)
    private bool doorOpen;

    void Start()
    {
        // No initialization needed for now
    }

    void Update()
    {
        // Not used (can be removed if not needed)
    }

    // Called when player interacts with keypad
    protected override void Interact()
    {
        // Toggle door state
        doorOpen = !doorOpen;

        // Trigger door animation
        door.GetComponent<Animator>().SetBool("isOpen", doorOpen);
    }
}