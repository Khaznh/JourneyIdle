using UnityEngine;

public class FSM
{
    private Entity entity;
    public State currentState;

    public FSM(Entity entity)
    {
        this.entity = entity;
    }

    public void InitState(State state)
    {
        currentState = state;
        currentState.EnterState();
    }

    public void ChangeState(State newState)
    {
        currentState.ExitState();
        currentState = newState;
        currentState.EnterState();
    }
}
