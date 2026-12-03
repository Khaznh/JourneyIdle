using UnityEngine;

public class BaseStats : MonoBehaviour
{
    [Header("Basic Stats")]
    public float health;
    public float attack;
    public float defense;

    public float attackSpeed;
    [Range(0,1)] public float evadeRate;

    [Header("Advanced Stats")]
    [Range(0, 1)] public float counterRate;

    [Range(0, 1)] public float critRate;
    [Range(2, 4)] public float critMultiplier;

    [Range(0, 1)] public float lifeSteal;

    [Header("Perk Increase %")]
    public float healthIncrease;
    public float attackIncrease;
    public float defenseIncrease;
    public float attackSpeedIncrease;
    public float evadeRateIncrease;
    public float counterRateIncrease;
    public float critRateIncrease;
    public float critMultiplierIncrease;
    public float lifeStealIncrease;

    public void ResetIncrease()
    {
        healthIncrease = 0f;
        attackIncrease = 0f;
        defenseIncrease = 0f;
        attackSpeedIncrease = 0f;
        evadeRateIncrease = 0f;
        counterRateIncrease = 0f;
        critRateIncrease = 0f;
        critMultiplierIncrease = 0f;
        lifeStealIncrease = 0f;
    }

    public float GetHealth()
    {
        return health * (1 + (healthIncrease / 100));
    }

    public float GetAttack()
    {
        return attack * (1 + (attackIncrease / 100));
    }

    public float GetDefense()
    {
        return defense * (1 + (defenseIncrease / 100));
    }

    public float GetAttackSpeed()
    {
        return attackSpeed * (1 + (attackSpeedIncrease / 100));
    }

    public float GetEvadeRate()
    {
        return evadeRate + evadeRateIncrease;
    }

    public float GetCounterRate()
    {
        return counterRate + counterRateIncrease;
    }

    public float GetCritRate()
    {
        return critRate + critRateIncrease;
    }

    public float GetCritMultiplier()
    {
        return critMultiplier + critMultiplierIncrease;
    }

    public float GetLifeSteal()
    {
        return lifeSteal + lifeStealIncrease;
    }
}

public enum StatType
{
    Health,
    Attack,
    Defense,
    AttackSpeed,
    EvadeRate,
    CounterRate,
    CritRate,
    CritMultiplier,
    LifeSteal
}