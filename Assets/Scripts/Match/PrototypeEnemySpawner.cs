using UnityEngine;

/// <summary>
/// Spawns a small red-team practice squad and replaces eliminated bots.
/// Replace primitive capsules with designed enemy prefabs later.
/// </summary>
public class PrototypeEnemySpawner : MonoBehaviour
{
    [SerializeField, Min(1)] private int enemyCount = 4;
    [SerializeField, Min(2f)] private float spawnRadius = 13f;
    [SerializeField, Min(0f)] private float respawnDelay = 3f;

    private TeamDeathmatchManager matchManager;
    private float nextRespawnCheck;

    private void Start()
    {
        matchManager = FindObjectOfType<TeamDeathmatchManager>();
        for (int i = 0; i < enemyCount; i++)
            SpawnEnemy(GetSpawnPosition(i));
        nextRespawnCheck = Time.time + respawnDelay;
    }

    private void Update()
    {
        if (matchManager != null && matchManager.IsFinished) return;
        if (Time.time < nextRespawnCheck) return;

        nextRespawnCheck = Time.time + Mathf.Max(0.5f, respawnDelay);
        int aliveRedBots = 0;
        TeamIdentity[] identities = FindObjectsOfType<TeamIdentity>();
        foreach (TeamIdentity identity in identities)
        {
            if (identity != null && identity.Team == GameTeam.Red)
                aliveRedBots++;
        }

        while (aliveRedBots < enemyCount)
        {
            SpawnEnemy(GetSpawnPosition(aliveRedBots));
            aliveRedBots++;
        }
    }

    private Vector3 GetSpawnPosition(int index)
    {
        float angle = index * Mathf.PI * 2f / enemyCount + Time.time * 0.15f;
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * spawnRadius;
        return transform.position + offset;
    }

    private void SpawnEnemy(Vector3 position)
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Red Team Bot";
        enemy.transform.position = position + Vector3.up;
        enemy.transform.localScale = new Vector3(0.85f, 1f, 0.85f);

        TeamIdentity identity = enemy.AddComponent<TeamIdentity>();
        identity.SetTeam(GameTeam.Red);

        enemy.AddComponent<TargetHealth>();
        enemy.AddComponent<EnemyChase>();
    }
}
