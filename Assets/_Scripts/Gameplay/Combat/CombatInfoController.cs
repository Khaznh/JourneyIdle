using DG.Tweening;
using UnityEngine;

public class CombatInfoController : MonoBehaviour
{
    [SerializeField] private GameObject normalInfoPrefab;
    [SerializeField] private GameObject criticalInfoPrefab;

    private void OnEnable()
    {
        EventManager.Instance.OnShowCombatDamage += ShowInfo;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnShowCombatDamage -= ShowInfo;
    }

    private void ShowInfo(Combatant combatant, int damage, bool isCrit, bool isMiss)
    {
        if (isCrit && !isMiss)
        {
            ShowCritInfo(combatant, damage);
        }
        else
        {
            ShowNormalInfo(combatant, damage, isMiss);
        }
    }

    private void ShowNormalInfo(Combatant combatant, int damage, bool isMiss)
    {
        GameObject normalInfo = Instantiate(normalInfoPrefab, GetSpawnPointForInfo(combatant.transform), Quaternion.identity, transform);
        normalInfo.GetComponent<TextTween>().PlayNormalInfo(damage, isMiss);
    }

    private void ShowCritInfo(Combatant combatant, int damage)
    {
        GameObject critInfo = Instantiate(criticalInfoPrefab, GetSpawnPointForInfo(combatant.transform), Quaternion.identity, transform);
        critInfo.GetComponent<TextTween>().PlayCritInfo(damage);
    }

    private Vector2 GetSpawnPointForInfo(Transform combatantTranform)
    {
        Vector2 distanceTransform = new Vector2(combatantTranform.position.x, combatantTranform.position.y) + new Vector2(0, 0.7f);

        return Camera.main.WorldToScreenPoint(distanceTransform);
    }
}
