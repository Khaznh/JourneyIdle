using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Reward")]
public class ChapterRewardSO : ScriptableObject
{
    public List<Reward> rewards;
}

[Serializable]
public class Reward
{
    public string rewardTitle;
    public int chapterNumber;
    public string descText;
    public List<RewardType> rewards;

    public bool isClaimable = false;
    public bool isUnlock;
}

[Serializable]
public class RewardType
{
    public ResourceType resourceType;
    public int rewardNumber;
}
