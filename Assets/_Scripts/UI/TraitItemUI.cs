using UnityEngine;
using UnityEngine.UI;

public class TraitItemUI : MonoBehaviour
{
    public Trait trait;

    public Image bg;
    public Image innerBorder;
    public Image icon;

    public Button traitButton;

    [SerializeField] private Color lockBG;
    [SerializeField] private Color lockInnerBG;
    [SerializeField] private Color lockIcon;

    [SerializeField] private Color unlockBG;
    [SerializeField] private Color unlockInnerIcon;
    [SerializeField] private Color unlockIcon;

    public void OnEnable()
    {
        traitButton = gameObject.GetComponent<Button>();
        traitButton.onClick.AddListener(() => Click());
    }

    public void Click()
    {
        EventManager.Instance.OnTraitDetailEvent(trait);
    }

    public void Spawn(bool isUnlocked)
    {
        if (isUnlocked)
        {
            Unlock();
            return;
        }

        Lock();
    }

    public void Unlock()
    {
        bg.color = unlockBG;
        innerBorder.color = unlockInnerIcon;
        icon.color = unlockIcon;
    }

    public void Lock()
    {
        bg.color = lockBG;
        innerBorder.color = lockInnerBG;
        icon.color = lockIcon;
    }
}
