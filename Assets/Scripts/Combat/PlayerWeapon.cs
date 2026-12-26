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
    private PlayerHealth ownerHealth;

    private void Awake()
    {
        if (aimCamera == null) aimCamera = Camera.main;
        teamIdentity = GetComponentInParent<TeamIdentity>();
        ownerHealth = GetComponentInParent<PlayerHealth>();
    }

    public void Fire()
    {
        if (Time.time < nextShotTime || aimCamera == null) return;
        nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            return;

        // Resolve a combatant first so player/bot health and TDM scoring use the same route.
        PlayerHealth playerTarget = hit.collider.GetComponentInParent<PlayerHealth>();
        if (playerTarget != null)
        {
            if (playerTarget == ownerHealth) return;
            playerTarget.TakeDamage(damage, teamIdentity);
            return;
        }

        TargetHealth target = hit.collider.GetComponentInParent<TargetHealth>();
        if (target != null)
            target.TakeDamage(damage, teamIdentity);
    }
}
