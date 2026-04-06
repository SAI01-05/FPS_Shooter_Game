using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Time after which bullet is automatically destroyed
    public float lifeTime = 3f;

    void Start()
    {
        // Destroy bullet after a fixed time to avoid memory issues
        Destroy(gameObject, lifeTime);
    }

    // Called when bullet collides with any object
    private void OnCollisionEnter(Collision collision)
    {
        Transform hitTransform = collision.transform;

        // Check if the collided object is the player
        if (hitTransform.CompareTag("Player"))
        {
          

            // Try to get HealthController from player
            HealthController hc = hitTransform.GetComponent<HealthController>();
            if (hc != null)
            {
                // Apply damage to player
                hc.TakeDamage(10);
            }
        }

        // Destroy bullet after collision
        Destroy(gameObject);
    }
}