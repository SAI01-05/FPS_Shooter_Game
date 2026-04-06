using UnityEngine;

public class DestroyAudio : MonoBehaviour
{
    // Destroy this GameObject after a fixed delay
    void Start() 
    {
        // Destroy after 3 seconds
        Destroy(gameObject, 3f); 
    }
}