public abstract class BaseState
{
    // Reference to the Enemy using this state
    public Enemy enemy;

    // Reference to the StateMachine controlling state transitions
    public StateMachine stateMachine;

    // Called once when the state is entered
    public abstract void Enter();

    // Called every frame while the state is active
    public abstract void Perform();

    // Called once when the state is exited
    public abstract void Exit();
}