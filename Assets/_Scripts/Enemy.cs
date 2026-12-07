using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats & Movement")]
    public int hp = 2;
    public float baseSpeed = 4.5f;
    public float breachOffset = 0.4f;
    public float offscreenDestroyY = -9f;

    [Header("Hit Flash")]
    [Header("Explosion")]
    public GameObject explosionPrefab;
    public float flashDuration = 0.12f;
    public Color hitColor = Color.red;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine flashRoutine;

    private Transform playerTransform;
    private bool hasCostLife = false;
    private bool isDead = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    void Update()
    {
        if (isDead) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        // Enemy keeps its normal baseSpeed (does not speed up at 200+ score)
        transform.Translate(Vector3.down * baseSpeed * Time.deltaTime);

        // Enemy slipped past the player -> lose 1 life
        if (!hasCostLife && playerTransform != null && transform.position.y < playerTransform.position.y - breachOffset)
        {
            hasCostLife = true;
            isDead = true;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseLife(1);
            }
            Destroy(gameObject);
            return;
        }

        if (transform.position.y < offscreenDestroyY)
        {
            isDead = true;
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        hp -= damage;

        if (hp <= 0)
        {
            isDead = true;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayExplosion();
            }
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(GameManager.Instance.scorePerEnemy);
            }

            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }
            
            Destroy(gameObject);
        }
        else
        {
            // Survived hit 1 -> flash red briefly
            if (spriteRenderer != null)
            {
                if (flashRoutine != null)
                {
                    StopCoroutine(flashRoutine);
                }
                flashRoutine = StartCoroutine(FlashRed());
            }
        }
    }

    private IEnumerator FlashRed()
    {
        spriteRenderer.color = hitColor;
        yield return new WaitForSeconds(flashDuration);

        if (!isDead && spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
        flashRoutine = null;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasCostLife || isDead) return;

        if (other.CompareTag("Player"))
        {
            hasCostLife = true;
            isDead = true;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseLife(1);
            }
            Destroy(gameObject);
        }
    }
}