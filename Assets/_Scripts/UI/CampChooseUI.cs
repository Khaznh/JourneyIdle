using DG.Tweening;
using UnityEngine;

public class CampChooseUI : MonoBehaviour
{
    [SerializeField] private float targetPosY = 978f;
    [SerializeField] private float startPosY = 654f;
    [SerializeField] private float duration = 0.3f;

    private bool isChoosen = false;
    private RectTransform rectTransform;

    private void OnEnable()
    {
        rectTransform = GetComponent<RectTransform>();
        rectTransform.anchoredPosition = new Vector2(0, startPosY);
        OpenUI();
    }

    private void OpenUI()
    {
        rectTransform.DOKill();

        Vector2 currentPos = rectTransform.anchoredPosition;
        currentPos.y = startPosY;
        rectTransform.anchoredPosition = currentPos;

        rectTransform.DOAnchorPosY(targetPosY, duration).SetEase(Ease.OutCubic);
    }

    private void CloseUI()
    {
        rectTransform.DOKill();

        Vector2 currentPos = rectTransform.anchoredPosition;
        currentPos.y = targetPosY;
        rectTransform.anchoredPosition = currentPos;

        rectTransform.DOAnchorPosY(startPosY, duration).SetEase(Ease.OutCubic).OnComplete(() =>
        {
            EventManager.Instance.OnEncounterEndEvent();
            Destroy(gameObject);
        });
    }

    public void ChooseBoth()
    {
        if (isChoosen)
        {
            return;
        }
        // Quang cao

        EventManager.Instance.OnHealEvent(PlayerManager.Instance.playerCombatant, 30);
        EventManager.Instance.OnExpGainEvent(12);
        CloseUI();
        isChoosen = true;
    }

    public void ChooseHeal()
    {
        if (isChoosen)
        {
            return;
        }

        EventManager.Instance.OnHealEvent(PlayerManager.Instance.playerCombatant, 30);
        CloseUI();
        isChoosen = true;
    }

    public void ChooseExp()
    {
        if (isChoosen)
        {
            return;
        }

        EventManager.Instance.OnExpGainEvent(12);
        CloseUI();
        isChoosen = true;
    }
}
