using UnityEngine;

public class PlayerManager : Singleton<PlayerManager>
{
    public Combatant playerCombatant;
    public PlayerEntity playerEntity;
    public BaseStats playerStats;

    protected override void Awake()
    {
        base.Awake();

        playerCombatant = GetComponent<Combatant>();
        playerEntity = GetComponent<PlayerEntity>();
        playerStats = GetComponent<BaseStats>();
    }
}
