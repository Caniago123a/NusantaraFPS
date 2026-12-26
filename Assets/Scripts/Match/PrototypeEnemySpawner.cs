using UnityEngine;

/// <summary>
/// Creates a few simple red-team practice opponents when the prototype starts.
/// Replace these primitive capsules with designed enemy prefabs later.
/// </summary>
public class PrototypeEnemySpawner : MonoBehaviour
{
    [SerializeField, Min(1)] private int enemyCount = 4;
    [SerializeField] private float spawnRadius = 13f;
    [SerializeField] private int enemyHealth = 100;

    private void Start()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            float angle = i * Mathf.PI * 2f / enemyCount;
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * spawnRadius;
            SpawnEnemy(transform.position + offset);
        }
    }

    private void SpawnEnemy(Vector3 position)
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Red Team Bot";
        enemy.transform.position = position + Vector3.up;
        enemy.transform.localScale = new Vector3(0.85f, 1f, 0.85f);

        TeamIdentity identity = enemy.AddComponent<TeamIdentity>();
        identity.SetTeam(GameTeam.Red);

        TargetHealth health = enemy.AddComponent<TargetHealth>();
        EnemyChase chase = enemy.AddComponent<EnemyChase>();
    }
}
