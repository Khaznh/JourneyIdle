using UnityEngine;

[CreateAssetMenu(menuName = "Equipment/Effect")]
public class EquipmentEffect : ScriptableObject
{
    [TextArea] public string description;

    public virtual void Apply() { }

    public virtual void Clear() { }
}
