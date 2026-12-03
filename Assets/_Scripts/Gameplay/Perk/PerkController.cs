using System.Collections.Generic;
using UnityEngine;

public class PerkController : Singleton<PerkController>
{
    [SerializeField] private List<PerkData> perkPool = new();

    [SerializeField] private List<(Combatant Combatant, PerkData PerkData)> currentPerk = new();

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        foreach (var perk in currentPerk)
        {
            ResetPerk(perk.Combatant);
        }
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
        EventManager.Instance.OnPerkAddedEvent(perkName, combatant);

        ApplyPerk(combatant);
        combatant.UpdateHealthAfterPerk();
    }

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
