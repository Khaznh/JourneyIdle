using UnityEngine;

public class MoreScreenUI : MonoBehaviour
{
    public void Close()
    {
        UIController.Instance.RemoveScreen();
    }
}
