using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Perk Effects/OnHealKill")]
public class OnKillHeal : PerkEffect
{
    public float healRate = 0.1f;
    public float healAmount = 0.1f;
    private Combatant combatant;

    public override void Apply(Combatant combatant)
    {
        base.Apply(combatant);
        this.combatant = combatant;
        EventManager.Instance.OnKillEnemy += OnKillEnemy;
    }

    public override void Clear(Combatant combatant)
    {
        base.Clear(combatant);
        this.combatant = null;
        EventManager.Instance.OnKillEnemy -= OnKillEnemy;
    }

    private void OnKillEnemy()
    {
        float dice = UnityEngine.Random.Range(0f, 1f);

        if (dice <= healRate)
        {
            int healValue = Mathf.CeilToInt(combatant.maxHealth * healAmount);
            combatant.currentHealth = Mathf.Min(combatant.currentHealth + healValue * combatant.baseStats.GetHealth(), combatant.maxHealth);
            EventManager.Instance.OnHealthCombatantChange(combatant, combatant.currentHealth, combatant.maxHealth);
        }
    }
}
