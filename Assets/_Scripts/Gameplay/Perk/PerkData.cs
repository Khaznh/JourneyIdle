using UnityEngine;

[CreateAssetMenu(menuName = "Game/Perk")]
public class PerkData : ScriptableObject
{
    public string displayName;
    [TextArea] public string description;
    public Sprite icon;
    public PerkRarity rarity;

    public bool isPerkIncreaseStats = true;

    [Header("Stats %")]
    public float weight = 0f;
    public StatType statType;

    public void Apply(Combatant combatant)
    {
        BaseStats baseStats = combatant.baseStats;

        switch (statType)
        {
            case StatType.Health:
                baseStats.healthIncrease += weight;
                break;
            case StatType.Attack:
                baseStats.attackIncrease += weight;
                break;
            case StatType.Defense:
                baseStats.defenseIncrease += weight;
                break;
            case StatType.AttackSpeed:
                baseStats.attackSpeedIncrease += weight;
                break;
            case StatType.EvadeRate:
                baseStats.evadeRateIncrease += weight;
                break;
            case StatType.CounterRate:
                baseStats.counterRateIncrease += weight;
                break;
            case StatType.CritRate:
                baseStats.critRateIncrease += weight;
                break;
            case StatType.CritMultiplier:
                baseStats.critMultiplierIncrease += weight;
                break;
            case StatType.LifeSteal:
                baseStats.lifeStealIncrease += weight;
                break;
        }
    }

    [Header("Effect")]
    public PerkEffect perkEffect;
}

public enum PerkRarity
{
    Common,
    Epic,
    Legendary,
    Mythic
}
