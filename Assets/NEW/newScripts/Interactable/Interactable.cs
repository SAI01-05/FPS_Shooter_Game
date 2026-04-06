using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    // Message shown to player (e.g., "Press E to interact")
    public string promptMessage;

    // Called externally to trigger interaction
    public void BaseInteract()
    {
        Interact();
    }

    // Method to be overridden by child classes
    protected virtual void Interact()
    {
        // Default interaction (can be overridden in derived classes)
    }
}