using UnityEngine;

public class PlayerEntity : Entity
{
    public Combatant playerCombatant;

    public PlayerMovingState movingState;
    public PlayerCombatState combatState;
    public PlayerSumaryState sumaryState;

    public Rigidbody2D rb;

    public float moveSpeed = 2f;

    protected override void Awake()
    {
        base.Awake();
        playerCombatant = GetComponent<Combatant>();
        rb = GetComponent<Rigidbody2D>();

        movingState = new PlayerMovingState(this, fsm);
        combatState = new PlayerCombatState(this, fsm);
        sumaryState = new PlayerSumaryState(this, fsm);

        fsm.InitState(movingState);
    }

    private void OnEnable()
    {
        EventManager.Instance.OnSumary += WinGame;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnSumary -= WinGame;
    }

    private void WinGame()
    {
        fsm.ChangeState(sumaryState);
    }
}
