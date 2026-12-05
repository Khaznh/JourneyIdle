using DG.Tweening.Core.Easing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PerkItem : MonoBehaviour
{
    public PerkData perkData;

    public TextMeshProUGUI rarityText;
    public TextMeshProUGUI descText;
    public Image icon;

    [SerializeField] private Button button;

    public void Init(PerkData perkData)
    {
        this.perkData = perkData;
        rarityText.text = perkData.rarity.ToString();
        descText.text = perkData.description;
        icon.sprite = perkData.icon;
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    public void OnClick()
    {
        EventManager.Instance.OnChoosePerkEvent(perkData.displayName, PlayerManager.Instance.playerCombatant);
        UIController.Instance.RemoveScreen();
    }
}
