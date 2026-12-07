using UnityEngine;

public class PlayerManager : Singleton<PlayerManager>
{
    public Combatant playerCombatant;
    public PlayerEntity playerEntity;

    public void OnEnable()
    {
        playerCombatant = GetComponent<Combatant>();
        playerEntity = GetComponent<PlayerEntity>();
    }
}
