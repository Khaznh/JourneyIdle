using UnityEngine;

public class PlayerEncounterState : State
{
    public PlayerEncounterState(Entity entity, FSM fsm) : base(entity, fsm)
    {
    }

    public override void EnterState()
    {
        base.EnterState();
        ((PlayerEntity)entity).playerCombatant.isCombat = true;
        ((PlayerEntity)entity).rb.linearVelocity = Vector2.zero;
        EventManager.Instance.OnEncounterShowUIEvent(((PlayerEntity)entity).currentEncounterType);
    }

    public override void ExitState()
    {
        base.ExitState();
        ((PlayerEntity)entity).currentEncounterType = EncounterType.None;
    }
}

public enum EncounterType
{
    None,
    Camp,
    Angel
}