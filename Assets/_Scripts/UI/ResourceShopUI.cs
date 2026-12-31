using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResourceShopUI : MonoBehaviour
{
    public GameObject vipShow;
    public TextMeshProUGUI priceText;

    public int gemGet = 100;

    public void HandleClick()
    {
        if (ShopManager.Instance.canGetGemFree)
        {
            ProgessionManager.Instance.gem += gemGet;
            EventManager.Instance.OnResourceTypeChangeEvent(ResourceType.Gem);
            List<RewardType> rewardTypes = new();
            rewardTypes.Add(new RewardType
            {
                resourceType = ResourceType.Gem,
                rewardNumber = gemGet
            });

            EventManager.Instance.OnShowRewardResultScreenEvent(rewardTypes);
            EventManager.Instance.OnBuyFreeGemEvent();
            return;
        }
    }

    private void Update()
    {
        HandleVisual();
    }

    private void HandleVisual()
    {
        if (ShopManager.Instance.canGetGemFree)
        {
            vipShow.SetActive(false);
            priceText.text = "Free";

            return;
        }

        vipShow.SetActive(true);
        priceText.text = "$0.99";
    }
}
