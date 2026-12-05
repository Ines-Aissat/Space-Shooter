using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 11.5f;
    public float paddingX = 0.45f;
    public float paddingY = 0.45f;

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
        float v = Input.GetAxisRaw("Vertical");
        Vector3 dir = new Vector3(h, v, 0f).normalized;

        transform.position += dir * moveSpeed * Time.deltaTime;

        Vector3 min = mainCam.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 max = mainCam.ViewportToWorldPoint(new Vector3(1, 1, 0));

        float clampedX = Mathf.Clamp(transform.position.x, min.x + paddingX, max.x - paddingX);
        float clampedY = Mathf.Clamp(transform.position.y, min.y + paddingY, max.y - paddingY);
        transform.position = new Vector3(clampedX, clampedY, 0f);
    }

    void Shoot()
    {
        if ((Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0)) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireCooldown;
            Instantiate(laserPrefab, firePoint.position, Quaternion.identity);
        }
    }
}