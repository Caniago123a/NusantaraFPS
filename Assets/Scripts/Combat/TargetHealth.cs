using UnityEngine;

public class TargetHealth : MonoBehaviour, ICombatDamageable
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;
    private bool isDead;
    private ICombatMatchState matchManager;

    private void Awake()
    {
        currentHealth = Mathf.Max(1, maxHealth);
        matchManager = CombatInterfaceLookup.FindFirst<ICombatMatchState>();
    }

    public void TakeDamage(int amount) { TakeDamage(amount, null); }

    public void TakeDamage(int amount, TeamIdentity attacker)
    {
        if (amount <= 0 || isDead) return;

        TeamIdentity victim = GetComponentInParent<TeamIdentity>();
        // Fail closed for known same-team identities; neutral practice targets remain damageable.
        if (attacker != null && victim != null && attacker.Team == victim.Team)
            return;

        if (matchManager != null && attacker != null && victim != null)
            matchManager.RegisterPlayerDamage(attacker, victim);

        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (currentHealth > 0) return;

        isDead = true;
        if (matchManager != null && attacker != null && victim != null)
            matchManager.RegisterPlayerElimination(attacker, victim);

        Destroy(transform.root.gameObject);
    }
}
