using UnityEngine;

public class MenuItemHudUI : MonoBehaviour
{
    public MenuType menuType;

    [Header("UI component")]
    public GameObject focus;
    public GameObject alert;

    public void Click()
    {
        EventManager.Instance.OnMenuUIClickEvent(menuType);
    }

    public void Focus()
    {
        focus.SetActive(true);
    }

    public void Unfocus()
    {
        focus.SetActive(false);
    }

    public void Alert()
    {
        alert.SetActive(true);
    }

    public void Unalert()
    {
        focus.SetActive(false);
    }
}
