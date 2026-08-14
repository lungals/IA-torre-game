using UnityEngine;

public class Spawn : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;

    [Header("Configurações de Spawn")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float minSpawnInterval = 0.3f;
    [SerializeField] private float maxSpawnInterval = 3f;
    [SerializeField] private float spawnRadius = 5f;

    [Header("Dificuldade")]
    [SerializeField] private float decreasePerKill = 0.1f;
    [SerializeField] private float increaseWithoutKill = 0.1f;
    [SerializeField] private float timeBeforeSlowing = 1f;

    private float timer;
    private float timeWithoutKill;

    private int kills;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        spawnInterval = Mathf.Clamp(
            spawnInterval,
            minSpawnInterval,
            maxSpawnInterval
        );
    }

    void Update()
    {
        if (enemyPrefab == null || player == null)
            return;

        // Spawn normal baseado no tempo
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }

        // Conta quanto tempo passou sem matar
        timeWithoutKill += Time.deltaTime;

        // Se ficar muito tempo sem matar,
        // o spawn vai ficando mais lento
        if (timeWithoutKill >= timeBeforeSlowing)
        {
            spawnInterval += increaseWithoutKill * Time.deltaTime;

            spawnInterval = Mathf.Clamp(
                spawnInterval,
                minSpawnInterval,
                maxSpawnInterval
            );
        }
    }

    private void SpawnEnemy()
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);

        Vector2 offset = new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        ) * spawnRadius;

        Vector3 spawnPosition = player.position +
            new Vector3(offset.x, 0f, offset.y);

        Instantiate(
            enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );
    }

    public void RegisterKill()
    {
        kills++;

        timeWithoutKill = 0f;

        spawnInterval -= decreasePerKill;

        spawnInterval = Mathf.Clamp(
            spawnInterval,
            minSpawnInterval,
            maxSpawnInterval
        );

        Debug.Log(
            "Kills: " + kills +
            " | Spawn Interval: " + spawnInterval.ToString("F2") + "s"
        );
    }
}