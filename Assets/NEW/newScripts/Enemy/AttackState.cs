using UnityEngine;

public class AttackState : BaseState
{
    // Timer for random movement
    private float moveTimer;

    // Timer to track how long player is not visible
    private float losePlayerTimer;

    // Timer to control shooting rate
    private float shotTime;

    // Cached bullet prefab (loaded once)
    private GameObject bulletPrefab;

    public override void Enter()
    {
        // Load bullet prefab from Resources folder (only once when state starts)
        bulletPrefab = Resources.Load<GameObject>("prefab/Bullet");
    }

    public override void Exit()
    {
        // No cleanup needed
    }

    public override void Perform()
    {
        // If enemy can see the player
        if (enemy.CanSeePlayer())
        {
            // Reset lose timer
            losePlayerTimer = 0f;

            // Increase timers
            moveTimer += Time.deltaTime;
            shotTime += Time.deltaTime;

            // Rotate enemy towards player
            enemy.transform.LookAt(enemy.Player.transform);

            // Shoot based on fire rate
            if (shotTime > enemy.fireRate)
            {
                Shoot();
            }

            // Move randomly after fixed time
            if (moveTimer >= 4f)
            {
                Vector3 newPos = enemy.transform.position + Random.insideUnitSphere * 5f;
                newPos.y = enemy.transform.position.y;

                enemy.Agent.SetDestination(newPos);
                moveTimer = 0f;
            }
        }
        else
        {
            // Player not visible, increase timer
            losePlayerTimer += Time.deltaTime;

            // If player lost for some time, go back to patrol
            if (losePlayerTimer > 5f)
            {
                stateMachine.ChangeState(new PatrolState());
            }
        }
    }

    // Handles shooting logic
    public void Shoot()
    {
        // Double check if player is still visible
        if (!enemy.CanSeePlayer()) return;

        // Ensure prefab is loaded
        if (bulletPrefab == null) return;

        Transform gunbarrel = enemy.gunBarrel;

        // Instantiate bullet at gun barrel position
        GameObject bullet = GameObject.Instantiate(
            bulletPrefab,
            gunbarrel.position,
            gunbarrel.rotation
        );

        // Calculate direction towards player
        Vector3 dir = (enemy.Player.transform.position - gunbarrel.position).normalized;

        // Apply velocity to bullet
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity =
                Quaternion.AngleAxis(Random.Range(-3f, 3f), Vector3.up) * dir * 60f;
        }

        // Play shooting sound
        if (enemy.audioSource != null && enemy.shootSound != null)
        {
            enemy.audioSource.PlayOneShot(enemy.shootSound);
        }

        // Reset shoot timer
        shotTime = 0f;
    }
}