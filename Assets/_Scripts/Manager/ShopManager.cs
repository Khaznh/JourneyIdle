using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : Singleton<ShopManager>
{
    [Header("Reset timer")]
    private const long RESET_SECOND = 6 * 3600;
    private const string CHEST_RESET = "Chest_Reset";
    private const string GEM_RESET = "Gem_Reset";
    private int lastCycleGem = 0;
    private int lastCycleChest = 0;

    public bool canGetGemFree = false;
    public bool canGetChestFree = false;

    [Header("Premium Chest")]
    public List<OwnEquipment> equipmentPremiumInclude;
    public List<ChestStat> statInEquipmentPremium;
    public int preEasyPity = 10;
    public int preX10Price = 3600;
    public int preX1Price = 400;

    [Header("Epic Chest")]
    public List<OwnEquipment> equipmentEpicInclude;
    public List<ChestStat> statInEquipmentEpic;
    public int epicPity = 10;
    public int epicX1Price = 300;

    [Header("Rare Chest")]
    public List<OwnEquipment> equipmentRareInclude;
    public List<ChestStat> statInEquipmentRare;
    public int rarePity = 10;
    public int rareX1Price = 80;

    [Header("Player Pity Info")]
    public int playerPrePity = 0;
    public int playerEpicPity = 0;
    public int playerRarePity = 0;


    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
        EventManager.Instance.OnBuyChest += BuyChest;
        EventManager.Instance.OnBuyFreeChest += BuyFreeChest;
        EventManager.Instance.OnBuyChestByKey += BuyChestByKey;
        EventManager.Instance.OnBuyFreeGem += BuyFreeGem;
        LoadPlayerPity();
        LoadCycle();
    }

    private void OnDisable()
    {
        EventManager.Instance.OnBuyChest -= BuyChest;
        EventManager.Instance.OnBuyFreeChest -= BuyFreeChest;
        EventManager.Instance.OnBuyChestByKey -= BuyChestByKey;
        EventManager.Instance.OnBuyFreeGem -= BuyFreeGem;
    }

    private void Update()
    {
        if (GetCurrentCycle() > lastCycleGem)
        {
            canGetGemFree = true;
        }

        if (GetCurrentCycle() > lastCycleChest)
        {
            canGetChestFree = true;
        }
    }

    private void BuyFreeGem()
    {
        lastCycleGem = GetCurrentCycle();
        PlayerPrefs.SetInt(GEM_RESET, lastCycleGem);
        canGetGemFree = false;
    }

    private void BuyFreeChest()
    {
        BuyChest(BuyType.One, ChestType.Rare);
        lastCycleChest = GetCurrentCycle();
        PlayerPrefs.SetInt(CHEST_RESET, lastCycleChest);
       canGetChestFree = false;
    }

    private void BuyChestByKey(ChestType chestType)
    {
        switch (chestType)
        {
            case ChestType.Rare:
                ProgessionManager.Instance.rareKey--;
                BuyChest(BuyType.One, ChestType.Rare);
                EventManager.Instance.OnResourceTypeChangeEvent(ResourceType.RareKey);
                break;
            case ChestType.Epic:
                ProgessionManager.Instance.epicKey--;
                BuyChest(BuyType.One, ChestType.Epic);
                EventManager.Instance.OnResourceTypeChangeEvent(ResourceType.EpicKey);
                break;
        }


    }

    private void BuyChest(BuyType type, ChestType chestType)
    {
        switch (chestType)
        {
            case ChestType.Premium:
                bool canPuchase = false;

                if (type == BuyType.One)
                {
                    canPuchase = (ProgessionManager.Instance.gem >= preX1Price) ? true : false;
                }
                else if (type == BuyType.Ten)
                {
                    canPuchase = (ProgessionManager.Instance.gem >= preX10Price) ? true : false;
                }

                if (!canPuchase)
                {
                    return;
                }

                if (type == BuyType.Ten)
                {
                    ProgessionManager.Instance.gem -= preX10Price;
                    EventManager.Instance.OnResourceTypeChangeEvent(ResourceType.Gem);
                    for (int i = 0; i < 10; i++)
                    {
                        playerPrePity++;

                        if (playerPrePity >= preEasyPity)
                        {
                            GetWeaponForPull(statInEquipmentPremium, equipmentPremiumInclude, EquipmentRaity.Epic);
                            playerPrePity = 0;
                        }
                        else
                        {
                            GetWeaponForPull(statInEquipmentPremium, equipmentPremiumInclude);
                        }
                    }
                }
                else if (type == BuyType.One)
                {
                    ProgessionManager.Instance.gem -= preX1Price;
                    EventManager.Instance.OnResourceTypeChangeEvent(ResourceType.Gem);

                    playerPrePity++;

                    if (playerPrePity >= preEasyPity)
                    {
                        GetWeaponForPull(statInEquipmentPremium, equipmentPremiumInclude, EquipmentRaity.Epic);
                        playerPrePity = 0;
                    }
                    else
                    {
                        GetWeaponForPull(statInEquipmentPremium, equipmentPremiumInclude);
                    }
                }

                EquipmentManager.Instance.SavePlayerEquipment();
                break;
            case ChestType.Epic:
                if (type != BuyType.One)
                {
                    return;
                }

                if (ProgessionManager.Instance.gem < epicX1Price)
                {
                    return;
                }

                ProgessionManager.Instance.gem -= epicX1Price;
                EventManager.Instance.OnResourceTypeChangeEvent(ResourceType.Gem);

                playerEpicPity++;

                if (playerEpicPity >= epicPity)
                {
                    GetWeaponForPull(statInEquipmentEpic, equipmentEpicInclude, EquipmentRaity.Epic);
                    playerEpicPity = 0;
                }
                else
                {
                    GetWeaponForPull(statInEquipmentEpic, equipmentEpicInclude);
                }
                EquipmentManager.Instance.SavePlayerEquipment();
                break;
            case ChestType.Rare:
                if (type != BuyType.One)
                {
                    return;
                }

                if (ProgessionManager.Instance.gem < rareX1Price)
                {
                    return;
                }

                ProgessionManager.Instance.gem -= rareX1Price;
                EventManager.Instance.OnResourceTypeChangeEvent(ResourceType.Gem);

                playerRarePity++;

                if (playerRarePity >= rarePity)
                {
                    GetWeaponForPull(statInEquipmentRare, equipmentRareInclude, EquipmentRaity.Uncommon);
                    playerRarePity = 0;
                }
                else
                {
                    GetWeaponForPull(statInEquipmentRare, equipmentRareInclude);
                }
                EquipmentManager.Instance.SavePlayerEquipment();
                break;
        }

        SavePlayerPity();
    }

    private void GetWeaponForPull(List<ChestStat> chestStats, List<OwnEquipment> ownEquipment)
    {
        EquipmentRaity randomEquipmentRaity = GetRaityForRandom(UnityEngine.Random.Range(0, 100), chestStats);

        if (randomEquipmentRaity == EquipmentRaity.None)
        {
            return;
        }

        OwnEquipment target = GetOwnEquipmentRandomByRaity(randomEquipmentRaity, ownEquipment);

        EquipmentManager.Instance.playerEquipments.Add(target);
    }

    private void GetWeaponForPull(List<ChestStat> chestStats, List<OwnEquipment> ownEquipment, EquipmentRaity equipmentRaity)
    {
        OwnEquipment target = GetOwnEquipmentRandomByRaity(equipmentRaity, ownEquipment);

        EquipmentManager.Instance.playerEquipments.Add(target);
    }

    private EquipmentRaity GetRaityForRandom(int randomPercen, List<ChestStat> chestStats)
    {
        int sum = 0;
        for (int i = 0; i < chestStats.Count; i++)
        {
            sum += chestStats[i].percentage;

            if (randomPercen < sum)
            {
                return chestStats[i].raityInChest;
            }
        }

        return EquipmentRaity.None;
    }

    private OwnEquipment GetOwnEquipmentRandomByRaity(EquipmentRaity equipmentRaity, List<OwnEquipment> ownEquipment)
    {
        List<OwnEquipment> temp = new();
        foreach (var own in ownEquipment)
        {
            if (own.ownRaity == equipmentRaity)
            {
                temp.Add(own);
            }
        }

        return temp[UnityEngine.Random.Range(0, temp.Count)];
    }

    private int GetCurrentCycle()
    {
        return (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() / RESET_SECOND);
    }

    private void LoadCycle()
    {
        lastCycleChest = PlayerPrefs.GetInt(CHEST_RESET, 0);
        lastCycleGem = PlayerPrefs.GetInt(GEM_RESET, 0);
    }

    private void LoadPlayerPity()
    {
        playerPrePity = PlayerPrefs.GetInt("playerPrePity", 0);
        playerEpicPity = PlayerPrefs.GetInt("playerEpicPity", 0);
        playerRarePity = PlayerPrefs.GetInt("playerRarePity", 0);
    }

    private void SavePlayerPity()
    {
        PlayerPrefs.SetInt("playerPrePity", 0);
        PlayerPrefs.SetInt("playerEpicPity", 0);
        PlayerPrefs.SetInt("playerRarePity", 0);
    }
}

public enum ChestType
{
    None,
    Premium,
    Epic,
    Rare
}


public enum BuyType
{
    None,
    One,
    Ten
}

[Serializable]
public struct ChestStat
{
    public EquipmentRaity raityInChest;
    public int percentage;
}