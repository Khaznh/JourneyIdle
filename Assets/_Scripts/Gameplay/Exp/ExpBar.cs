using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExpBar : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI expText;
    [SerializeField] private Image fillImage;

    [SerializeField] private float fillDuration = 0.35f;

    private Coroutine fillCoroutine;
    private int displayedExp;

    private void OnEnable()
    {
        EventManager.Instance.OnExpGainUpdateUI += UpdateExpBar;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnExpGainUpdateUI -= UpdateExpBar;
    }

    private void UpdateExpBar(int currentExp, int expNeeded)
    {
        float targetFill = Mathf.Clamp01((float)currentExp / expNeeded);

        fillImage.DOKill();
        fillImage.DOFillAmount(targetFill, fillDuration)
                 .SetEase(Ease.OutCubic)
                 .SetUpdate(true); 

        DOVirtual.Int(displayedExp, currentExp, fillDuration, value =>
        {
            displayedExp = value;
            expText.text = $"{displayedExp}/{expNeeded}";
        }).SetEase(Ease.OutCubic).SetUpdate(true).SetTarget(this);
    }
}
