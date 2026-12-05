using UnityEngine;
using System.Collections;
using System;

public class Enemy : MonoBehaviour
{
    public float speed = 4f;
    public float bottomBoundY = -7f;

    public float hp = 3f;

    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        if (transform.position.y < bottomBoundY)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }

    public void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(RedFlash());
    }

    IEnumerator RedFlash()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = originalColor;
    }

}