using UnityEngine;

public class Entity : MonoBehaviour
{
    public FSM fsm;

    protected virtual void Awake()
    {
        fsm = new FSM(this);
    }

    protected virtual void Update()
    {
        fsm.currentState.UpdateLogic();
    }

    protected virtual void FixedUpdate()
    {
        fsm.currentState.UpdatePhysics();
    }
}
