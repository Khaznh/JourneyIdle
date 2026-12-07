using System.Collections.Generic;
using UnityEngine;

public class UIController : Singleton<UIController>
{
    [Header("Choose Perk Screens")]
    [SerializeField] private GameObject choosePerkScreen;
    [SerializeField] private GameObject perkItemCommon;
    [SerializeField] private GameObject perkItemLegendary;
    [SerializeField] private GameObject perkItemMythic;

    private Stack<GameObject> screenStack = new Stack<GameObject>();

    private void Start()
    {
        EventManager.Instance.OnChoose3Perk += ShowChoosePerkScreen;
    }

    private void OnDestroy()
    {
        EventManager.Instance.OnChoose3Perk -= ShowChoosePerkScreen;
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

    public GameObject AddScreen(GameObject prefab)
    {
        GameObject screen = Instantiate(prefab, transform);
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
