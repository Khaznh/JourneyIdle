using UnityEngine;

public class PlayerMovingState : State
{
    public PlayerMovingState(Entity entity, FSM fsm) : base(entity, fsm)
    {
    }

    public override void EnterState()
    {
        base.EnterState();

        ((PlayerEntity)entity).playerCombatant.isCombat = false;
        ((PlayerEntity)entity).playerCombatant.combatantAnimator.Play("Walk");
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (((PlayerEntity)entity).playerCombatant.enemy != null)
        {
            fsm.ChangeState(((PlayerEntity)entity).combatState);
        }
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();

        Vector2 moveVector = Vector2.right * Time.fixedDeltaTime * ((PlayerEntity)entity).moveSpeed;

        ((PlayerEntity)entity).rb.linearVelocity = moveVector;
    }
}
