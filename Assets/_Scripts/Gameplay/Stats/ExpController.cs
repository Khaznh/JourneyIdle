using UnityEngine;

public class ExpController : Singleton<ExpController>
{
    [SerializeField] private int expMilestone = 6;
    [SerializeField] private int expNeedPerLevel = 5;

    protected override void Awake()
    {
        base.Awake();
        EventManager.Instance.OnExpGain += HandleExpGain;
    }

    private void HandleExpGain(int expGain)
    {

    }
}
