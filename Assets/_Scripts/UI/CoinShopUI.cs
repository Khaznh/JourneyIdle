using System.Collections.Generic;
using UnityEngine;

public class CoinShopUI : MonoBehaviour
{
    public int coinGain;
    public int gemLost;

    public void Click()
    {
        if (gemLost > ProgessionManager.Instance.gem)
        {
            return;
        }

        ProgessionManager.Instance.gem -= gemLost;
        ProgessionManager.Instance.gold += coinGain;
        EventManager.Instance.OnResourceTypeChangeEvent(ResourceType.Gem);
        EventManager.Instance.OnResourceTypeChangeEvent(ResourceType.Coin);

        List<RewardType> rewardTypes = new();
        rewardTypes.Add(new RewardType
        {
            resourceType = ResourceType.Coin,
            rewardNumber = coinGain
        });

        EventManager.Instance.OnShowRewardResultScreenEvent(rewardTypes);
    }
}
