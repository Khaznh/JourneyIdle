using TMPro;
using UnityEngine;

public class GameStatsUI : MonoBehaviour
{
    [SerializeField] private StatType uiStat;
    [SerializeField] private TextMeshProUGUI uiText;

    private void OnEnable()
    {
        EventManager.Instance.OnPerkAdded += PerkAdd;
        EventManager.Instance.OnStatChangeDuringGame += ShowData;
        EventManager.Instance.OnAngel += Angel;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnPerkAdded -= PerkAdd;
        EventManager.Instance.OnStatChangeDuringGame -= ShowData;
        EventManager.Instance.OnAngel -= Angel;
    }

    private void Start()
    {
        ShowData(PlayerManager.Instance.playerCombatant);
    }

    private void PerkAdd(string perkName, Combatant combatant)
    {
        ShowData(combatant);
    }

    private void Angel()
    {
        ShowData(PlayerManager.Instance.playerCombatant);
    }

    private void ShowData()
    {
        ShowData(PlayerManager.Instance.playerCombatant);
    }

    private void ShowData(Combatant combatant)
    {
        switch (uiStat)
        {
            case StatType.Attack:
                uiText.text = combatant.baseStats.GetAttack().ToString();
                break;
            case StatType.Defense:
                uiText.text = combatant.baseStats.GetDefense().ToString();
                break;
            case StatType.AttackSpeed:
                float atkSpeed = combatant.baseStats.GetAttackSpeed();
                float interval = atkSpeed > 0f ? 1f / atkSpeed : 0f;
                uiText.text = interval.ToString("F2") + "/s";
                break;
            case StatType.EvadeRate:
                uiText.text = combatant.baseStats.GetEvadeRate().ToString() + "%";
                break;
            case StatType.CounterRate:
                uiText.text = combatant.baseStats.GetCounterRate().ToString() + "%";
                break;
            case StatType.CritRate:
                uiText.text = combatant.baseStats.GetCritRate().ToString() + "%";
                break;
            case StatType.CritMultiplier:
                uiText.text = combatant.baseStats.GetCritMultiplier().ToString() + "%";
                break;
            case StatType.LifeSteal:
                uiText.text = combatant.baseStats.GetLifeSteal().ToString() + "%";
                break;
        }
    }
}
