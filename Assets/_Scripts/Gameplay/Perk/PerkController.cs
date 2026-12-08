using System.Collections.Generic;
using UnityEngine;

public class PerkController : Singleton<PerkController>
{
    [SerializeField] private List<PerkData> perkPool = new();

    [SerializeField] private List<(Combatant Combatant, PerkData PerkData)> currentPerk = new();

    private void OnEnable()
    {
        EventManager.Instance.OnLevelUp += Choose3Perk;
        EventManager.Instance.OnChoosePerk += AddPerk;
    }

    private void OnDisable()
    {
        foreach (var perk in currentPerk)
        {
            ResetPerk(perk.Combatant);
        }

        EventManager.Instance.OnLevelUp -= Choose3Perk;
        EventManager.Instance.OnChoosePerk -= AddPerk;
    }

    public void ApplyPerk(Combatant combatant)
    {
        ResetPerk(combatant);

        foreach (var perk in currentPerk)
        {
            if (perk.Combatant != combatant)
            {
                continue;
            }

            if (perk.PerkData.isPerkIncreaseStats)
            {
                perk.PerkData.Apply(combatant);
            }
            else
            {
                perk.PerkData.perkEffect.Apply(combatant);
            }
        }
    }

    public void AddPerk(string perkName, Combatant combatant)
    {
        foreach (var perkD in perkPool)
        {
            if (perkD.displayName == perkName)
            {
                currentPerk.Add((combatant, perkD));
                break;
            }
        }

        ApplyPerk(combatant);
        combatant.UpdateHealthAfterPerk();

        EventManager.Instance.OnPerkAddedEvent(perkName, combatant);
    }

    //Need to change to only include 1 perk that increase stats and 2 perk that is not increase stats 4/12
    private void Choose3Perk(int level)
    {
        int rarity = Mathf.Min(level - 2, RarityPattern.Length - 1);
        PerkRarity perkRarity = RarityPattern[rarity];

        List<PerkData> result = new();
        List<PerkData> perkList = new();
        foreach (var perk in perkPool)
        {
            if (perk.rarity == perkRarity)
            {
                perkList.Add(perk);
            }
        }

        for (int i = 0; i < 3; i++)
        {
            int index = Random.Range(0, perkList.Count);

            result.Add(perkList[index]);
            perkList.RemoveAt(index);
        }

        Debug.Log($"Choose 3 Perk: {result[0].displayName}, {result[1].displayName}, {result[2].displayName}");
        EventManager.Instance.OnChoose3PerkEvent(result);
    }

    private PerkRarity[] RarityPattern = new PerkRarity[]
    {
        PerkRarity.Common,
        PerkRarity.Legendary,
        PerkRarity.Mythic,
        PerkRarity.Common,
        PerkRarity.Common,
        PerkRarity.Mythic,
        PerkRarity.Legendary,
    };

    private void ResetPerk(Combatant combatant)
    {
        combatant.baseStats.ResetIncrease();
        foreach (var perk in currentPerk)
        {
            if (perk.Combatant != combatant)
            {
                continue;
            }
            if (!perk.PerkData.isPerkIncreaseStats)
            {
                perk.PerkData.perkEffect.Clear(combatant);
            }
        }
    }
}
