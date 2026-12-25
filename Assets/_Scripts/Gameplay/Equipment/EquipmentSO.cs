using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

[CreateAssetMenu(menuName = "Equipment/Item")]
public class EquipmentSO : ScriptableObject
{
    public int id;
    public string equipmentName;
    public EquipmentType equipmentType;
    public Sprite equipmentIcon;

    [Header("More Info")]

    public List<StatChanges> statChanges;

    public List<EquipmentEffects> equipmentEffects;

    [Header("Sprite")]
    public Sprite weaponSprite;
}

public enum EquipmentType
{
    None,
    Weapon,
    Ammor,
    Helmet,
    Shield,
    SubItem
}

public enum EquipmentRaity
{
    None,
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary,
    Mythic
}

[Serializable]
public struct EquipmentEffects
{
    public EquipmentRaity raity;
    public EquipmentEffect effect;
}

[Serializable]
public struct StatChanges
{
    public EquipmentRaity raity;
    public List<ListStat> listStatChanges;
}

[Serializable]
public struct ListStat
{
    public StatType type;
    public int number;
}