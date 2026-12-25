using TMPro;
using UnityEngine;

public class BubbleNorScreenUI : MonoBehaviour
{
    public Transform moveTrans;
    public TextMeshProUGUI title;
    public TextMeshProUGUI desc;

    public void Close()
    {
        UIController.Instance.RemoveScreen();
    }
}
