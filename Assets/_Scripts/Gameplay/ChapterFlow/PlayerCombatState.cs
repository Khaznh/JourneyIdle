using UnityEngine;

public class PlayerCombatState : State
{
    public PlayerCombatState(Entity entity, FSM fsm) : base(entity, fsm)
    {
    }

    public override void EnterState()
    {
        base.EnterState();
        ((PlayerEntity)entity).playerCombatant.isCombat = true;
        ((PlayerEntity)entity).rb.linearVelocity = Vector2.zero;
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (((PlayerEntity)entity).playerCombatant.enemy == null)
        {
            fsm.ChangeState(((PlayerEntity)entity).movingState);
        }
    }

    public override void ExitState()
    {
        base.ExitState();
        ((PlayerEntity)entity).playerCombatant.isCombat = false;
    }
}
