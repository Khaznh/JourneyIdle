using System;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : Singleton<EquipmentManager>
{
    public List<EquipmentSO> totalEquipments;

    public List<OwnEquipment> playerEquipments;

    //public EquipmentSO currentWeapon;
    //public EquipmentSO currentAmmor;
    //public EquipmentSO currentHelmet;
    //public EquipmentSO currentShield;
    //public EquipmentSO currentSubItem;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }

    public List<int> GetEquipmentIDsByRaity(EquipmentRaity targetRaity)
    {
        List<int> resultIDs = new List<int>();
        for (int i = 0; i < playerEquipments.Count; i++)
        {
            if (playerEquipments[i].ownRaity == targetRaity)
            {
                resultIDs.Add(playerEquipments[i].equipmentID);
            }
        }
        return resultIDs;
    }

    public List<int> GetCommonIDs() => GetEquipmentIDsByRaity(EquipmentRaity.Common);
    public List<int> GetUncommonIDs() => GetEquipmentIDsByRaity(EquipmentRaity.Uncommon);
    public List<int> GetRareIDs() => GetEquipmentIDsByRaity(EquipmentRaity.Rare);
    public List<int> GetEpicIDs() => GetEquipmentIDsByRaity(EquipmentRaity.Epic);
    public List<int> GetLegendaryIDs() => GetEquipmentIDsByRaity(EquipmentRaity.Legendary);
    public List<int> GetMythicIDs() => GetEquipmentIDsByRaity(EquipmentRaity.Mythic);

    public EquipmentSO GetEquipmentByID(int equipmentID)
    {
        for (int i = 0; i < totalEquipments.Count; i++)
        {
            if (totalEquipments[i] != null && totalEquipments[i].id == equipmentID)
            {
                return totalEquipments[i];
            }
        }

        return null;
    }

    public void ChangeCurrentEquipments(int id, EquipmentRaity equipmentRaity)
    {
        EventManager.Instance.OnWeaponChangeEvent(id, equipmentRaity);
    }
}

[Serializable]
public struct OwnEquipment
{
    public int equipmentID;
    public EquipmentRaity ownRaity;
}