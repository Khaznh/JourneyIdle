using UnityEngine;

public class ShopScreenUI : MonoBehaviour
{
    [SerializeField] private Transform contentT;

    private void OnEnable()
    {
        SetUpLengthForContent();
    }

    private void SetUpLengthForContent()
    {
        GameObject lastGO = contentT.transform.GetChild(contentT.childCount - 1).gameObject;

        float height = lastGO.GetComponent<RectTransform>().anchoredPosition.y;

        contentT.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, -height);
    }

    
}
