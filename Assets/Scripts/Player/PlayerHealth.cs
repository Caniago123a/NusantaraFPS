using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Player health with a simple prototype respawn loop.
/// The player object is kept alive so its mobile controls remain connected.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField, Min(0f)] private float respawnDelay = 3f;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private UnityEvent onDeath;

    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    private CharacterController characterController;
    private TeamIdentity teamIdentity;
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Coroutine respawnRoutine;

    private void Awake()
    {
        CurrentHealth = Mathf.Max(1, maxHealth);
        characterController = GetComponent<CharacterController>();
        teamIdentity = GetComponent<TeamIdentity>();
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    public void TakeDamage(int amount) => TakeDamage(amount, null);

    public void TakeDamage(int amount, TeamIdentity attacker)
    {
        if (amount <= 0 || IsDead) return;

        // Friendly fire is disabled for combatants with known team identities.
        if (attacker != null && teamIdentity != null && attacker.Team == teamIdentity.Team)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        if (CurrentHealth > 0) return;

        IsDead = true;
        TeamDeathmatchManager manager = FindObjectOfType<TeamDeathmatchManager>();
        if (manager != null && attacker != null && teamIdentity != null)
            manager.RegisterElimination(attacker, teamIdentity);

        onDeath?.Invoke();
        if (respawnRoutine == null)
            respawnRoutine = StartCoroutine(RespawnAfterDelay());
    }

    public void RestoreHealth(int amount)
    {
        if (amount > 0 && !IsDead)
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
    }

    private IEnumerator RespawnAfterDelay()
    {
        if (characterController != null) characterController.enabled = false;

        yield return new WaitForSeconds(respawnDelay);

        Transform point = respawnPoint;
        transform.SetPositionAndRotation(
            point != null ? point.position : initialPosition,
            point != null ? point.rotation : initialRotation);

        CurrentHealth = Mathf.Max(1, maxHealth);
        IsDead = false;

        if (characterController != null) characterController.enabled = true;
        respawnRoutine = null;
    }
}
