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
        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (currentHealth > 0) return;

        isDead = true;
        TeamIdentity victim = GetComponentInParent<TeamIdentity>();
        TeamDeathmatchManager manager = FindObjectOfType<TeamDeathmatchManager>();
        if (manager != null && attacker != null && victim != null)
            manager.RegisterElimination(attacker, victim);

        Destroy(transform.root.gameObject);
    }
}
