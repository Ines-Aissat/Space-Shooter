using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Setup")]
    public GameObject enemyPrefab;
    public float paddingX = 0.45f;

    [Header("Steady Rhythm & 200+ Interval Tweak")]
    public float spawnInterval = 1.2f;
    [Tooltip("Smaller than 1 means a slightly shorter wait (faster spawns) at 200+ score, e.g. 0.85")]
    public float intervalFactorAt200Plus = 0.85f;

    private float timer;
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        float currentInterval = spawnInterval;
        if (GameManager.Instance != null && GameManager.Instance.IsSpeedBoosted)
        {
            currentInterval = spawnInterval * intervalFactorAt200Plus;
        }

        timer += Time.deltaTime;
        if (timer >= currentInterval)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || mainCam == null) return;

        float camZ = Mathf.Abs(mainCam.transform.position.z);
        Vector3 leftTop = mainCam.ViewportToWorldPoint(new Vector3(0f, 1f, camZ));
        Vector3 rightTop = mainCam.ViewportToWorldPoint(new Vector3(1f, 1f, camZ));

        float randomX = Random.Range(leftTop.x + paddingX, rightTop.x - paddingX);
        Vector3 spawnPos = new Vector3(randomX, rightTop.y + 0.8f, 0f);

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}