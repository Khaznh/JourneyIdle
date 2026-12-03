using System.Collections;
using UnityEngine;

public class TestAddPerk : MonoBehaviour
{
    [SerializeField] private Combatant combatant;

    public void OnEnable()
    {
        StartCoroutine(A());
    }

    private IEnumerator A()
    {
        PerkController.Instance.AddPerk("Sharpened Edge", combatant);
        PerkController.Instance.AddPerk("Sharpened Edge", combatant);
        PerkController.Instance.AddPerk("Sharpened Edge", combatant);
        Debug.Log($"Added");

        yield return new WaitForSeconds(1f);

        combatant.currentHealth = 1;
        EventManager.Instance.OnHealthCombatantChange(combatant, combatant.currentHealth, combatant.maxHealth);
        PerkController.Instance.AddPerk("Soul Siphon", combatant);
    }
}
