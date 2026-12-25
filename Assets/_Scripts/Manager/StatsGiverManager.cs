using System.Collections.Generic;
using UnityEngine;

public class StatsGiverManager : Singleton<StatsGiverManager>
{
    private BaseStats baseStats;
    private int[] stats = new int[3]; // 0: HP, 1: ATK, 2: DEF


    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        EventManager.Instance.OnSceneLoad += FindNewStats;
        EventManager.Instance.OnCalcStatChangeByEquipment += ChangeStat;
        FindNewStats();
    }

    private void OnDisable()
    {
        EventManager.Instance.OnSceneLoad -= FindNewStats;
        EventManager.Instance.OnCalcStatChangeByEquipment -= ChangeStat;
    }

    private void FindNewStats()
    {
        baseStats = PlayerManager.Instance.playerStats;

        if (FlowManager.Instance.GetSceneName() == "MenuScene")
        {
            ChangeStat();
        }
        else if (FlowManager.Instance.GetSceneName() == "GameScene")
        {
            ApplyStat();
        }
    }

    private void ChangeStat()
    {
        baseStats.ResetEquipmentStat();
        stats[0] = 0;
        stats[1] = 0;
        stats[2] = 0;


        CollectSlotStats(EquipmentManager.Instance.currentWeapon);
        CollectSlotStats(EquipmentManager.Instance.currentAmmor);
        CollectSlotStats(EquipmentManager.Instance.currentHelmet);
        CollectSlotStats(EquipmentManager.Instance.currentShield);
        CollectSlotStats(EquipmentManager.Instance.currentSubItem);
    }

    private void ApplyStat()
    {
        Debug.Log("A");
        baseStats.equipmentHealthIncrease += stats[0];
        baseStats.equipmentAttackIncrease += stats[1];
        baseStats.equipmentDefenceIncrease += stats[2];
    }

    private void CollectSlotStats(OwnEquipment ownEquipment)
    {
        if (ownEquipment.equipmentID == 0 || ownEquipment.ownRaity == EquipmentRaity.None)
        {
            return;
        }

        EquipmentSO equipmentSO = EquipmentManager.Instance.GetEquipmentByID(ownEquipment.equipmentID);
        if (equipmentSO == null) return;

        foreach (var change in equipmentSO.statChanges)
        {
            if (change.raity != ownEquipment.ownRaity) continue;

            foreach (var stat in change.listStatChanges)
            {

                switch (stat.type)
                {
                    case StatType.Attack:
                        baseStats.equipmentAttackIncrease += stat.number;
                        stats[1] = stats[1] + stat.number;
                        break;
                    case StatType.Defense:
                        baseStats.equipmentDefenceIncrease += stat.number;
                        stats[2] = stats[2] + stat.number;
                        break;
                    case StatType.Health:
                        baseStats.equipmentHealthIncrease += stat.number;
                        stats[0] = stats[0] + stat.number;
                        break;
                }
            }

            break;
        }
    }
}
