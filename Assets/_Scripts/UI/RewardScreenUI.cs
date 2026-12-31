using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardScreenUI : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI chapterText;
    public TextMeshProUGUI descText;
    public Transform buttonSpawnTransform;
    public Transform rewardBoxTransform;

    public GameObject coinPre;
    public GameObject gemPre;

    public GameObject avaiableButton;
    public GameObject unavaiableButton;

    public void OnEnable()
    {
        Init();
    }

    private void Init()
    {
        Reward currentReward = null;

        foreach (Reward reward in RewardManager.Instance.chapterRewardSO.rewards)
        {
            if (!reward.isUnlock)
            {
                currentReward = reward;
                break;

            }
        }

        if (currentReward == null)
        {
            currentReward = RewardManager.Instance.chapterRewardSO.rewards[RewardManager.Instance.chapterRewardSO.rewards.Count - 1];
        }

        titleText.text = currentReward.rewardTitle;
        chapterText.text = $"Chapter {currentReward.chapterNumber}";
        descText.text = currentReward.descText;

        foreach (Transform transform in rewardBoxTransform)
        {
            Destroy(transform.gameObject);
        }

        foreach (RewardType rewardType in currentReward.rewards)
        {
            switch (rewardType.resourceType)
            {
                case ResourceType.Coin:
                    GameObject conIns = Instantiate(coinPre, rewardBoxTransform);
                    conIns.GetComponent<RewardResourceUI>().numberText.text = rewardType.rewardNumber.ToString();
                    break;
                case ResourceType.Gem:
                    GameObject gemIns = Instantiate(gemPre, rewardBoxTransform);
                    gemIns.GetComponent<RewardResourceUI>().numberText.text = rewardType.rewardNumber.ToString();
                    break;
            }
        }

        if (currentReward.isClaimable)
        {
            GameObject buttonClaim = Instantiate(avaiableButton, buttonSpawnTransform);
            buttonClaim.GetComponent<Button>().onClick.AddListener(() =>
            {
                foreach (RewardType rewardType in currentReward.rewards)
                {
                    switch (rewardType.resourceType)
                    {
                        case ResourceType.Coin:
                            ProgessionManager.Instance.gold += rewardType.rewardNumber;
                            EventManager.Instance.OnResourceTypeChangeEvent(ResourceType.Coin);
                            
                            break;
                        case ResourceType.Gem:
                            ProgessionManager.Instance.gem += rewardType.rewardNumber;
                            EventManager.Instance.OnResourceTypeChangeEvent(ResourceType.Gem);
                            break;
                    }
                }

                EventManager.Instance.OnShowRewardResultScreenEvent(currentReward.rewards);
                currentReward.isUnlock = true;
                Init();
            });
        } else
        {
            GameObject buttonUnclaim = Instantiate(unavaiableButton, buttonSpawnTransform);
        }
    }

    public void Close()
    {
        UIController.Instance.RemoveScreen();
    }
}
