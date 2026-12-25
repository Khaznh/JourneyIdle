using System.Collections.Generic;
using UnityEngine;

public class TraitManager : Singleton<TraitManager>
{
    public TraitSO trait;

    public int attackPlus = 0;
    public int healthPlus = 0;
    public int defencePlus = 0;
    public int coinPercenIncrease = 0;
    public int expIfRest = 0;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        LoadStat();
    }

    private void OnEnable()
    {
        EventManager.Instance.OnTraitBuy += LoadStat;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnTraitBuy -= LoadStat;
    }

    private void LoadStat(Trait trait)
    {
        LoadStat();
    }

    private void LoadStat()
    {
        ResetStat();
        GetStats(trait.norTraits);
        GetStats(trait.speTraits);
    }

    private void GetStats(List<Trait> traits)
    {
        foreach (Trait t in traits)
        {
            if (!t.isUnlocked)
            {
                continue;
            }

            switch (t.statType)
            {
                case TraitIncreaseEff.Health:
                    attackPlus += t.numberChange;
                    break;
                case TraitIncreaseEff.Defence:
                    defencePlus += t.numberChange;
                    break;
                case TraitIncreaseEff.Attack:
                    attackPlus += t.numberChange;
                    break;
                case TraitIncreaseEff.CoinIncrease:
                    coinPercenIncrease += t.numberChange;
                    break;
                case TraitIncreaseEff.ExpIncrease:
                    expIfRest += t.numberChange;
                    break;
            }
        }
    }

    private void ResetStat()
    {
        attackPlus = 0; healthPlus = 0; defencePlus = 0; coinPercenIncrease = 0; expIfRest = 0;
    }
}
