using System.Collections.Generic;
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

    private void OnEnable()
    {
        SpawnPlayerEquipment();
    }

    private void SpawnPlayerEquipment()
    {
        SpawnWeapon(EquipmentRaity.Mythic);
        SpawnWeapon(EquipmentRaity.Legendary);
        SpawnWeapon(EquipmentRaity.Epic);
        SpawnWeapon(EquipmentRaity.Rare);
        SpawnWeapon(EquipmentRaity.Uncommon);
        SpawnWeapon(EquipmentRaity.Common);
    }

    private void SpawnWeapon(EquipmentRaity targetRaity)
    {
        List<int> ids = new();
        List<EquipmentSO> equipmentSOs = new();

        ids = EquipmentManager.Instance.GetEquipmentIDsByRaity(targetRaity);

        foreach (int id in ids)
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

        foreach(EquipmentSO equipment in equipmentSOs)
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
                EventManager.Instance.OnWeaponDetailEvent(wpcUI.weaponID, wpcUI.raity);
            });
        }
    }
}
