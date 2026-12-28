using UnityEngine;

public class RewardManager : Singleton<RewardManager>
{
    public ChapterRewardSO chapterRewardSO;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }
}
