using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class EquipmentDetailUI : MonoBehaviour
{
    protected EquipmentSO currentEquipment;
    protected EquipmentRaity currentEquipmentRaity;

    [Header("FrameItem")]
    [SerializeField] private GameObject frameCommon;
    [SerializeField] private GameObject frameUncommon;
    [SerializeField] private GameObject frameRare;
    [SerializeField] private GameObject frameEpic;
    [SerializeField] private GameObject frameLeg;
    [SerializeField] private GameObject frameMythic;

    [SerializeField] private Sprite weaponType;
    [SerializeField] private Sprite ammorType;
    [SerializeField] private Sprite helmetType;
    [SerializeField] private Sprite shieldType;
    [SerializeField] private Sprite subItemType;

    [SerializeField] private Transform spawnTransform;
    [SerializeField] private TextMeshProUGUI textType;

    [Header("Stats")]
    [SerializeField] private GameObject stat;
    [SerializeField] private GameObject twoStat;

    [SerializeField] private Transform statTransform;

    [Header("Effect")]
    [SerializeField] private Sprite lockSpr;
    [SerializeField] private Sprite unlockSpr;

    [SerializeField] private Image uncommonImg;
    [SerializeField] private Image rareImg;
    [SerializeField] private Image epicImg;
    [SerializeField] private Image legImg;
    [SerializeField] private Image mythicImg;

    [SerializeField] private TextMeshProUGUI uncommonText;
    [SerializeField] private TextMeshProUGUI rareText;
    [SerializeField] private TextMeshProUGUI epicText;
    [SerializeField] private TextMeshProUGUI legText;
    [SerializeField] private TextMeshProUGUI mythicText;

    [Header("Label")]
    [SerializeField] private Image bg;
    [SerializeField] private Image deco;
    [SerializeField] private TextMeshProUGUI labelTxt;

    [SerializeField] private Color commonBG;
    [SerializeField] private Color commonDeco;
    [SerializeField] private Color uncommonBG;
    [SerializeField] private Color uncommonDeco;
    [SerializeField] private Color rareBG;
    [SerializeField] private Color rareDeco;
    [SerializeField] private Color epicBG;
    [SerializeField] private Color epicDeco;
    [SerializeField] private Color legBG;
    [SerializeField] private Color legDeco;
    [SerializeField] private Color mythicBG;
    [SerializeField] private Color mythicDeco;

    [SerializeField] private GameObject equipBtn;
    [SerializeField] private GameObject unequipBtn;
    [SerializeField] private GameObject replaceBtn;

    public void Init(int id, EquipmentRaity equipmentRaity, bool isEquip)
    {
        currentEquipment = EquipmentManager.Instance.GetEquipmentByID(id);
        currentEquipmentRaity = equipmentRaity;

        SpawnStat(currentEquipment.statChanges);
        SpawnFrame();
        SpawnEff();
        ChangeLabel();

        if (isEquip && !EquipmentManager.Instance.IsCurrentEquipmentEquiped(currentEquipment.equipmentType))
        {
            equipBtn.SetActive(true);
        } 
        else if (isEquip && EquipmentManager.Instance.IsCurrentEquipmentEquiped(currentEquipment.equipmentType))
        {
            replaceBtn.SetActive(true);
        }
        else
        {
            unequipBtn.SetActive(true);
        }
    }

    private void SpawnEff()
    {
        SetEffectLockState(uncommonImg, EquipmentRaity.Uncommon, currentEquipmentRaity);
        SetEffectLockState(rareImg, EquipmentRaity.Rare, currentEquipmentRaity);
        SetEffectLockState(epicImg, EquipmentRaity.Epic, currentEquipmentRaity);
        SetEffectLockState(legImg, EquipmentRaity.Legendary, currentEquipmentRaity);
        SetEffectLockState(mythicImg, EquipmentRaity.Mythic, currentEquipmentRaity);

        foreach (var eff in currentEquipment.equipmentEffects)
        {
            switch (eff.raity)
            {
                case EquipmentRaity.Uncommon:
                    uncommonText.text = eff.effect.description;
                    break;
                case EquipmentRaity.Rare:
                    rareText.text = eff.effect.description;
                    break;
                case EquipmentRaity.Epic:
                    epicText.text = eff.effect.description;
                    break;
                case EquipmentRaity.Legendary:
                    legText.text = eff.effect.description;
                    break;
                case EquipmentRaity.Mythic:
                    mythicText.text = eff.effect.description;
                    break;
            }
        }
    }

    private void SpawnFrame()
    {
        GameObject prefabUse;

        switch (currentEquipmentRaity)
        {
            case EquipmentRaity.Common:
                prefabUse = frameCommon;
                break;
            case EquipmentRaity.Uncommon:
                prefabUse = frameUncommon;
                break;
            case EquipmentRaity.Rare:
                prefabUse = frameRare;
                break;
            case EquipmentRaity.Epic:
                prefabUse = frameEpic;
                break;
            case EquipmentRaity.Legendary:
                prefabUse = frameLeg;
                break;
            case EquipmentRaity.Mythic:
                prefabUse = frameMythic;
                break;
            case EquipmentRaity.None:
            default:
                Debug.LogWarning($"Why there is Raity None");
                return;
        }

        GameObject ins = Instantiate(prefabUse, spawnTransform);

        if (ins.TryGetComponent(out Button but))
        {
            Destroy(but);
        }

        WeaponCellUI wpcUI = ins.GetComponent<WeaponCellUI>();
        wpcUI.weaponIcon.sprite = currentEquipment.equipmentIcon;

        switch (currentEquipment.equipmentType)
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
                break;
        }

        textType.text = currentEquipment.equipmentType.ToString();
    }

    private void SpawnStat(List<StatChanges> currentStatChanges)
    {
        List<ListStat> listStatChanges = new();
        foreach (var change in currentStatChanges)
        {
            if (change.raity == currentEquipmentRaity)
            {
                listStatChanges = change.listStatChanges;
            }
        }

        if (listStatChanges.Count > 1)
        {
            GameObject twoIns = Instantiate(twoStat, statTransform);
            TwoStatEquipmentDetail twoStatDetail = twoIns.GetComponent<TwoStatEquipmentDetail>();

            switch (listStatChanges[0].type)
            {
                case StatType.Health:
                    twoStatDetail.stat1.text = "HP";
                    break;
                case StatType.Attack:
                    twoStatDetail.stat1.text = "ATK";
                    break;
                case StatType.Defense:
                    twoStatDetail.stat1.text = "DEF";
                    break;
            }
            twoStatDetail.stat1Increase.text = "+" + listStatChanges[0].number;

            switch (listStatChanges[1].type)
            {
                case StatType.Health:
                    twoStatDetail.stat2.text = "HP";
                    break;
                case StatType.Attack:
                    twoStatDetail.stat2.text = "ATK";
                    break;
                case StatType.Defense:
                    twoStatDetail.stat2.text = "DEF";
                    break;
            }
            twoStatDetail.stat2Increase.text = "+" + listStatChanges[1].number;
        }
        else
        {
            GameObject ins = Instantiate(stat, statTransform);
            StatEquipmentDetail statEquipmentDetail = ins.GetComponent<StatEquipmentDetail>();
            switch (listStatChanges[0].type)
            {
                case StatType.Health:
                    statEquipmentDetail.stat.text = "HP";
                    break;
                case StatType.Attack:
                    statEquipmentDetail.stat.text = "ATK";
                    break;
                case StatType.Defense:
                    statEquipmentDetail.stat.text = "DEF";
                    break;
            }
            statEquipmentDetail.statIncrease.text = "+" + listStatChanges[0].number;
        }


    }

    private void SetEffectLockState(Image targetImg, EquipmentRaity requiredRaity, EquipmentRaity currentRaity)
    {
        targetImg.sprite = currentRaity >= requiredRaity ? unlockSpr : lockSpr;
    }

    private void ChangeLabel()
    {
        switch (currentEquipmentRaity)
        {
            case EquipmentRaity.Common:
                bg.color = commonBG;
                deco.color = commonDeco;
                labelTxt.text = "Common";
                break;
            case EquipmentRaity.Uncommon:
                bg.color = uncommonBG;
                deco.color = uncommonDeco;
                labelTxt.text = "Uncommon";
                break;
            case EquipmentRaity.Rare:
                bg.color = rareBG;
                deco.color = rareDeco;
                labelTxt.text = "Rare";
                break;
            case EquipmentRaity.Epic:
                bg.color = epicBG;
                deco.color = epicDeco;
                labelTxt.text = "Epic";
                break;
            case EquipmentRaity.Legendary:
                bg.color = legBG;
                deco.color = legDeco;
                labelTxt.text = "Legendary";
                break;
            case EquipmentRaity.Mythic:
                bg.color = mythicBG;
                deco.color = mythicDeco;
                labelTxt.text = "Mythic";
                break;
        }
    }

    public void Close()
    {
        UIController.Instance.RemoveScreen();
    }

    public void Equip()
    {
        EquipmentManager.Instance.ChangeCurrentEquipments(currentEquipment.id, currentEquipmentRaity);
        Close();
    }

    public void Unequip()
    {
        EquipmentManager.Instance.RemoveCurrentEquipments(currentEquipment.id, currentEquipmentRaity);
        Close();
    }

    public void Replace()
    {
        EquipmentManager.Instance.ReplaceEquipment(currentEquipment.id, currentEquipmentRaity);
        Close();
    }
}
