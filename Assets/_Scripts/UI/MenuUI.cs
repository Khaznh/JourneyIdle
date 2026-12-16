using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuUI : MonoBehaviour
{
    [Header("UI prefabs")]
    [SerializeField] private GameObject shop;
    [SerializeField] private GameObject equipment;
    [SerializeField] private GameObject battle;
    [SerializeField] private GameObject magic;
    [SerializeField] private GameObject upgrade;

    [SerializeField] private GameObject locked;

    [SerializeField] private List<GameObject> insList;

    private void Start()
    {
        SpawnMenuUI();
        EventManager.Instance.OnMenuUIClick += ShowFocus;
        Init();
    }

    private void OnDisable()
    {
        EventManager.Instance.OnMenuUIClick -= ShowFocus;
    }

    private void Init()
    {
        foreach (GameObject go in insList)
        {
            MenuItemHudUI menuItemHudUI = go.GetComponent<MenuItemHudUI>();
            if (menuItemHudUI.menuType != MenuType.Battle)
            {
                continue;
            }

            menuItemHudUI.Click();
            break;
        }
    }

    private void ShowFocus(MenuType menuType)
    {
        foreach (GameObject go in insList)
        {
            MenuItemHudUI menuItemHudUI = go.GetComponent<MenuItemHudUI>();
            menuItemHudUI.Unfocus();
        }


        foreach (GameObject go in insList)
        {
            MenuItemHudUI menuItemHudUI = go.GetComponent<MenuItemHudUI>();
            if (menuItemHudUI.menuType != menuType)
            {
                continue;
            }

            menuItemHudUI.Focus();
            break;
        }
    }

    private void SpawnMenuUI()
    {
        insList.Clear();

        foreach (Transform t in transform)
        {
            Destroy(t.gameObject);
        }

        SpawnUI(MenuType.Shop, shop);
        SpawnUI(MenuType.Equipment, equipment);
        SpawnUI(MenuType.Battle, battle);

        if (ProgessionManager.Instance.isCompleteChapter1)
        {
            SpawnUI(MenuType.Magic, magic);
        }
        else
        {
            SpawnUI(MenuType.Locked, locked);
        }

        SpawnUI(MenuType.Upgrade, upgrade);
    }

    public void SpawnUI(MenuType menuType, GameObject go)
    {
        GameObject ins = Instantiate(go, transform);
        ins.GetComponent<MenuItemHudUI>().menuType = menuType;
        insList.Add(ins);
    }
}

public enum MenuType
{
    None,
    Battle,
    Equipment,
    Shop,
    Upgrade,
    Locked,
    Magic
}
