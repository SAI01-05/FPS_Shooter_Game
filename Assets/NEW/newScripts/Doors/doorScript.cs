using UnityEngine;

public class DoorScript : MonoBehaviour
{
    // Reference to the Animator component (controls door animations)
    private Animator doorAnimator;

    void Start()
    {
        // Get Animator component attached to this GameObject
        doorAnimator = GetComponent<Animator>();
    }

    // Called when another object enters the trigger collider
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object is the player
        if (other.CompareTag("Player"))
        {
            // Trigger door open animation
            doorAnimator.SetTrigger("OPEN");
        }
    }

    // Called when another object exits the trigger collider
    private void OnTriggerExit(Collider other)
    {
        // Check if the object is the player
        if (other.CompareTag("Player"))
        {
            // Trigger door close animation
            doorAnimator.SetTrigger("CLOSE");
        }
    }
}