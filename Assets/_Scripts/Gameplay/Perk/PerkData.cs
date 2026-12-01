using UnityEngine;

public class PerkData : MonoBehaviour
{
    public string displayName;
    [TextArea] public string description;
    public Sprite icon;
    public PerkRarity rarity;
}

public enum PerkRarity
{
    Common,
    Epic,
    Legendary,
    Mythic
}
