using UnityEngine;

public class Explosion : MonoBehaviour
{

    float duration = 0.5f;

    void Start()
    {
        Destroy(gameObject, duration);
    }
    
}
