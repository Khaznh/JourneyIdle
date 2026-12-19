using UnityEngine;

public class PlayerSkin : MonoBehaviour
{
    [SerializeField] private SpriteRenderer axeSprite;
    [SerializeField] private SpriteRenderer bluntSprite;
    [SerializeField] private SpriteRenderer swordSprite;
    [SerializeField] private SpriteRenderer spearSprite;

    [SerializeField] private SpriteRenderer helmetSprite;
    [SerializeField] private SpriteRenderer ammorSprite;

    [SerializeField] private Sprite defaultWeapon;
    [SerializeField] private Sprite defaultHelmet;
    [SerializeField] private Sprite defaultAmmor;

    public void ChangeSkin(Sprite spriteName, EquipmentType equipmentType)
    {
        if (equipmentType == EquipmentType.None)
        {
            return;
        }

        switch (equipmentType)
        {
            case EquipmentType.Ammor:
                if (spriteName == null)
                {
                    ammorSprite.sprite = defaultAmmor;
                    break;
                }

                ammorSprite.sprite = spriteName;
                break;
            case EquipmentType.Helmet:
                if (spriteName == null)
                {
                    helmetSprite.sprite = defaultHelmet;
                    break;
                }

                helmetSprite.sprite = spriteName;
                break;
            case EquipmentType.Weapon:
                if (spriteName == null)
                {
                    axeSprite.gameObject.SetActive(false);
                    spearSprite.gameObject.SetActive(false);
                    swordSprite.gameObject.SetActive(false);
                    bluntSprite.gameObject.SetActive(true);
                    bluntSprite.sprite = defaultWeapon;
                    break;
                }

                SpriteRenderer temp = ChooseWeaponSp(spriteName);
                if (temp == null)
                {
                    return;
                } 

                temp.sprite = spriteName;
                break;
        }
    }

    private SpriteRenderer ChooseWeaponSp(Sprite name)
    {
        if (name.name.Contains("Sword"))
        {
            bluntSprite.gameObject.SetActive(false);
            axeSprite.gameObject.SetActive(false);
            spearSprite.gameObject.SetActive(false);
            swordSprite.gameObject.SetActive(true);
            return swordSprite;
        }

        if (name.name.Contains("Blunt"))
        {
            axeSprite.gameObject.SetActive(false);
            spearSprite.gameObject.SetActive(false);
            swordSprite.gameObject.SetActive(false);
            bluntSprite.gameObject.SetActive(true);
            return bluntSprite;
        }

        if (name.name.Contains("Axe"))
        {
            bluntSprite.gameObject.SetActive(false);
            swordSprite.gameObject.SetActive(false);
            spearSprite.gameObject.SetActive(false);
            axeSprite.gameObject.SetActive(true);
            return axeSprite;
        }

        if (name.name.Contains("Spear"))
        {
            bluntSprite.gameObject.SetActive(false);
            swordSprite.gameObject.SetActive(false);
            axeSprite.gameObject.SetActive(false);
            spearSprite.gameObject.SetActive(true);
            return spearSprite;
        }

        return null;
    }
}
