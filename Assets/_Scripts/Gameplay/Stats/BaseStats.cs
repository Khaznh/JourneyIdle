using UnityEngine;

public class BaseStats : MonoBehaviour
{
    [Header("Basic Stats")]
    public float health;
    public float attack;
    public float defense;

    public float attackSpeed;
    [Range(0, 1)] public float evadeRate;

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

    [Header("Encounter %")]
    public float bonusAttackIncrease;
    public float bonesHealthIncrease;
    public float bonusAttackSpeedIncrease;
    public float bonusCritMultiplier;
    public float bonusCritRate;

    [Header("Equipment")]
    public int equipmentHealthIncrease;
    public int equipmentAttackIncrease;
    public int equipmentDefenceIncrease;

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

    public void ResetEquipmentStat()
    {
        equipmentAttackIncrease = 0; 
        equipmentDefenceIncrease = 0; 
        equipmentHealthIncrease = 0;
    }

    public float GetHealth()
    {
        return health * (1 + ((healthIncrease) / 100)) + equipmentHealthIncrease + TraitManager.Instance.healthPlus;
    }

    public float GetAttack()
    {
        return attack * (1 + ((attackIncrease + bonusAttackIncrease) / 100)) + equipmentAttackIncrease + TraitManager.Instance.attackPlus;
    }

    public float GetDefense()
    {
        return defense * (1 + (defenseIncrease / 100)) + equipmentDefenceIncrease + TraitManager.Instance.defencePlus;
    }

    public float GetAttackSpeed()
    {
        return attackSpeed * (1 + ((attackSpeedIncrease + bonusAttackSpeedIncrease)/ 100));
    }

    public float GetEvadeRate()
    {
        return evadeRate * 100 + evadeRateIncrease;
    }

    public float GetCounterRate()
    {
        return counterRate * 100 + counterRateIncrease;
    }

    public float GetCritRate()
    {
        return critRate * 100 + critRateIncrease + bonusCritRate;
    }

    public float GetCritMultiplier()
    {
        return critMultiplier * 100 + critMultiplierIncrease + bonusCritMultiplier;
    }

    public float GetLifeSteal()
    {
        return lifeSteal * 100 + lifeStealIncrease;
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