using UnityEngine;

public class State
{
    protected FSM fsm;
    protected Entity entity;

    private float timer;

    public State(Entity entity,FSM fsm)
    {
        this.entity = entity;
        this.fsm = fsm;
    }

    public virtual void EnterState()
    {
        timer = Time.time;
    }

    public virtual void UpdateLogic()
    {

    }

    public virtual void UpdatePhysics()
    {

    }

    public virtual void ExitState()
    {

    }

    public virtual float GetTimeInState()
    {
        return Time.time - timer;
    }
}
