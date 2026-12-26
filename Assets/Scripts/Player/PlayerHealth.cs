using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private UnityEvent onDeath;
    public int CurrentHealth { get; private set; }

    private void Awake() => CurrentHealth = Mathf.Max(1, maxHealth);

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        if (CurrentHealth == 0) onDeath?.Invoke();
    }

    public void RestoreHealth(int amount)
    {
        if (amount > 0) CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
    }
}
