using TMPro;
using UnityEngine;

public class BubbleCanNotBuyScreenUI : MonoBehaviour
{
    public Transform moveTrans;
    public TextMeshProUGUI title;
    public TextMeshProUGUI desc;
    public TextMeshProUGUI warning;

    public void Close()
    {
        UIController.Instance.RemoveScreen();
    }
}
