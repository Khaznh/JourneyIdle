using System;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Combatant : MonoBehaviour
{
    [Header("Combatant Stats")]
    public BaseStats baseStats;

    [Header("Combatant Current Stats")]
    public float maxHealth;
    public float currentHealth;

    [Header("Combatant Type")]
    public CombatantType combatantType;
    public Combatant enemy;

    [Header("Combatant Misc")]
    public Animator combatantAnimator;
    public int expGain = 4;

    public bool isCombat = true;
    private float timer = 0f;


    public void Awake()
    {
        GetData();
    }

    public void Reset()
    {
        GetData();
    }

    public void Start()
    {
        
        GetData();
        EventManager.Instance.OnHealthCombatantChange(this, currentHealth, maxHealth);
        EventManager.Instance.OnHeal += Heal;
    }

    public void OnDisable()
    {
        EventManager.Instance.OnHeal -= Heal;
    }

    public void Update()
    {
        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (enemy == null || !enemy.gameObject.activeInHierarchy)
        {
            enemy = null;
            return;
        }

        if (!isCombat)
        {
            return;
        }

        Attack();
    }

    public void Attack()
    {
        float interval = 1f / baseStats.GetAttackSpeed();
        timer += Time.deltaTime;

        while (timer >= interval)
        {
            timer = 0;
            CombatController.Instance.Attack(this);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        EventManager.Instance.OnHealthCombatantChange(this, currentHealth, maxHealth);
    }

    public void UpdateEnemy(Combatant combatant)
    {
        if (combatant == null)
        {
            enemy = null;
            return;
        }

        if (combatant.combatantType == combatantType)
        {
            return;
        }

        enemy = combatant;
    }

    public void Die()
    {
        gameObject.SetActive(false);
        Debug.Log(gameObject.name + " has died.");

        if (combatantType == CombatantType.Enemy)
        {
            EventManager.Instance.OnKillEnemyEvent();
            EventManager.Instance.OnExpGainEvent(4);
        }
    }

    public void GetData()
    {
        baseStats = GetComponent<BaseStats>();
        combatantAnimator = GetComponentInChildren<Animator>();

        maxHealth = baseStats.GetHealth();
        currentHealth = maxHealth;
    }

    public void UpdateHealthAfterPerk()
    {
        maxHealth = baseStats.GetHealth();
        EventManager.Instance.OnHealthCombatantChange(this, currentHealth, maxHealth);
    }

    public void Heal(Combatant combatant, int healAmount)
    {
        if (combatant.combatantType != CombatantType.Player)
        {
            return;
        }

        currentHealth = ((currentHealth + healAmount) > baseStats.GetHealth()) ? baseStats.GetHealth() : currentHealth + healAmount;
        EventManager.Instance.OnHealthCombatantChange(this, currentHealth, maxHealth);
    }
}

public enum CombatantType
{
    Player,
    Enemy
}