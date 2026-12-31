using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEditor.AdaptivePerformance.Editor;
using UnityEngine;

public class EventManager : Singleton<EventManager>
{
    public event Action<Combatant, float, float> OnHealthChange;
    public event Action<Combatant, int> OnHeal;
    public event Action<Combatant, int, bool, bool> OnShowCombatDamage;
    public event Action<int> OnExpGain;
    public event Action<int, int> OnExpGainUpdateUI;
    public event Action<int> OnLevelUp;
    public event Action<List<PerkData>> OnChoose3Perk;
    public event Action<string, Combatant> OnChoosePerk;
    public event Action<string, Combatant> OnPerkAdded;
    public event Action OnKillEnemy;
    public event Action OnSumary;
    public event Action<EncounterType> OnEncounterTrigger;
    public event Action<EncounterType> OnEncounterShowUI;
    public event Action OnEncounterEnd;
    public event Action OnAngel;
    public event Action<MenuType> OnMenuUIClick;
    public event Action<int, EquipmentRaity, bool> OnWeaponDetail;
    public event Action<int, EquipmentRaity> OnWeaponChange;
    public event Action<EquipmentType> OnWeaponUnequip;
    public event Action OnEquipmentLoadInWarehouse;
    public event Action OnSceneLoad;
    public event Action OnCalcStatChangeByEquipment;
    public event Action<ResourceType> OnResourceTypeChange;
    public event Action<Trait> OnTraitDetail;
    public event Action<Trait> OnTraitBuy;
    public event Action OnStatChangeDuringGame;
    public event Action<BuyType, ChestType> OnBuyChest;
    public event Action OnBuyFreeChest;
    public event Action OnBuyFreeGem;
    public event Action<ChestType> OnBuyChestByKey;
    public event Action<List<RewardType>> OnShowRewardResultScreen;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    public void OnHealthCombatantChange(Combatant combatant, float currentHealth, float maxHealth)
    {
        OnHealthChange?.Invoke(combatant, currentHealth, maxHealth);
    }

    public void OnHealEvent(Combatant combatant, int healAmount) 
    {
        OnHeal.Invoke(combatant, healAmount);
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

    public void OnChoose3PerkEvent(List<PerkData> perkList)
    {
        OnChoose3Perk?.Invoke(perkList);
    }

    public void OnChoosePerkEvent(string perkName, Combatant combatant)
    {
        OnChoosePerk?.Invoke(perkName, combatant);
    }

    public void OnPerkAddedEvent(string perkName, Combatant combatant)
    {
        OnPerkAdded?.Invoke(perkName, combatant);
    }

    public void OnKillEnemyEvent()
    {
        OnKillEnemy?.Invoke();
    }

    public void OnSumaryEvent()
    {
        OnSumary?.Invoke();
    }

    public void OnEncounterTriggerEvent(EncounterType encounterType)
    {
        OnEncounterTrigger?.Invoke(encounterType);
    }

    public void OnEncounterShowUIEvent(EncounterType encounterType)
    {
        OnEncounterShowUI?.Invoke(encounterType);
    }

    public void OnEncounterEndEvent()
    {
        OnEncounterEnd?.Invoke();
    }

    public void OnAngelEvent() 
    {
        OnAngel?.Invoke();
    }

    public void OnMenuUIClickEvent(MenuType menuType)
    {
        OnMenuUIClick?.Invoke(menuType);
    }
    
    public void OnWeaponDetailEvent(int id, EquipmentRaity equipmentRaity, bool isEquip)
    {
        OnWeaponDetail?.Invoke(id, equipmentRaity, isEquip);
    }

    public void OnWeaponChangeEvent(int id, EquipmentRaity equipmentRaity)
    {
        OnWeaponChange?.Invoke(id, equipmentRaity);
    }

    public void OnWeaponUnequipEvent(EquipmentType equipmentType)
    {
        OnWeaponUnequip?.Invoke(equipmentType);
    }

    public void OnEquipmentLoadInWarehouseEvent()
    {
        OnEquipmentLoadInWarehouse?.Invoke();
    }

    public void OnSceneLoadEvent()
    {
        OnSceneLoad?.Invoke();
    }

    public void OnCalcStatChangeByEquipmentEvent()
    {
        OnCalcStatChangeByEquipment?.Invoke();
    }

    public void OnResourceTypeChangeEvent(ResourceType resourceType)
    {
        OnResourceTypeChange?.Invoke(resourceType);
    }

    public void OnTraitDetailEvent(Trait trait)
    {
        OnTraitDetail?.Invoke(trait);
    }

    public void OnTraitBuyEvent(Trait trait)
    {
        OnTraitBuy?.Invoke(trait);
    }
    
    public void OnStatChangeDuringGameEvent()
    {
        OnStatChangeDuringGame?.Invoke();
    }

    public void OnBuyChestEvent(BuyType buyType, ChestType chestType)
    {
        OnBuyChest?.Invoke(buyType, chestType);
    }

    public void OnBuyFreeChestEvent()
    {
        OnBuyFreeChest?.Invoke();
    }

    public void OnBuyChestByKeyEvent(ChestType chestType)
    {
        OnBuyChestByKey?.Invoke(chestType);
    }

    public void OnShowRewardResultScreenEvent(List<RewardType> rewardTypes)
    {
        OnShowRewardResultScreen?.Invoke(rewardTypes);
    }

    public void OnBuyFreeGemEvent()
    {
        OnBuyFreeGem?.Invoke();
    }
}
