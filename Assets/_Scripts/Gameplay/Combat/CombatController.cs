using System;
using UnityEngine;

public class CombatController : Singleton<CombatController>
{
    public void Attack(Combatant attacker)
    {
        float attackSpeed = attacker.baseStats.GetAttackSpeed();
        if (attackSpeed <= 0f) return;

        Animator anim = attacker.combatantAnimator;

        float clipLength = GetClipLength(anim, "Attack");
        float speedMultiplier = clipLength * attackSpeed;
        anim.SetFloat("AniSpeed", speedMultiplier);
        anim.Play("Attack", 0, 0f);
    }

    public void CalcDamage(Combatant attacker, Combatant defender, Animator anim)
    {
        float evade = UnityEngine.Random.Range(0, 100f);
        if (evade < defender.baseStats.GetEvadeRate())
        {
            Debug.Log(defender.name + " evaded the attack!");
            return;
        }

        float attackValue = attacker.baseStats.GetAttack();

        float crit = UnityEngine.Random.Range(0, 100f);
        if (crit < attacker.baseStats.GetCritRate())
        {
            attackValue = attackValue * (attacker.baseStats.GetCritMultiplier() / 100);
        }

        double attackPercenAfterDefValue = Math.Floor((attackValue * 100) / (100 + defender.baseStats.GetDefense()));

        defender.TakeDamage((int)attackPercenAfterDefValue);

        EventManager.Instance.OnShowCombatInfoEvent(defender, (int)attackPercenAfterDefValue, crit < attacker.baseStats.GetCritRate(), evade < defender.baseStats.GetEvadeRate());
    }

    private float GetClipLength(Animator anim, string clipName)
    {
        if (anim.runtimeAnimatorController == null) return 1f;

        foreach (AnimationClip clip in anim.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName)
            {
                return clip.length;
            }
        }

        return 1f;
    }
}
