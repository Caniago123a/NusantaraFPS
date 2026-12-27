using UnityEngine;

/// <summary>
/// Lightweight starter enemy behaviour; does not require the NavMesh package.
/// Add a Collider and optionally a CharacterController to the enemy.
/// </summary>
public class EnemyChase : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField, Min(0f)] private float moveSpeed = 2.2f;
    [SerializeField, Min(0.1f)] private float attackRange = 1.6f;
    [SerializeField, Min(0.1f)] private float attackInterval = 1.2f;
    [SerializeField, Min(1)] private int attackDamage = 10;
    [SerializeField, Min(0f)] private float turnSpeed = 8f;
    [SerializeField, Min(0.1f)] private float targetRefreshInterval = 0.5f;
    [SerializeField, Min(0f)] private float gravity = 20f;
    [SerializeField] private LayerMask lineOfSightMask = ~0;

    private float nextAttackTime;
    private float nextTargetRefreshTime;
    private float verticalVelocity;
    private ICombatantHealth playerHealth;
    private CharacterController characterController;
    private TeamIdentity teamIdentity;
    private ICombatMatchState matchManager;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        teamIdentity = GetComponent<TeamIdentity>();
        matchManager = CombatInterfaceLookup.FindFirst<ICombatMatchState>();
        RefreshTarget();
    }

    private void Update()
    {
        if (matchManager != null && (!matchManager.IsRunning || matchManager.IsFinished))
            return;

        bool targetInvalid = target == null || playerHealth == null || playerHealth.IsDead ||
            teamIdentity == null || !IsEnemyTarget();

        if (targetInvalid)
        {
            target = null;
            playerHealth = null;
        }

        // Do not scan every frame when no valid player is available. Periodic
        // refresh also lets a bot switch to a nearer opposing player.
        if (Time.time >= nextTargetRefreshTime)
            RefreshTarget();

        if (target == null || playerHealth == null || teamIdentity == null)
            return;

        Vector3 offset = target.position - transform.position;
        offset.y = 0f;
        float distance = offset.magnitude;

        if (offset.sqrMagnitude > 0.001f)
        {
            Quaternion desired = Quaternion.LookRotation(offset.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, turnSpeed * Time.deltaTime);
        }

        Vector3 horizontalMove = Vector3.zero;
        if (distance > attackRange)
            horizontalMove = offset.normalized * moveSpeed;
        else if (Time.time >= nextAttackTime && HasLineOfSight())
        {
            nextAttackTime = Time.time + Mathf.Max(0.1f, attackInterval);
            playerHealth.TakeDamage(Mathf.Max(1, attackDamage), teamIdentity);
        }

        if (characterController != null)
        {
            if (characterController.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            verticalVelocity -= Mathf.Max(0f, gravity) * Time.deltaTime;
            Vector3 velocity = horizontalMove + Vector3.up * verticalVelocity;
            characterController.Move(velocity * Time.deltaTime);
        }
        else if (horizontalMove.sqrMagnitude > 0f)
        {
            transform.position += horizontalMove * Time.deltaTime;
        }
    }

    private void RefreshTarget()
    {
        nextTargetRefreshTime = Time.time + Mathf.Max(0.1f, targetRefreshInterval);
        target = null;
        playerHealth = null;
        if (teamIdentity == null) return;

        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        float nearestDistance = float.MaxValue;
        foreach (GameObject player in players)
        {
            ICombatantHealth candidateHealth = CombatInterfaceLookup.FindInParents<ICombatantHealth>(player.transform);
            TeamIdentity candidateTeam = player.GetComponent<TeamIdentity>();
            if (candidateHealth == null || candidateHealth.IsDead ||
                candidateTeam == null || candidateTeam.Team == teamIdentity.Team)
                continue;

            float distance = (player.transform.position - transform.position).sqrMagnitude;
            if (distance >= nearestDistance) continue;
            nearestDistance = distance;
            target = player.transform;
            playerHealth = candidateHealth;
        }
    }

    private bool HasLineOfSight()
    {
        if (target == null) return false;
        Vector3 origin = transform.position + Vector3.up * 0.8f;
        Vector3 destination = target.position + Vector3.up * 0.8f;
        Vector3 direction = destination - origin;
        float distance = direction.magnitude;
        if (distance <= 0.01f) return true;

        if (!Physics.Raycast(origin, direction.normalized, out RaycastHit hit,
            distance, lineOfSightMask, QueryTriggerInteraction.Ignore))
            return true;

        return hit.transform == target || hit.transform.IsChildOf(target);
    }

    private bool IsEnemyTarget()
    {
        if (teamIdentity == null || playerHealth == null) return false;
        TeamIdentity targetTeam = target != null ? target.GetComponent<TeamIdentity>() : null;
        return targetTeam != null && targetTeam.Team != teamIdentity.Team;
    }
}
