using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingBarUI : MonoBehaviour
{
    [SerializeField] private Image fillAmount;
    [SerializeField] private Image fillHighlightAmount;

    [Header("Tween Durations")]
    [SerializeField] private float firstFillDuration = 0.2f;
    [SerializeField] private float secondFillDuration = 0.4f;
    [SerializeField] private float thirdFillDuration = 1f;

    private Sequence loadingSequence;

    private void Start()
    {
        StartLoading();
    }

    public void StartLoading()
    {
        loadingSequence?.Kill();

        fillAmount.fillAmount = 0f;
        if (fillHighlightAmount != null)
        {
            fillHighlightAmount.fillAmount = 0f;
        }

        loadingSequence = DOTween.Sequence()
            .AppendInterval(1f)
            .Append(fillAmount.DOFillAmount(0.2f, firstFillDuration).SetEase(Ease.OutQuad))
            .AppendInterval(1f)
            .Append(fillAmount.DOFillAmount(0.4f, secondFillDuration).SetEase(Ease.OutQuad))
            .AppendInterval(1f)
            .Append(fillAmount.DOFillAmount(1f, thirdFillDuration).SetEase(Ease.InOutQuad))
            .OnUpdate(() =>
            {
                if (fillHighlightAmount != null)
                {
                    fillHighlightAmount.fillAmount = fillAmount.fillAmount;
                }
            })
            .OnComplete(() =>
            {
                SceneManager.LoadScene("MenuScene");
            });
    }
}
