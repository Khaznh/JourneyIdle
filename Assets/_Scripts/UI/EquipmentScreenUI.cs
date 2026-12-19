using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentScreenUI : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject weaponCellCommon;
    [SerializeField] private GameObject weaponCellUncommon;
    [SerializeField] private GameObject weaponCellRare;
    [SerializeField] private GameObject weaponCellEpic;
    [SerializeField] private GameObject weaponCellLegendary;
    [SerializeField] private GameObject weaponCellMythic;

    [Header("Sprite type")]
    [SerializeField] private Sprite weaponType;
    [SerializeField] private Sprite ammorType;
    [SerializeField] private Sprite helmetType;
    [SerializeField] private Sprite shieldType;
    [SerializeField] private Sprite subItemType;

    [SerializeField] private Transform wareHouseContent;

    [Header("CurrentEquipment")]
    [SerializeField] private Transform weaponCurrentTransform;
    [SerializeField] private Transform ammorCurrentTransform;
    [SerializeField] private Transform helmetCurrentTransform;
    [SerializeField] private Transform shieldCurrentTransform;
    [SerializeField] private Transform subItemCurrentTransform;

    [Header("Stats text")]
    [SerializeField] private TextMeshProUGUI health;
    [SerializeField] private TextMeshProUGUI attack;
    [SerializeField] private TextMeshProUGUI defence;

    private void OnEnable()
    {
        EventManager.Instance.OnWeaponChange += ChangeEquipment;
        EventManager.Instance.OnWeaponUnequip += RemoveEquipment;
        EventManager.Instance.OnEquipmentLoadInWarehouse += SpawnAllWarehouse;
        EventManager.Instance.OnCalcStatChangeByEquipmentEvent();
        SpawnAllWarehouse();

        ChangeEquipment(EquipmentManager.Instance.currentWeapon.equipmentID, EquipmentManager.Instance.currentWeapon.ownRaity);
        ChangeEquipment(EquipmentManager.Instance.currentAmmor.equipmentID, EquipmentManager.Instance.currentAmmor.ownRaity);
        ChangeEquipment(EquipmentManager.Instance.currentHelmet.equipmentID, EquipmentManager.Instance.currentHelmet.ownRaity);
        ChangeEquipment(EquipmentManager.Instance.currentShield.equipmentID, EquipmentManager.Instance.currentShield.ownRaity);
        ChangeEquipment(EquipmentManager.Instance.currentSubItem.equipmentID, EquipmentManager.Instance.currentSubItem.ownRaity);
    }

    private void OnDisable()
    {
        EventManager.Instance.OnWeaponChange -= ChangeEquipment;
        EventManager.Instance.OnWeaponUnequip -= RemoveEquipment;
        EventManager.Instance.OnEquipmentLoadInWarehouse -= SpawnAllWarehouse;
    }

    private void Update()
    {
        health.text = PlayerManager.Instance.playerStats.GetHealth().ToString();
        attack.text = PlayerManager.Instance.playerStats.GetAttack().ToString();
        defence.text = PlayerManager.Instance.playerStats.GetDefense().ToString();
    }

    private void RemoveEquipment(EquipmentType equipmentType)
    {
        Transform tempTrans = null;

        switch (equipmentType)
        {
            case EquipmentType.Weapon:
                tempTrans = weaponCurrentTransform;
                break;
            case EquipmentType.Ammor:
                tempTrans = ammorCurrentTransform;
                break;
            case EquipmentType.Helmet:
                tempTrans = helmetCurrentTransform;
                break;
            case EquipmentType.Shield:
                tempTrans = shieldCurrentTransform;
                break;
            case EquipmentType.SubItem:
                tempTrans = subItemCurrentTransform;
                break;
        }

        foreach (Transform t in tempTrans)
        {
            Destroy(t.gameObject);
        }
    }

    private void ChangeEquipment(int id, EquipmentRaity equipmentRaity)
    {
        if (id == 0 || equipmentRaity == EquipmentRaity.None)
        {
            return;
        }

        Transform changeTransform;
        EquipmentSO equipmentSO = EquipmentManager.Instance.GetEquipmentByID(id);

        switch (equipmentSO.equipmentType)
        {
            case EquipmentType.Weapon:
                changeTransform = weaponCurrentTransform;
                break;
            case EquipmentType.Ammor:
                changeTransform = ammorCurrentTransform;
                break;
            case EquipmentType.Helmet:
                changeTransform = helmetCurrentTransform;
                break;
            case EquipmentType.Shield:
                changeTransform = shieldCurrentTransform;
                break;
            case EquipmentType.SubItem:
                changeTransform = subItemCurrentTransform;
                break;
            case EquipmentType.None:
            default:
                return;
        }

        RemoveEquipment(equipmentSO.equipmentType);

        GameObject prefabUse = null;

        switch (equipmentRaity)
        {
            case EquipmentRaity.Common:
                prefabUse = weaponCellCommon;
                break;
            case EquipmentRaity.Uncommon:
                prefabUse = weaponCellUncommon;
                break;
            case EquipmentRaity.Rare:
                prefabUse = weaponCellRare;
                break;
            case EquipmentRaity.Epic:
                prefabUse = weaponCellEpic;
                break;
            case EquipmentRaity.Legendary:
                prefabUse = weaponCellLegendary;
                break;
            case EquipmentRaity.Mythic:
                prefabUse = weaponCellMythic;
                break;
        }

        GameObject ins = Instantiate(prefabUse, changeTransform);
        WeaponCellUI wpcUI = ins.GetComponent<WeaponCellUI>();
        wpcUI.weaponIcon.sprite = equipmentSO.equipmentIcon;

        switch (equipmentSO.equipmentType)
        {
            case EquipmentType.Weapon:
                wpcUI.weaponType.sprite = weaponType;
                break;
            case EquipmentType.Ammor:
                wpcUI.weaponType.sprite = ammorType;
                break;
            case EquipmentType.Helmet:
                wpcUI.weaponType.sprite = helmetType;
                break;
            case EquipmentType.Shield:
                wpcUI.weaponType.sprite = shieldType;
                break;
            case EquipmentType.SubItem:
                wpcUI.weaponType.sprite = subItemType;
                break;
        }

        ins.GetComponent<Button>().onClick.AddListener(() =>
        {
            EventManager.Instance.OnWeaponDetailEvent(equipmentSO.id, equipmentRaity, false);
        });
    }

    private void SpawnWarehouse(EquipmentRaity targetRaity)
    {
        List<int> idFromPlayerEquipments = new();
        List<EquipmentSO> equipmentSOs = new();

        idFromPlayerEquipments = EquipmentManager.Instance.GetEquipmentIDsByRaity(targetRaity);
        idFromPlayerEquipments.Sort();

        // Get shown OEPM
        List<OwnEquipment> showEquipment = new();
        List<int> showID = new();
        foreach (int id in idFromPlayerEquipments)
        {
            OwnEquipment temp;
            temp.equipmentID = id;
            temp.ownRaity = targetRaity;
            showEquipment.Add(temp);
        }
        if (showEquipment.Contains(EquipmentManager.Instance.currentWeapon))
        {
            int index = showEquipment.IndexOf(EquipmentManager.Instance.currentWeapon);
            showEquipment.RemoveAt(index);
        }
        if (showEquipment.Contains(EquipmentManager.Instance.currentAmmor))
        {
            int index = showEquipment.IndexOf(EquipmentManager.Instance.currentAmmor);
            showEquipment.RemoveAt(index);
        }
        if (showEquipment.Contains(EquipmentManager.Instance.currentHelmet))
        {
            int index = showEquipment.IndexOf(EquipmentManager.Instance.currentHelmet);
            showEquipment.RemoveAt(index);
        }
        if (showEquipment.Contains(EquipmentManager.Instance.currentShield))
        {
            int index = showEquipment.IndexOf(EquipmentManager.Instance.currentShield);
            showEquipment.RemoveAt(index);
        }
        if (showEquipment.Contains(EquipmentManager.Instance.currentSubItem))
        {
            int index = showEquipment.IndexOf(EquipmentManager.Instance.currentSubItem);
            showEquipment.RemoveAt(index);
        }
        foreach (var item in showEquipment)
        {
            showID.Add(item.equipmentID);
        }


        foreach (int id in showID) //idFromPlayerEquipments
        {
            EquipmentSO equipmentSO = EquipmentManager.Instance.GetEquipmentByID(id);

            if (equipmentSO != null)
            {
                equipmentSOs.Add(equipmentSO);
            }
        }

        GameObject prefabUse;

        switch (targetRaity)
        {
            case EquipmentRaity.Common:
                prefabUse = weaponCellCommon;
                break;
            case EquipmentRaity.Uncommon:
                prefabUse = weaponCellUncommon;
                break;
            case EquipmentRaity.Rare:
                prefabUse = weaponCellRare;
                break;
            case EquipmentRaity.Epic:
                prefabUse = weaponCellEpic;
                break;
            case EquipmentRaity.Legendary:
                prefabUse = weaponCellLegendary;
                break;
            case EquipmentRaity.Mythic:
                prefabUse = weaponCellMythic;
                break;
            case EquipmentRaity.None:
            default:
                Debug.LogWarning($"Why there is Raity None");
                return;
        }

        foreach (EquipmentSO equipment in equipmentSOs)
        {
            GameObject ins = Instantiate(prefabUse, wareHouseContent);
            WeaponCellUI wpcUI = ins.GetComponent<WeaponCellUI>();
            wpcUI.weaponID = equipment.id;
            wpcUI.raity = targetRaity;
            wpcUI.weaponIcon.sprite = equipment.equipmentIcon;

            switch (equipment.equipmentType)
            {
                case EquipmentType.Weapon:
                    wpcUI.weaponType.sprite = weaponType;
                    break;
                case EquipmentType.Ammor:
                    wpcUI.weaponType.sprite = ammorType;
                    break;
                case EquipmentType.Helmet:
                    wpcUI.weaponType.sprite = helmetType;
                    break;
                case EquipmentType.Shield:
                    wpcUI.weaponType.sprite = shieldType;
                    break;
                case EquipmentType.SubItem:
                    wpcUI.weaponType.sprite = subItemType;
                    break;
                case EquipmentType.None:
                default:
                    Debug.LogWarning($"Equipment '{equipment.equipmentName}' is EquipmentType.None");
                    break;
            }

            ins.GetComponent<Button>().onClick.AddListener(() =>
            {
                EventManager.Instance.OnWeaponDetailEvent(wpcUI.weaponID, wpcUI.raity, true);
            });
        }
    }

    private void SpawnAllWarehouse()
    {
        foreach (Transform t in wareHouseContent)
        {
            Destroy(t.gameObject);
        }

        SpawnWarehouse(EquipmentRaity.Mythic);
        SpawnWarehouse(EquipmentRaity.Legendary);
        SpawnWarehouse(EquipmentRaity.Epic);
        SpawnWarehouse(EquipmentRaity.Rare);
        SpawnWarehouse(EquipmentRaity.Uncommon);
        SpawnWarehouse(EquipmentRaity.Common);
    }
}
