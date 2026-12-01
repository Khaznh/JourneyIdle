using System;
using UnityEngine;

public class EventManager : Singleton<EventManager>
{
    public event Action<Combatant, int, int> OnHealthChange;
    public event Action<Combatant, int, bool, bool> OnShowCombatDamage;
    public event Action<int> OnExpGain;
    public event Action<int, int> OnExpGainUpdateUI;


    public void OnHealthCombatantChange(Combatant combatant, int currentHealth, int maxHealth)
    {
        OnHealthChange?.Invoke(combatant, currentHealth, maxHealth);
    }

    public void OnShowCombatInfoEvent(Combatant combatant, int damage, bool isCritical, bool isMiss)
    {
        OnShowCombatDamage?.Invoke(combatant, damage, isCritical, isMiss);
    }

    public void OnExpGainEvent(int exp)
    {
        OnExpGain?.Invoke(exp);
    }

    public void OnExpGainUpdateUIEvent(int currentExp, int expNeed)
    {
        OnExpGainUpdateUI?.Invoke(currentExp, expNeed);
    }
}
