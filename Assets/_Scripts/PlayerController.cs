using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 11.5f;
    public float paddingX = 0.45f;

    [Header("Shooting")]
    public GameObject laserPrefab;
    public Transform firePoint;
    public float fireCooldown = 0.18f;

    private float nextFireTime;
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

            Move();
            Shoot();

    }

    void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");
        Vector3 dir = new Vector3(h, 0f, 0f).normalized;

        transform.position += dir * moveSpeed * Time.deltaTime;

        Vector2 min = mainCam.ViewportToWorldPoint(new Vector2(0f, 0f));
        Vector2 max = mainCam.ViewportToWorldPoint(new Vector2(1f, 1f));

        float clampedX = Mathf.Clamp(transform.position.x, min.x + paddingX, max.x - paddingX);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    void Shoot()
    {
        if ((Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0)) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireCooldown;
            Instantiate(laserPrefab, firePoint.position, Quaternion.identity);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayShoot();
            }
        }
    }
}
