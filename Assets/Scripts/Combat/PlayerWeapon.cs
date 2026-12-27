using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] private Camera aimCamera;
    [SerializeField] private float range = 100f;
    [SerializeField] private int damage = 25;
    [SerializeField] private float shotsPerSecond = 5f;
    [SerializeField] private LayerMask hitMask = ~0;
    private float nextShotTime;
    private TeamIdentity teamIdentity;
    private ICombatantHealth ownerHealth;
    private ICombatMatchState matchManager;

    private void Awake()
    {
        if (aimCamera == null) aimCamera = Camera.main;
        teamIdentity = GetComponentInParent<TeamIdentity>();
        ownerHealth = CombatInterfaceLookup.FindInParents<ICombatantHealth>(this);
        matchManager = CombatInterfaceLookup.FindFirst<ICombatMatchState>();
    }

    public void Fire()
    {
        if (Time.time < nextShotTime || aimCamera == null) return;
        if (ownerHealth != null && ownerHealth.IsDead) return;
        if (matchManager != null && (!matchManager.IsRunning || matchManager.IsFinished)) return;
        nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            return;

        // Resolve a combatant first so player/bot health and TDM scoring use the same route.
        ICombatantHealth playerTarget = CombatInterfaceLookup.FindInParents<ICombatantHealth>(hit.collider);
        if (playerTarget != null)
        {
            if (playerTarget == ownerHealth) return;
            playerTarget.TakeDamage(damage, teamIdentity);
            return;
        }

        ICombatDamageable target = CombatInterfaceLookup.FindInParents<ICombatDamageable>(hit.collider);
        if (target != null)
            target.TakeDamage(damage, teamIdentity);
    }
}
