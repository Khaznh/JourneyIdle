using UnityEngine;

public class PlayerManager : Singleton<PlayerManager>
{
    public Combatant playerCombatant;

    public void OnEnable()
    {
        playerCombatant = GetComponent<Combatant>();
    }
}
