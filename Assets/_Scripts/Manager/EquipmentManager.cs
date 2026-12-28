using System;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : Singleton<EquipmentManager>
{
    public List<EquipmentSO> totalEquipments;

    public List<OwnEquipment> playerEquipments;

    public OwnEquipment currentWeapon;
    public OwnEquipment currentAmmor;
    public OwnEquipment currentHelmet;
    public OwnEquipment currentShield;
    public OwnEquipment currentSubItem;

    private string equippedWeapon = "Equipped_Weapon";
    private string equippedAmmor = "Equipped_Ammor";
    private string equippedHelmet = "Equipped_Helmet";
    private string equippedShield = "Equipped_Shield";
    private string equippedSubItem = "Equipped_SubItem";

    private string playerEquipmentKey = "Player_Equipment";
    private string playerEquipmentCount = "Player_Equipment_Count";
    private int count = 0;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
        LoadEquipment();
        LoadPlayerEquipment();
    }

    private void OnEnable()
    {
        EventManager.Instance.OnSceneLoad += ApplyStatWhenCombat;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnSceneLoad -= ApplyStatWhenCombat;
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
        if (id == 0 || equipmentRaity == EquipmentRaity.None)
        {
            return;
        }

        EventManager.Instance.OnWeaponChangeEvent(id, equipmentRaity);
        ApplyAndSaveEquipment(id, equipmentRaity);
        EventManager.Instance.OnEquipmentLoadInWarehouseEvent();
        EventManager.Instance.OnCalcStatChangeByEquipmentEvent();
        SkinManager.Instance.LoadSkin();
    }

    public void RemoveCurrentEquipments(int id, EquipmentRaity equipmentRaity)
    {
        EquipmentSO equipmentSO = GetEquipmentByID(id);

        switch (equipmentSO.equipmentType)
        {
            case EquipmentType.Weapon:
                currentWeapon.equipmentID = 0;
                currentWeapon.ownRaity = EquipmentRaity.None;
                PlayerPrefs.SetString(equippedWeapon, $"");
                break;
            case EquipmentType.Ammor:
                currentAmmor.equipmentID = 0;
                currentAmmor.ownRaity = EquipmentRaity.None;
                PlayerPrefs.SetString(equippedAmmor, $"");
                break;
            case EquipmentType.Helmet:
                currentHelmet.equipmentID = 0;
                currentHelmet.ownRaity = EquipmentRaity.None;
                PlayerPrefs.SetString(equippedHelmet, $"");
                break;
            case EquipmentType.Shield:
                currentShield.equipmentID = 0;
                currentShield.ownRaity = EquipmentRaity.None;
                PlayerPrefs.SetString(equippedShield, $"");
                break;
            case EquipmentType.SubItem:
                currentSubItem.equipmentID = 0;
                currentSubItem.ownRaity = EquipmentRaity.None;
                PlayerPrefs.SetString(equippedSubItem, $"");
                break;
        }

        EventManager.Instance.OnWeaponUnequipEvent(equipmentSO.equipmentType);
        EventManager.Instance.OnEquipmentLoadInWarehouseEvent();
        EventManager.Instance.OnCalcStatChangeByEquipmentEvent();
        SkinManager.Instance.LoadSkin();
    }

    public void ReplaceEquipment(int id, EquipmentRaity equipmentRaity)
    {
        RemoveCurrentEquipments(id, equipmentRaity);

        ChangeCurrentEquipments(id,equipmentRaity);
    }

    public bool IsCurrentEquipmentEquiped(EquipmentType equipmentType)
    {
        switch (equipmentType)
        {
            case EquipmentType.Weapon:
                if (currentWeapon.equipmentID == 0 && currentWeapon.ownRaity == EquipmentRaity.None)
                {
                    return false;
                }
                break;
            case EquipmentType.Ammor:
                if (currentAmmor.equipmentID == 0 && currentAmmor.ownRaity == EquipmentRaity.None)
                {
                    return false;
                }
                break;
            case EquipmentType.Helmet:
                if (currentHelmet.equipmentID == 0 && currentHelmet.ownRaity == EquipmentRaity.None)
                {
                    return false;
                }
                break;
            case EquipmentType.Shield:
                if (currentShield.equipmentID == 0 && currentShield.ownRaity == EquipmentRaity.None)
                {
                    return false;
                }
                break;
            case EquipmentType.SubItem:
                if (currentSubItem.equipmentID == 0 && currentSubItem.ownRaity == EquipmentRaity.None)
                {
                    return false;
                }
                break;

        }

        return true;
    }

    private void LoadEquipment()
    {
        LoadSlot(equippedWeapon, EquipmentType.Weapon);
        LoadSlot(equippedAmmor, EquipmentType.Ammor);
        LoadSlot(equippedHelmet, EquipmentType.Helmet);
        LoadSlot(equippedShield, EquipmentType.Shield);
        LoadSlot(equippedSubItem, EquipmentType.SubItem);
    }

    private void LoadSlot(string key, EquipmentType type)
    {
        string data = PlayerPrefs.GetString(key, "");
        if (string.IsNullOrEmpty(data)) return;

        string[] parts = data.Split('_');
        if (parts.Length != 2) return;

        if (int.TryParse(parts[0], out int id) &&
            Enum.TryParse(parts[1], out EquipmentRaity raity))
        {
            if (raity == EquipmentRaity.None) return;

            switch (type)
            {
                case EquipmentType.Weapon:
                    currentWeapon.equipmentID = id;
                    currentWeapon.ownRaity = raity;
                    break;
                case EquipmentType.Ammor:
                    currentAmmor.equipmentID = id;
                    currentAmmor.ownRaity = raity;
                    break;
                case EquipmentType.Helmet:
                    currentHelmet.equipmentID = id;
                    currentHelmet.ownRaity = raity;
                    break;
                case EquipmentType.Shield:
                    currentShield.equipmentID = id;
                    currentShield.ownRaity = raity;
                    break;
                case EquipmentType.SubItem:
                    currentSubItem.equipmentID = id;
                    currentSubItem.ownRaity = raity;
                    break;
            }
        }
    }

    private void ApplyAndSaveEquipment(int id, EquipmentRaity equipmentRaity)
    {
        EquipmentSO equipmentSO = GetEquipmentByID(id);

        switch (equipmentSO.equipmentType)
        {
            case EquipmentType.Weapon:
                currentWeapon.equipmentID = id;
                currentWeapon.ownRaity = equipmentRaity;
                PlayerPrefs.SetString(equippedWeapon, $"{id}_{equipmentRaity}");
                break;
            case EquipmentType.Ammor:
                currentAmmor.equipmentID = id;
                currentAmmor.ownRaity = equipmentRaity;
                PlayerPrefs.SetString(equippedAmmor, $"{id}_{equipmentRaity}");
                break;
            case EquipmentType.Helmet:
                currentHelmet.equipmentID = id;
                currentHelmet.ownRaity = equipmentRaity;
                PlayerPrefs.SetString(equippedHelmet, $"{id}_{equipmentRaity}");
                break;
            case EquipmentType.Shield:
                currentShield.equipmentID = id;
                currentShield.ownRaity = equipmentRaity;
                PlayerPrefs.SetString(equippedShield, $"{id}_{equipmentRaity}");
                break;
            case EquipmentType.SubItem:
                currentSubItem.equipmentID = id;
                currentSubItem.ownRaity = equipmentRaity;
                PlayerPrefs.SetString(equippedSubItem, $"{id}_{equipmentRaity}");
                break;
        }
    }

    private void ApplyStatWhenCombat()
    {
        if (FlowManager.Instance.GetSceneName() == "GameScene")
        {
            ApplyEquipmentEffect(currentWeapon);
            ApplyEquipmentEffect(currentAmmor);
            ApplyEquipmentEffect(currentHelmet);
            ApplyEquipmentEffect(currentShield);
            ApplyEquipmentEffect(currentSubItem);
        } else
        {
            ClearEquipmentEffect(currentWeapon);
            ClearEquipmentEffect(currentAmmor);
            ClearEquipmentEffect(currentHelmet);
            ClearEquipmentEffect(currentShield);
            ClearEquipmentEffect(currentSubItem);
        }
    }

    private void ApplyEquipmentEffect(OwnEquipment ownEquipment)
    {
        if (ownEquipment.equipmentID == 0 || ownEquipment.ownRaity == EquipmentRaity.None)
        {
            return;
        }

        EquipmentRaity currentRaity = ownEquipment.ownRaity;
        if (currentRaity < EquipmentRaity.Uncommon) return;

        var effects = GetEquipmentByID(ownEquipment.equipmentID).equipmentEffects;

        foreach (var item in effects)
        {
            if (item.effect == null) continue;

            if (item.raity >= EquipmentRaity.Uncommon && item.raity <= currentRaity)
            {
                item.effect.Apply();
            }
        }
    }

    private void ClearEquipmentEffect(OwnEquipment ownEquipment)
    {
        if (ownEquipment.equipmentID == 0 || ownEquipment.ownRaity == EquipmentRaity.None)
        {
            return;
        }

        EquipmentRaity currentRaity = ownEquipment.ownRaity;
        if (currentRaity < EquipmentRaity.Uncommon) return;

        var effects = GetEquipmentByID(ownEquipment.equipmentID).equipmentEffects;

        foreach (var item in effects)
        {
            if (item.effect == null) continue;

            if (item.raity >= EquipmentRaity.Uncommon && item.raity <= currentRaity)
            {
                item.effect.Clear();
            }
        }
    }

    public void LoadPlayerEquipment()
    {
        playerEquipments.Clear();

        int count = PlayerPrefs.GetInt(playerEquipmentCount);

        for (int i = 0; i < count; i++)
        {
            string data = PlayerPrefs.GetString($"{playerEquipmentKey}_{i}", "");
            if (string.IsNullOrEmpty(data)) continue;

            string[] parts = data.Split('_');
            if (parts.Length != 2) continue;

            if (int.TryParse(parts[0], out int id) &&
                Enum.TryParse(parts[1], out EquipmentRaity raity))
            {
                if (id == 0 || raity == EquipmentRaity.None) continue;

                playerEquipments.Add(new OwnEquipment
                {
                    equipmentID = id,
                    ownRaity = raity
                });
            }
        }
    }

    public void SavePlayerEquipment()
    {
        for (int i = 0; i < playerEquipments.Count; i++)
        {
            PlayerPrefs.SetString($"{playerEquipmentKey}_{i}", $"{playerEquipments[i].equipmentID}_{playerEquipments[i].ownRaity}");
        }

        PlayerPrefs.SetInt(playerEquipmentCount, playerEquipments.Count);
    }
}

[Serializable]
public struct OwnEquipment
{
    public int equipmentID;
    public EquipmentRaity ownRaity;
}