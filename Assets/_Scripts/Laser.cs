using UnityEngine;

public class Laser : MonoBehaviour
{
    public float speed = 18f;
    public float lifeTime = 3f;


    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            while (other.GetComponent<Enemy>().hp > 0)
            {
                other.GetComponent<Enemy>().hp--;
                other.GetComponent<Enemy>().Flash();
                Destroy(gameObject);
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(GameManager.Instance.scorePerEnemy);
                }
                if (other.GetComponent<Enemy>().hp <= 0)
                {
                    Destroy(other.gameObject);
                }
                break;
            }
        }
    }
}