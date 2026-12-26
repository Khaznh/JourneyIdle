using UnityEngine;

[CreateAssetMenu(menuName = "Equipment/Effect/OnKillPlusATK")]
public class OnKillPlusATK : EquipmentEffect
{
    public int atkPlus = 1;

    public override void Apply()
    {
        base.Apply();

        EventManager.Instance.OnKillEnemy += AppleEffect;
    }

    public override void Clear()
    {
        base.Clear();

        EventManager.Instance.OnKillEnemy -= AppleEffect;
    }

    private void AppleEffect()
    {
        PlayerManager.Instance.playerStats.equipmentAttackIncrease += atkPlus;
        EventManager.Instance.OnStatChangeDuringGameEvent();
    }
}
