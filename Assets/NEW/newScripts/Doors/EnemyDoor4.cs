using UnityEngine;

public class EnemyDoor4 : MonoBehaviour
{
    // Reference to door Animator for open/close animations
    public Animator doorAnimator;

    [Header("Required Enemies")]
    // Assign enemies that must be destroyed before door opens
    public GameObject[] requiredEnemies;

    // Internal state flags
    private bool doorOpened = false; // checks if door is already opened
    private bool doorLocked = false; // checks if door is locked after player enters

    void Update()
    {
        // Skip checking if door is already opened or locked
        if (doorOpened || doorLocked) return;

        bool allDead = true;

        // Check each enemy in the list
        foreach (GameObject enemy in requiredEnemies)
        {
            // If any enemy is still present, door should not open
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

    // Handles door opening
    void OpenDoor()
    {
        doorOpened = true;
        doorAnimator.SetTrigger("isOpen");
    }

    // Handles door closing/locking
    void CloseDoor()
    {
        doorLocked = true;
        doorAnimator.SetTrigger("isClosed");
    }

    // When player enters trigger, lock the door
    private void OnTriggerEnter(Collider other)
    {
        // Only allow locking if door is already open and not locked
        if (!doorOpened || doorLocked) return;

        if (other.CompareTag("Player"))
        {
            CloseDoor();
        }
    }
}