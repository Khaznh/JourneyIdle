using System.Collections.Generic;
using UnityEngine;

public class UIController : Singleton<UIController>
{
    [Header("Choose Perk Screens")]
    [SerializeField] private GameObject choosePerkScreen;
    [SerializeField] private GameObject perkItemCommon;
    [SerializeField] private GameObject perkItemLegendary;
    [SerializeField] private GameObject perkItemMythic;

    [Header("Encounter")]
    [SerializeField] private GameObject camp;
    [SerializeField] private GameObject angel;

    [Header("Menu type Screen")]
    [SerializeField] private GameObject equipmentScreen;
    [SerializeField] private GameObject battleScreen;
    [SerializeField] private GameObject upgradeScreen;
    [SerializeField] private GameObject shopScreen;

    [Header("Equipment")]
    [SerializeField] private GameObject equipmentDetailsScreen;

    [Header("Result")]
    [SerializeField] private GameObject resultDetailsScreen;

    private Stack<GameObject> screenStack = new Stack<GameObject>();

    private void Start()
    {
        EventManager.Instance.OnChoose3Perk += ShowChoosePerkScreen;
        EventManager.Instance.OnEncounterShowUI += SpawnEncounterUI;
        EventManager.Instance.OnMenuUIClick += SpawnMenuTypeScreen;
        EventManager.Instance.OnWeaponDetail += SpawnEquipmentDetails;
        EventManager.Instance.OnShowRewardResultScreen += SpawnRewardResult;
    }

    private void OnDestroy()
    {
        EventManager.Instance.OnChoose3Perk -= ShowChoosePerkScreen;
        EventManager.Instance.OnEncounterShowUI -= SpawnEncounterUI;
        EventManager.Instance.OnMenuUIClick -= SpawnMenuTypeScreen;
        EventManager.Instance.OnWeaponDetail -= SpawnEquipmentDetails;
        EventManager.Instance.OnShowRewardResultScreen -= SpawnRewardResult;
    }

    private void ShowChoosePerkScreen(List<PerkData> perkList)
    {
        GameObject choosePerk = AddScreen(choosePerkScreen);
        GameObject holder = choosePerk.GetComponent<ChoosePerkScreen>().perkHolder;

        for (int i = 0; i < perkList.Count; i++)
        {
            PerkData perk = perkList[i];
            GameObject perkItem = null;

            switch (perk.rarity)
            {
                case PerkRarity.Common:
                    perkItem = Instantiate(perkItemCommon, holder.transform);
                    break;
                case PerkRarity.Legendary:
                    perkItem = Instantiate(perkItemLegendary, holder.transform);
                    break;
                case PerkRarity.Mythic:
                    perkItem = Instantiate(perkItemMythic, holder.transform);
                    break;
            }

            perkItem.GetComponent<PerkItem>().Init(perk);
        }
    }

    private void SpawnEncounterUI(EncounterType encounterType)
    {
        switch (encounterType)
        {
            case EncounterType.Camp:
                GameObject campIns = AddScreen(camp);
                campIns.transform.SetAsFirstSibling();
                break;
            case EncounterType.Angel:
                GameObject angelIns = AddScreen(angel);
                break;
        }
    }

    private void SpawnMenuTypeScreen(MenuType menuType)
    {
        switch (menuType)
        {
            case MenuType.Equipment:
                RemoveScreen();
                RemoveScreen();
                GameObject equipIns = AddScreen(equipmentScreen);
                equipIns.transform.SetAsFirstSibling();
                break;
            case MenuType.Battle:
                RemoveScreen();
                RemoveScreen();
                GameObject battleIns = AddScreen(battleScreen);
                battleIns.transform.SetAsFirstSibling();
                break;
            case MenuType.Upgrade:
                RemoveScreen();
                RemoveScreen();
                GameObject upgradeIns = AddScreen(upgradeScreen);
                upgradeIns.transform.SetAsFirstSibling();
                break;
            case MenuType.Shop:
                RemoveScreen();
                RemoveScreen();
                GameObject shopIns = AddScreen(shopScreen);
                shopIns.transform.SetAsFirstSibling();
                break;
        }
    }

    private void SpawnEquipmentDetails(int id, EquipmentRaity equipmentRaity, bool isEquip)
    {
        GameObject screen = AddScreen(equipmentDetailsScreen);
        screen.GetComponent<EquipmentDetailUI>().Init(id, equipmentRaity, isEquip);
    }

    private void SpawnRewardResult(List<RewardType> rewardTypes)
    {
        GameObject ins = AddScreen(resultDetailsScreen);
        ins.GetComponent<RewardResultScreenUI>().Init(rewardTypes);
    }

    public GameObject AddScreen(GameObject prefab)
    {
        GameObject screen = Instantiate(prefab, transform);
        screenStack.Push(screen);
        return screen;
    }

    public GameObject AddScreen(GameObject prefab, Transform t)
    {
        GameObject screen = Instantiate(prefab, t);
        screenStack.Push(screen);
        return screen;
    }

    public void RemoveScreen()
    {
        if (screenStack.Count > 0)
        {
            GameObject screen = screenStack.Pop();
            Destroy(screen);
        }
    }
}
