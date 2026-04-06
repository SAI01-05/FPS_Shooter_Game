using UnityEngine;

public class DoorWithEnemies : MonoBehaviour
{
    // Reference to the Animator component (controls door animations)
    public Animator doorAnimator;

    [Header("Required Enemies")]
    // Assign enemies that must be destroyed before the door opens
    public GameObject[] requiredEnemies;

    // Internal state tracking
    private bool doorOpened = false; // indicates if the door has been opened
    private bool doorLocked = false; // indicates if the door is locked after player enters

    void Update()
    {
        // Skip checking if door is already opened or locked
        if (doorOpened || doorLocked) return;

        bool allDead = true;

        // Loop through all required enemies
        foreach (GameObject enemy in requiredEnemies)
        {
            // If any enemy still exists, door should not open
            if (enemy != null && enemy.activeInHierarchy)
            {
                allDead = false;
                break;
            }
        }

        // If all enemies are destroyed, open the door
        if (allDead)
        {
            OpenDoor();
        }
    }

    // Handles opening the door
    void OpenDoor()
    {
        doorOpened = true;
        doorAnimator.SetTrigger("open");
    }

    // Handles closing and locking the door
    void CloseDoor()
    {
        doorLocked = true;
        doorAnimator.SetTrigger("close");
    }

    // Triggered when player enters the door area
    private void OnTriggerEnter(Collider other)
    {
        // Only allow closing if door is open and not already locked
        if (!doorOpened || doorLocked) return;

        if (other.CompareTag("Player"))
        {
            CloseDoor();
        }
    }
}