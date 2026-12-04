using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 1.2f;
    public float minSpawnInterval = 0.35f;
    public float difficultyRamp = 0.02f;
    public float paddingX = 0.6f;

    private float timer;
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnEnemy();
            spawnInterval = Mathf.Max(minSpawnInterval, spawnInterval - difficultyRamp);
        }
    }

    void SpawnEnemy()
    {
        Vector3 min = mainCam.ViewportToWorldPoint(new Vector3(0, 1, 0));
        Vector3 max = mainCam.ViewportToWorldPoint(new Vector3(1, 1, 0));

        float randomX = Random.Range(min.x + paddingX, max.x - paddingX);
        Vector3 spawnPos = new Vector3(randomX, max.y + 0.8f, 0f);

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}