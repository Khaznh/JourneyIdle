using System;
using UnityEngine;

public class EventManager : Singleton<EventManager>
{
    public event Action<Combatant, int, int> OnHealthChange;
    public event Action<Combatant, int, bool, bool> OnShowCombatDamage;

    public void OnHealthCombatantChange(Combatant combatant, int currentHealth, int maxHealth)
    {
        OnHealthChange?.Invoke(combatant, currentHealth, maxHealth);
    }

    public void OnShowCombatInfoEvent(Combatant combatant, int damage, bool isCritical, bool isMiss)
    {
        OnShowCombatDamage?.Invoke(combatant, damage, isCritical, isMiss);
    }
}
