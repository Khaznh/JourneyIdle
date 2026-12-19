using UnityEngine;

public class StatsGiverManager : Singleton<StatsGiverManager>
{
    private BaseStats baseStats;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        EventManager.Instance.OnSceneLoad += FindNewStats;
        EventManager.Instance.OnCalcStatChangeByEquipment += ChangeStat;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnSceneLoad -= FindNewStats;
        EventManager.Instance.OnCalcStatChangeByEquipment -= ChangeStat;
    }

    private void FindNewStats()
    {
        baseStats = PlayerManager.Instance.playerStats;
    }

    private void ChangeStat()
    {
        baseStats.ResetEquipmentStat();
        CollectSlotStats(EquipmentManager.Instance.currentWeapon);
        CollectSlotStats(EquipmentManager.Instance.currentAmmor);
        CollectSlotStats(EquipmentManager.Instance.currentHelmet);
        CollectSlotStats(EquipmentManager.Instance.currentShield);
        CollectSlotStats(EquipmentManager.Instance.currentSubItem);
    }

    private void ApplyStat()
    {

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
                        break;
                    case StatType.Defense:
                        baseStats.equipmentDefenceIncrease += stat.number;
                        break;
                    case StatType.Health:
                        baseStats.equipmentHealthIncrease += stat.number;
                        break;
                }
            }

            break;
        }
    }
}
