using System;
using UnityEngine;

public class EventManager : Singleton<EventManager>
{
    public event Action<Combatant, float, float> OnHealthChange;
    public event Action<Combatant, int, bool, bool> OnShowCombatDamage;
    public event Action<int> OnExpGain;
    public event Action<int, int> OnExpGainUpdateUI;
    public event Action<int> OnLevelUp;
    public event Action<string, Combatant> OnPerkAdded;
    public event Action OnKillEnemy;

    public void OnHealthCombatantChange(Combatant combatant, float currentHealth, float maxHealth)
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

    public void OnLevelUpEvent(int level)
    {
        OnLevelUp?.Invoke(level);
    }

    public void OnPerkAddedEvent(string perkName, Combatant combatant)
    {
        OnPerkAdded?.Invoke(perkName, combatant);
    }

    public void OnKillEnemyEvent()
    {
        OnKillEnemy?.Invoke();
    }
}
