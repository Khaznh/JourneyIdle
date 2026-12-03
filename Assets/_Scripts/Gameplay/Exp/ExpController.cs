using UnityEngine;

public class ExpController : Singleton<ExpController>
{
    [Header("Exp Settings")]
    [SerializeField] private int expMilestone = 6;
    [SerializeField] private int expNeedPerLevel = 5;

    [Header("Exp Current Stats")]
    [SerializeField] private int currentExp = 0;
    [SerializeField] private int currentExpNeed;
    [SerializeField] private int currentLevel = 1;

    protected override void Awake()
    {
        base.Awake();
        EventManager.Instance.OnExpGain += HandleExpGain;
        currentExpNeed = expMilestone;
        EventManager.Instance.OnExpGainUpdateUIEvent(currentExp, currentExpNeed);
    }

    protected void OnDestroy()
    {
        EventManager.Instance.OnExpGain -= HandleExpGain;
    }

    private void AddExp(int expGain)
    {
        currentExp += expGain;
        if (currentExp >= currentExpNeed)
        {
            currentExp -= currentExpNeed;
            currentLevel++;
            currentExpNeed += expNeedPerLevel;
            EventManager.Instance.OnLevelUpEvent(currentLevel);
        }

        EventManager.Instance.OnExpGainUpdateUIEvent(currentExp, currentExpNeed);
    }

    private void HandleExpGain(int expGain)
    {
        AddExp(expGain);
    }
}
