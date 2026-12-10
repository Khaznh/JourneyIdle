using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class AngelPanelUI : MonoBehaviour
{
    [Header("Normal")]
    [SerializeField] private TextMeshProUGUI statNorText;
    [SerializeField] private TextMeshProUGUI statNorDescText;
    [SerializeField] private Image statNorImg;
    [SerializeField] private Button statNorBtn;

    [Header("Premium")]
    [SerializeField] private TextMeshProUGUI statPreText;
    [SerializeField] private TextMeshProUGUI statPreDescText;
    [SerializeField] private Image statPreImg;
    [SerializeField] private Button statPreBtn;

    [Header("Demo")]
    [SerializeField] private Sprite attackSpr;
    [SerializeField] private Sprite attackSpdSpr;
    [SerializeField] private Sprite critRateSpr;
    [SerializeField] private Sprite critMutlSpr;

    private AngelStats statChange;
    private bool isChoose = false;

    private void OnEnable()
    {
        PickRamdonStat();
    }

    private void PickRamdonStat()
    {
        int index = Random.Range(0, Enum.GetValues(typeof(AngelStats)).Length);
        statChange = (AngelStats)index;
        FixContent();
    }

    private void FixContent()
    {
        switch (statChange)
        {
            case AngelStats.Attack:
                statNorText.text = "Attack";
                statPreText.text = "Attack";
                statNorDescText.text = "Increase crit damage by 10%";
                statPreDescText.text = "Increase crit damage by 25%";
                statNorImg.sprite = attackSpr;
                statPreImg.sprite = attackSpr;
                break;
            case AngelStats.AttackSpeed:
                statNorText.text = "Attack Speed";
                statPreText.text = "Attack Speed";
                statNorDescText.text = "Increase attack speed by 10%";
                statPreDescText.text = "Increase attack speed by 25%";
                statNorImg.sprite = attackSpdSpr;
                statPreImg.sprite = attackSpdSpr;
                break;
            case AngelStats.CritRate:
                statNorText.text = "Crit Rate";
                statPreText.text = "Crit Rate";
                statNorDescText.text = "Increase crit rate by 10%";
                statPreDescText.text = "Increase crit rate by 25%";
                statNorImg.sprite = critRateSpr;
                statPreImg.sprite = critRateSpr;
                break;
            case AngelStats.CritMulti:
                statNorText.text = "Crit Damage";
                statPreText.text = "Crit Damage";
                statNorDescText.text = "Increase crit damage by 10%";
                statPreDescText.text = "Increase crit damage by 25%";
                statNorImg.sprite = critMutlSpr;
                statPreImg.sprite = critMutlSpr;
                break;
        }
        statNorBtn.onClick.AddListener(ChooseNorStat);
        statPreBtn.onClick.AddListener(ChoosePreStat);
    }

    public void ChooseNorStat()
    {
        if (isChoose)
        {
            return;
        }

        switch (statChange)
        {
            case AngelStats.Attack:
                PlayerManager.Instance.playerCombatant.baseStats.bonusAttackIncrease += 10;
                break;
            case AngelStats.CritRate:
                PlayerManager.Instance.playerCombatant.baseStats.bonusCritRate += 10;
                break;
            case AngelStats.CritMulti:
                PlayerManager.Instance.playerCombatant.baseStats.bonusCritMultiplier += 10;
                break;
            case AngelStats.AttackSpeed:
                PlayerManager.Instance.playerCombatant.baseStats.attackSpeedIncrease += 10;
                break;
        }
        isChoose = true;
        EventManager.Instance.OnEncounterEndEvent();
        EventManager.Instance.OnAngelEvent();
        Destroy(gameObject);
    }

    public void ChoosePreStat()
    {
        if (isChoose)
        {
            return;
        }

        // Quang cao

        switch (statChange)
        {
            case AngelStats.Attack:
                PlayerManager.Instance.playerCombatant.baseStats.bonusAttackIncrease += 25;
                break;
            case AngelStats.CritRate:
                PlayerManager.Instance.playerCombatant.baseStats.bonusCritRate += 25;
                break;
            case AngelStats.CritMulti:
                PlayerManager.Instance.playerCombatant.baseStats.bonusCritMultiplier += 25;
                break;
            case AngelStats.AttackSpeed:
                PlayerManager.Instance.playerCombatant.baseStats.attackSpeedIncrease += 25;
                break;
        }
        isChoose = true;
        EventManager.Instance.OnEncounterEndEvent();
        EventManager.Instance.OnAngelEvent();
        Destroy(gameObject);
    }
}

public enum AngelStats
{
    Attack,
    AttackSpeed,
    CritRate,
    CritMulti
} 