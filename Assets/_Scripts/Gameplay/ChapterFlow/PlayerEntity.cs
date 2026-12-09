using UnityEngine;

public class PlayerEntity : Entity
{
    public Combatant playerCombatant;

    public PlayerMovingState movingState;
    public PlayerCombatState combatState;
    public PlayerEncounterState encounterState;
    public PlayerSumaryState sumaryState;

    public Rigidbody2D rb;

    public EncounterType currentEncounterType;
    public float moveSpeed = 2f;

    protected override void Awake()
    {
        base.Awake();
        playerCombatant = GetComponent<Combatant>();
        rb = GetComponent<Rigidbody2D>();

        movingState = new PlayerMovingState(this, fsm);
        combatState = new PlayerCombatState(this, fsm);
        encounterState = new PlayerEncounterState(this, fsm);
        sumaryState = new PlayerSumaryState(this, fsm);

        fsm.InitState(movingState);
    }

    private void OnEnable()
    {
        EventManager.Instance.OnSumary += WinGame;
        EventManager.Instance.OnEncounterTrigger += EncounterTrigger;
        EventManager.Instance.OnEncounterEnd += EncounterEnd;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnSumary -= WinGame;
        EventManager.Instance.OnEncounterTrigger -= EncounterTrigger;
        EventManager.Instance.OnEncounterEnd -= EncounterEnd;
    }

    private void EncounterTrigger(EncounterType encounterType)
    {
        currentEncounterType = encounterType;

        fsm.ChangeState(encounterState);
    }

    private void EncounterEnd()
    {
        fsm.ChangeState(movingState);
    }

    private void WinGame()
    {
        fsm.ChangeState(sumaryState);
    }
}
