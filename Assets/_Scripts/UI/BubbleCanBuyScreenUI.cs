using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BubbleCanBuyScreenUI : MonoBehaviour
{
    public Trait trait;

    public Transform moveTrans;
    public TextMeshProUGUI title;
    public TextMeshProUGUI desc;

    public Image icon;
    public TextMeshProUGUI iconText;

    public void Close()
    {
        UIController.Instance.RemoveScreen();
    }

    public void Buy()
    {
        EventManager.Instance.OnTraitBuyEvent(trait);
    }
}
