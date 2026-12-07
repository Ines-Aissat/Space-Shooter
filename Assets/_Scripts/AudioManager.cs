
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource audioSource;

    public AudioClip shootSound;
    public AudioClip explosionSound;
    public AudioClip damageSound;

    [Header("Music")]
    public AudioSource musicSource;
    public AudioClip backgroundMusic;

    void Start()
    {
        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
    void Awake()
    {
        Instance = this;
    }

    public void PlayShoot()
    {
        audioSource.PlayOneShot(shootSound);
    }

    public void PlayExplosion()
    {
        audioSource.PlayOneShot(explosionSound);
    }

    public void PlayDamage()
    {
        audioSource.PlayOneShot(damageSound);
    }
}
