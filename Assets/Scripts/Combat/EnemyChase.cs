using UnityEngine;

/// <summary>
/// Lightweight starter enemy behaviour; does not require the NavMesh package.
/// Add a Collider and optionally a CharacterController to the enemy.
/// </summary>
public class EnemyChase : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float moveSpeed = 2.2f;
    [SerializeField] private float attackRange = 1.6f;
    [SerializeField] private float attackInterval = 1.2f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float turnSpeed = 8f;

    private float nextAttackTime;
    private PlayerHealth playerHealth;
    private CharacterController characterController;
    private TeamIdentity teamIdentity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        teamIdentity = GetComponent<TeamIdentity>();
        FindTarget();
    }

    private void Update()
    {
        if (target == null || playerHealth == null || playerHealth.IsDead || teamIdentity == null || !IsEnemyTarget())
        {
            target = null;
            playerHealth = null;
            FindTarget();
            return;
        }

        Vector3 offset = target.position - transform.position;
        offset.y = 0f;
        float distance = offset.magnitude;

        if (distance > attackRange)
        {
            if (offset.sqrMagnitude > 0.001f)
            {
                Quaternion desired = Quaternion.LookRotation(offset.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, desired, turnSpeed * Time.deltaTime);
            }

            Vector3 step = offset.normalized * moveSpeed * Time.deltaTime;
            if (characterController != null)
                characterController.Move(step);
            else
                transform.position += step;
        }
        else if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + Mathf.Max(0.1f, attackInterval);
            playerHealth.TakeDamage(attackDamage, teamIdentity);
        }
    }

    private bool IsEnemyTarget()
    {
        if (teamIdentity == null || playerHealth == null) return false;
        TeamIdentity targetTeam = playerHealth.GetComponent<TeamIdentity>();
        return targetTeam != null && targetTeam.Team != teamIdentity.Team;
    }

    private void FindTarget()
    {
        // Fail closed: an enemy without a team identity must not attack.
        if (teamIdentity == null) return;

        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        float nearestDistance = float.MaxValue;
        foreach (GameObject player in players)
        {
            PlayerHealth candidateHealth = player.GetComponent<PlayerHealth>();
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
}
