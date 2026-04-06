using UnityEngine;

public class PatrolState : BaseState
{
    // Index of the current waypoint
    public int waypointIndex;

    // Timer used to wait before moving to next waypoint
    public float waitTimer;

    // Called when state starts
    public override void Enter()
    {
        // You can optionally set initial destination here
        // enemy.Agent.SetDestination(enemy.path.waypoints[waypointIndex].position);
    }

    // Called every frame while this state is active
    public override void Perform()
    {
        // Handle patrol movement
        PatrolCycle();

        // Check if enemy can see the player
        if (enemy.CanSeePlayer())
        {
            // Switch to attack state
            stateMachine.ChangeState(new AttackState());
        }
    }

    // Called when state ends
    public override void Exit()
    {
        // No cleanup needed for now
    }

    // Controls movement between waypoints
    public void PatrolCycle()
    {
        // Check if agent reached current waypoint
        if (enemy.Agent.remainingDistance < 0.2f)
        {
            // Increase wait time
            waitTimer += Time.deltaTime;

            // After waiting for 3 seconds, move to next waypoint
            if (waitTimer > 3f)
            {
                // Move to next waypoint or loop back to start
                if (waypointIndex < enemy.path.waypoints.Count - 1)
                {
                    waypointIndex++;
                }
                else
                {
                    waypointIndex = 0;
                }

                // Set next destination
                enemy.Agent.SetDestination(enemy.path.waypoints[waypointIndex].position);

                // Reset timer
                waitTimer = 0f;
            }
        }
    }
}