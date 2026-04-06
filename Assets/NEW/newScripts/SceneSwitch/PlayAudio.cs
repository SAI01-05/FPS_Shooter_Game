using UnityEngine;

public class PlayAudio : MonoBehaviour
{
    [Header("Audio Prefab")]
    public GameObject audioObj; // Prefab with AudioSource to play

    // Call this method to play audio at this object's position
    public void DropAudio()
    {
        if (audioObj != null)
        {
            // Instantiate the audio prefab at current position and rotation
            Instantiate(audioObj, transform.position, transform.rotation);
        }
    }
}