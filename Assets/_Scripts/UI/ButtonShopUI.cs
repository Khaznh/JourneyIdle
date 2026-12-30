using UnityEngine;

public class ButtonShopUI : MonoBehaviour
{
    public BuyType buyType;
    public ChestType chestType;

    public void BuyChest()
    {
        EventManager.Instance.OnBuyChestEvent(buyType, chestType);
    }

    public void FreeChest()
    {
        EventManager.Instance.OnBuyFreeChestEvent();
    }

    public void BuyChestBuyKey()
    {
        EventManager.Instance.OnBuyChestByKeyEvent(chestType);
    }
}
