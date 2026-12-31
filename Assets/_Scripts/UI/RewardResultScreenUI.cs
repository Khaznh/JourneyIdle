using System.Collections.Generic;
using UnityEngine;

public class RewardResultScreenUI : MonoBehaviour
{
    public Transform content;

    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private GameObject gemPrefab;
    [SerializeField] private GameObject rareKeyPrefab;
    [SerializeField] private GameObject epicKeyPrefab;

    public void Init(List<RewardType> rewardTypes)
    {
        foreach (RewardType type in rewardTypes)
        {
            switch (type.resourceType)
            {
                case ResourceType.Gem:
                    GameObject gemins = Instantiate(gemPrefab, content);
                    gemins.GetComponent<RewardResourceUI>().numberText.text = type.rewardNumber.ToString();
                    break;
                case ResourceType.Coin:
                    GameObject coinins = Instantiate(coinPrefab, content);
                    coinins.GetComponent<RewardResourceUI>().numberText.text = type.rewardNumber.ToString();
                    break;
                case ResourceType.EpicKey:
                    GameObject epicKeyIns = Instantiate(epicKeyPrefab, content);
                    epicKeyIns.GetComponent<RewardResourceUI>().numberText.text = type.rewardNumber.ToString();
                    break;
                case ResourceType.RareKey:
                    GameObject rareKeyIns = Instantiate(rareKeyPrefab, content);
                    rareKeyIns.GetComponent<RewardResourceUI>().numberText.text = type.rewardNumber.ToString();
                    break;
            }
        }
    }

    public void Close()
    {
        UIController.Instance.RemoveScreen();
    }
}
