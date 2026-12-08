using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Image fillImage;

    [SerializeField] private float fillDuration = 0.35f;
    private Coroutine fillCoroutine;
    private int displayedHealth;

    private void OnEnable()
    {
        EventManager.Instance.OnHealthChange += UpdateHealthBar;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnHealthChange -= UpdateHealthBar;
    }

    private void UpdateHealthBar(Combatant combatant, float currentHealth, float maxHealth)
    {
        if (combatant.combatantType != CombatantType.Player)
        {
            return;
        }

        float targetFill = Mathf.Clamp01(currentHealth / maxHealth);
        int targetHealth = Mathf.CeilToInt(currentHealth);
        int targetMaxHealth = Mathf.CeilToInt(maxHealth);

        fillImage.DOKill();
        fillImage.DOFillAmount(targetFill, fillDuration)
                 .SetEase(Ease.OutCubic)
                 .SetUpdate(true);

        this.DOKill();
        DOVirtual.Int(displayedHealth, targetHealth, fillDuration, value =>
        {
            displayedHealth = value;
            healthText.text = $"{displayedHealth}/{targetMaxHealth}";
        }).SetEase(Ease.OutCubic).SetUpdate(true).SetTarget(this);
    }
}
