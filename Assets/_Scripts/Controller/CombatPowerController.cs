using DG.Tweening;
using TMPro;
using UnityEngine;

public class CombatPowerController : Singleton<Combatant>
{
    [SerializeField] private TextMeshProUGUI combatPointText;

    private void Update()
    {
        combatPointText.text = (PlayerManager.Instance.playerStats.GetHealth() + PlayerManager.Instance.playerStats.GetAttack() + PlayerManager.Instance.playerStats.GetDefense()).ToString();
    }
}
