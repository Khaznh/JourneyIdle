using TMPro;
using UnityEngine;

public class ShopScreenUI : MonoBehaviour
{
    [SerializeField] private Transform contentT;

    [SerializeField] private TextMeshProUGUI legendDescText;
    [SerializeField] private TextMeshProUGUI epicDescText;
    [SerializeField] private TextMeshProUGUI rareDescText;

    private void OnEnable()
    {
        SetUpLengthForContent();
    }

    private void Update()
    {
        legendDescText.text = $"Get <color=#D95EFF>Epic</color> equipment in {ShopManager.Instance.preEasyPity - ShopManager.Instance.playerPrePity} opens";
        epicDescText.text = $"Get <color=#D95EFF>Epic</color> equipment in {ShopManager.Instance.epicPity - ShopManager.Instance.playerEpicPity} opens";
        rareDescText.text = $"Get <color=#45E068>Uncommon</color> equipment in {ShopManager.Instance.rarePity - ShopManager.Instance.playerRarePity} opens";
    }



    private void SetUpLengthForContent()
    {
        GameObject lastGO = contentT.transform.GetChild(contentT.childCount - 1).gameObject;

        float height = lastGO.GetComponent<RectTransform>().anchoredPosition.y;

        contentT.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, -height);
    }
}
