using UnityEngine;

[CreateAssetMenu(menuName = "Game/PerkEff")]
public class PerkEffect : ScriptableObject
{
    public virtual void Apply(Combatant combatant) { }

    public virtual void Clear(Combatant combatant) { }
}
