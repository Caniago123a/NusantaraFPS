using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Player health with a simple prototype respawn loop.
/// The player object is kept alive so its mobile controls remain connected.
/// </summary>
public class PlayerHealth : MonoBehaviour, ICombatantHealth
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
    private ICombatMatchState matchManager;

    private void Awake()
    {
        CurrentHealth = Mathf.Max(1, maxHealth);
        characterController = GetComponent<CharacterController>();
        teamIdentity = GetComponent<TeamIdentity>();
        matchManager = CombatInterfaceLookup.FindFirst<ICombatMatchState>();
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

        if (matchManager != null && attacker != null && teamIdentity != null)
            matchManager.RegisterPlayerDamage(attacker, teamIdentity);

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        if (CurrentHealth > 0) return;

        IsDead = true;
        if (matchManager != null && teamIdentity != null)
            matchManager.RegisterPlayerElimination(attacker, teamIdentity);

        onDeath?.Invoke();
        if (respawnRoutine == null)
            respawnRoutine = StartCoroutine(RespawnAfterDelay());
    }

    public void RestoreHealth(int amount)
    {
        if (amount <= 0 || IsDead)
            return;

        // Keep runtime healing consistent with the minimum health used by Awake/respawn.
        int safeMaxHealth = Mathf.Max(1, maxHealth);
        // Compare before adding so a very large positive heal cannot overflow
        // int and wrap CurrentHealth back toward zero.
        CurrentHealth = amount >= safeMaxHealth - CurrentHealth
            ? safeMaxHealth
            : CurrentHealth + amount;
    }

    private Transform FindTeamSpawnPoint()
    {
        if (teamIdentity == null)
            return null;

        TeamSpawnPoint[] spawnPoints = FindObjectsOfType<TeamSpawnPoint>();
        var eligible = new System.Collections.Generic.List<TeamSpawnPoint>();

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            TeamSpawnPoint spawn = spawnPoints[i];
            if (spawn != null &&
                spawn.Team == teamIdentity.Team &&
                IsSpawnSafe(spawn.transform))
            {
                eligible.Add(spawn);
            }
        }

        if (eligible.Count == 0)
            return null;

        int index = Random.Range(0, eligible.Count);
        return eligible[index].transform;
    }

    private bool IsSpawnSafe(Transform point)
    {
        return point != null && IsSpawnPositionSafe(point.position);
    }

    private bool IsSpawnPositionSafe(Vector3 position)
    {
        // Keep the player capsule clear of nearby level geometry.
        Vector3 clearanceCenter = position + Vector3.up * 0.9f;
        if (Physics.CheckSphere(clearanceCenter, 0.4f, Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
            return false;

        // Avoid placing a player close to a living opponent.
        TeamIdentity[] combatants = FindObjectsOfType<TeamIdentity>();
        const float minimumEnemyDistance = 8f;
        float minimumDistanceSquared = minimumEnemyDistance * minimumEnemyDistance;

        for (int i = 0; i < combatants.Length; i++)
        {
            TeamIdentity other = combatants[i];
            if (other == null || other == teamIdentity || other.Team == teamIdentity.Team)
                continue;

            PlayerHealth otherHealth = other.GetComponent<PlayerHealth>();
            if (otherHealth != null && otherHealth.IsDead)
                continue;

            if ((other.transform.position - position).sqrMagnitude < minimumDistanceSquared)
                return false;
        }

        return true;
    }

    private IEnumerator RespawnAfterDelay()
    {
        if (characterController != null) characterController.enabled = false;

        while (true)
        {
            yield return new WaitForSeconds(Mathf.Max(0.1f, respawnDelay));

            // A finished match must not bring eliminated players back into combat.
            if (matchManager != null && matchManager.IsFinished)
            {
                respawnRoutine = null;
                yield break;
            }

            Transform point = FindTeamSpawnPoint();
            Vector3 spawnPosition;
            Quaternion spawnRotation;
            bool hasSafeSpawn = point != null;

            if (hasSafeSpawn)
            {
                spawnPosition = point.position;
                spawnRotation = point.rotation;
            }
            else if (respawnPoint != null && IsSpawnSafe(respawnPoint))
            {
                spawnPosition = respawnPoint.position;
                spawnRotation = respawnPoint.rotation;
                hasSafeSpawn = true;
            }
            else if (IsSpawnPositionSafe(initialPosition))
            {
                spawnPosition = initialPosition;
                spawnRotation = initialRotation;
                hasSafeSpawn = true;
            }
            else
            {
                // Fail closed: remain dead and retry later rather than placing
                // the player at an unchecked fallback location.
                continue;
            }

            if (!hasSafeSpawn)
                continue;

            transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            CurrentHealth = Mathf.Max(1, maxHealth);
            IsDead = false;

            if (matchManager != null && teamIdentity != null)
                matchManager.RegisterPlayerRespawned(teamIdentity);

            if (characterController != null) characterController.enabled = true;
            respawnRoutine = null;
            yield break;
        }
    }
}
