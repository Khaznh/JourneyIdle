using UnityEngine;

public class ShopChestUI : MonoBehaviour
{
    public ChestType chestType;

    public GameObject ytButton;
    public GameObject payButton;

    public GameObject freeRareButton;
    public GameObject keyRareButton;
    public GameObject keyEpicButton;

    private void Update()
    {
        ChestBehavior();
    }

    private void ChestBehavior()
    {
        switch (chestType)
        {
            case ChestType.Rare:
                if (ShopManager.Instance.canGetChestFree)
                {
                    ytButton.SetActive(false);
                    payButton.SetActive(false);
                    keyRareButton.SetActive(false);
                    freeRareButton.SetActive(true);
                    return;
                }

                if (ProgessionManager.Instance.rareKey > 0)
                {
                    ytButton.SetActive(false);
                    payButton.SetActive(false);
                    freeRareButton.SetActive(false);
                    keyRareButton.SetActive(true);
                    return;
                }

                ytButton.SetActive(true);
                payButton.SetActive(true);
                freeRareButton.SetActive(false);
                keyRareButton.SetActive(false);
                break;
            case ChestType.Epic:
                if (ProgessionManager.Instance.epicKey > 0)
                {
                    ytButton.SetActive(false);
                    payButton.SetActive(false);
                    keyEpicButton.SetActive(true);
                    return;
                }

                ytButton.SetActive(true);
                payButton.SetActive(true);
                keyEpicButton.SetActive(false);
                break;
        }
    }
}
