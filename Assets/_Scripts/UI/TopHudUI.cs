using TMPro;
using UnityEngine;

public class TopHudUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI gemText;

    private void Update()
    {
        coinText.text = ProgessionManager.Instance.gold.ToString();
        gemText.text = ProgessionManager.Instance.gem.ToString();
    }

    public void AddCoin()
    {
        EventManager.Instance.OnMenuUIClickEvent(MenuType.Shop);
    }
}
