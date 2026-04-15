using UnityEngine;

public class SoundController : MonoBehaviour
{
    public static SoundController Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip shootClip;

    private void Awake()
    {
        // Singleton
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        musicSource.loop = true;
        musicSource.Play();
        musicSource.mute = false;
    }

    public void Mute()
    {
        musicSource.mute = !musicSource.mute;
    }

    public void ShootSound()
    {
        // Sonido disparo
        sfxSource.PlayOneShot(shootClip);
    }
}