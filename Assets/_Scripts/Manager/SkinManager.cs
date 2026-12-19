using UnityEngine;

public class SkinManager : Singleton<SkinManager>
{
    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        EventManager.Instance.OnSceneLoad += LoadSkin;
        LoadSkin();
    }

    private void OnDisable()
    {
        EventManager.Instance.OnSceneLoad -= LoadSkin;
    }

    public void LoadSkin()
    {
        PlayerSkin playerSkin = PlayerManager.Instance.playerSkin;
        playerSkin.ChangeSkin(EquipmentManager.Instance.GetEquipmentByID(EquipmentManager.Instance.currentWeapon.equipmentID)?.weaponSprite, EquipmentType.Weapon);
        playerSkin.ChangeSkin(EquipmentManager.Instance.GetEquipmentByID(EquipmentManager.Instance.currentAmmor.equipmentID)?.weaponSprite, EquipmentType.Ammor);
        playerSkin.ChangeSkin(EquipmentManager.Instance.GetEquipmentByID(EquipmentManager.Instance.currentHelmet.equipmentID)?.weaponSprite, EquipmentType.Helmet);
    }
}
