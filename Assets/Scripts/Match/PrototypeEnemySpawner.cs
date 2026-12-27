using UnityEngine;

/// <summary>
/// Spawns a small RAJAWALI practice-bot squad and replaces eliminated bots.
/// This is a local greybox helper, not an online player roster or network spawner.
/// Replace primitive capsules with designed enemy prefabs later.
/// </summary>
public class PrototypeEnemySpawner : MonoBehaviour
{
    [SerializeField, Min(1)] private int enemyCount = 4;
    [SerializeField, Min(2f)] private float spawnRadius = 13f;
    [SerializeField, Min(0f)] private float respawnDelay = 3f;

    private TeamDeathmatchManager matchManager;
    private float nextRespawnCheck;
    private bool hasSpawnedInitialWave;

    private void Start()
    {
        matchManager = FindObjectOfType<TeamDeathmatchManager>();
    }

    private void Update()
    {
        // If a match manager exists, wait for its explicit running state. This
        // avoids spawning bots before BeginMatch or after the match has ended.
        if (matchManager != null && (!matchManager.IsRunning || matchManager.IsFinished))
            return;

        int desiredCount = Mathf.Max(1, enemyCount);
        if (!hasSpawnedInitialWave)
        {
            for (int i = 0; i < desiredCount; i++)
                SpawnEnemy(GetSpawnPosition(i, desiredCount));

            hasSpawnedInitialWave = true;
            nextRespawnCheck = Time.time + Mathf.Max(0.5f, respawnDelay);
            return;
        }

        if (Time.time < nextRespawnCheck) return;

        nextRespawnCheck = Time.time + Mathf.Max(0.5f, respawnDelay);
        int aliveRedBots = CountAlivePracticeBots();

        while (aliveRedBots < desiredCount)
        {
            SpawnEnemy(GetSpawnPosition(aliveRedBots, desiredCount));
            aliveRedBots++;
        }
    }

    private int CountAlivePracticeBots()
    {
        // Count only this prototype's AI objects; do not mistake future human
        // RAJAWALI players for bots if this helper is accidentally reused.
        int count = 0;
        // This spawner owns only its child hierarchy. Never count bots belonging
        // to another scene, another spawner, or a human participant.
        EnemyChase[] bots = GetComponentsInChildren<EnemyChase>(true);
        foreach (EnemyChase bot in bots)
        {
            if (bot == null) continue;
            PrototypeBotMarker marker = bot.GetComponent<PrototypeBotMarker>();
            TeamIdentity identity = bot.GetComponent<TeamIdentity>();
            if (bot.isActiveAndEnabled && marker != null && identity != null && identity.Team == GameTeam.Rajawali)
                count++;
        }
        return count;
    }

    private Vector3 GetSpawnPosition(int index, int count)
    {
        float angle = index * Mathf.PI * 2f / Mathf.Max(1, count) + Time.time * 0.15f;
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * Mathf.Max(2f, spawnRadius);
        return transform.position + offset;
    }

    private void SpawnEnemy(Vector3 position)
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Rajawali Practice Bot";
        enemy.transform.SetParent(transform, true);
        enemy.transform.position = position + Vector3.up;
        enemy.transform.localScale = new Vector3(0.85f, 1f, 0.85f);

        // Keep the primitive's visual capsule, but let CharacterController own
        // movement collision so bots slide against level geometry instead of
        // moving their transform directly through walls.
        CapsuleCollider visualCollider = enemy.GetComponent<CapsuleCollider>();
        if (visualCollider != null)
            visualCollider.enabled = false;

        CharacterController controller = enemy.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.35f;
        controller.center = Vector3.zero;
        controller.stepOffset = 0.3f;
        controller.skinWidth = 0.08f;

        TeamIdentity identity = enemy.AddComponent<TeamIdentity>();
        identity.SetTeam(GameTeam.Rajawali);

        // The explicit marker prevents a human Rajawali participant that also
        // has EnemyChase from being counted/replaced as a practice bot.
        enemy.AddComponent<PrototypeBotMarker>();
        enemy.AddComponent<TargetHealth>();
        enemy.AddComponent<EnemyChase>();
    }
}
