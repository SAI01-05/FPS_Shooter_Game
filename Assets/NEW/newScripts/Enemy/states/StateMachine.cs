using UnityEngine;

public class StateMachine : MonoBehaviour
{
    // Currently active state
    public BaseState activeState;

    // Called from Enemy script to start the state machine
    public void Initialise()
    {
        // Set initial state to Patrol
        ChangeState(new PatrolState());
    }

    void Update()
    {
        // Run the active state's logic every frame
        if (activeState != null)
        {
            activeState.Perform();
        }
    }

    // Handles switching between states
    public void ChangeState(BaseState newState)
    {
        // Exit current state if it exists
        if (activeState != null)
        {
            activeState.Exit();
        }

        // Assign new state
        activeState = newState;

        // Setup and enter new state
        if (activeState != null)
        {
            activeState.stateMachine = this;              // give reference to this state machine
            activeState.enemy = GetComponent<Enemy>();    // give reference to enemy
            activeState.Enter();                          // call enter logic
        }
    }
}