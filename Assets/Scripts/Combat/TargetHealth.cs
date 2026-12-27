using UnityEngine;

public class TargetHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;
    private bool isDead;

    private void Awake() { currentHealth = Mathf.Max(1, maxHealth); }

    public void TakeDamage(int amount) { TakeDamage(amount, null); }

    public void TakeDamage(int amount, TeamIdentity attacker)
    {
        if (amount <= 0 || isDead) return;

        TeamIdentity victim = GetComponentInParent<TeamIdentity>();
        // Fail closed for known same-team identities; neutral practice targets remain damageable.
        if (attacker != null && victim != null && attacker.Team == victim.Team)
            return;

        TeamDeathmatchManager manager = FindObjectOfType<TeamDeathmatchManager>();
        if (manager != null && attacker != null && victim != null)
            manager.RegisterPlayerDamage(attacker, victim);

        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (currentHealth > 0) return;

        isDead = true;
        if (manager != null && attacker != null && victim != null)
            manager.RegisterPlayerElimination(attacker, victim);

        Destroy(transform.root.gameObject);
    }
}
