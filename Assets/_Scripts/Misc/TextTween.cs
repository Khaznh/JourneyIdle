using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class TextTween : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private TextMeshProUGUI text;

    [Header("Rise & Grow")]
    [SerializeField] private float startScale = 0.3f;
    [SerializeField] private float endScale = 1.2f;
    [SerializeField] private float riseHeight = 1.5f;
    [SerializeField] private float riseDuration = 0.45f;
    [SerializeField] private float randomX = 0.3f;

    [Header("Hold")]
    [SerializeField] private float holdDuration = 0.35f;

    [Header("Fade Out")]
    [SerializeField] private float fadeDuration = 0.25f;
    [SerializeField] private float fadeRise = 0.3f;

    private DG.Tweening.Sequence seq;

    public void PlayNormalInfo(int damage, bool isMiss)
    {
        seq?.Kill();

        if (isMiss)
        {
            text.text = "Miss";
        }
        else
        {
            text.text = damage.ToString();
        }

        text.alpha = 1f;

        transform.localScale = Vector3.one * startScale;

        Vector3 startPos = transform.position + new Vector3(Random.Range(-randomX, randomX), 0f, 0f);
        transform.position = startPos;
        Vector3 topPos = startPos + Vector3.up * riseHeight;

        seq = DOTween.Sequence();

        seq.Append(transform.DOMove(topPos, riseDuration).SetEase(Ease.OutCubic));
        seq.Join(transform.DOScale(endScale, riseDuration).SetEase(Ease.OutBack, 1.2f));

        seq.AppendInterval(holdDuration);

        seq.Append(DOTween.To(() => text.alpha, a => text.alpha = a, 0f, fadeDuration).SetEase(Ease.Linear));
        seq.Join(transform.DOMove(topPos + Vector3.up * fadeRise, fadeDuration).SetEase(Ease.InQuad));

        seq.OnComplete(OnFinished);
    }

    public void PlayCritInfo(int damage)
    {
        seq?.Kill();
        text.text = damage.ToString();
        text.alpha = 1f;
        transform.localScale = Vector3.one * startScale;
        Vector3 startPos = transform.position + new Vector3(Random.Range(-randomX, randomX), 0f, 0f);
        transform.position = startPos;
        Vector3 topPos = startPos + Vector3.up * riseHeight;
        seq = DOTween.Sequence();
        seq.Append(transform.DOMove(topPos, riseDuration).SetEase(Ease.OutCubic));
        seq.Join(transform.DOScale(endScale, riseDuration).SetEase(Ease.OutBack, 1.2f));
        seq.AppendInterval(holdDuration);
        seq.Append(DOTween.To(() => text.alpha, a => text.alpha = a, 0f, fadeDuration).SetEase(Ease.Linear));
        seq.Join(transform.DOMove(topPos + Vector3.up * fadeRise, fadeDuration).SetEase(Ease.InQuad));
        seq.OnComplete(OnFinished);
    }

    private void OnFinished()
    {
        Destroy(transform.gameObject);
    }

    private void OnDestroy()
    {
        seq?.Kill();
    }
}
