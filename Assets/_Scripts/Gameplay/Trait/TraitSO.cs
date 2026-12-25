using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Trait/TraitSO")]
public class TraitSO : ScriptableObject
{
    public List<Trait> norTraits;
    public List<Trait> speTraits;
}

[Serializable]
public class Trait
{
    [Header("Belong")]
    public int chapter;

    [Header("Trait Info")]
    public string traitID;
    public string title;
    public string description;
    public Sprite traitIcon;

    [Header("Stat change")]
    public TraitIncreaseEff statType;
    public int numberChange;

    [Header("Status")]
    public ResourceType resoureTypePay;
    public int price;
    public bool isUnlocked = false;

    [Header("Condision")]
    public int levelCodition;
}

public enum TraitIncreaseEff
{
    None,
    Health,
    Defence,
    Attack,
    CoinIncrease,
    ExpIncrease
}