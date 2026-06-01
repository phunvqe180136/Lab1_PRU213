using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource audioSource;

    public AudioClip mainMenuMusic;
    public AudioClip gameplayMusic;
    public AudioClip gameOverSound;
    public AudioClip clickSound;
    public AudioClip shootSound;
    public AudioClip hitSound;
    public AudioClip playerHitSound;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Khong tu dong phat nhac - de scene tu quyet dinh
    }

    public void PlayMainMenuMusic()
    {
        if (audioSource != null && mainMenuMusic != null)
        {
            audioSource.clip = mainMenuMusic;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    public void PlayGameplayMusic()
    {
        if (audioSource != null && gameplayMusic != null)
        {
            audioSource.clip = gameplayMusic;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    public void PlayGameOverSound()
    {
        if (audioSource != null && gameOverSound != null)
        {
            audioSource.loop = false;
            audioSource.PlayOneShot(gameOverSound);
        }
    }

    public void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.loop = false;
            audioSource.PlayOneShot(clickSound);
        }
    }

    public void PlayShootSound()
    {
        if (audioSource != null && shootSound != null)
        {
            audioSource.loop = false;
            audioSource.PlayOneShot(shootSound);
        }
    }

    public void PlayHitSound()
    {
        if (audioSource != null && hitSound != null)
        {
            audioSource.loop = false;
            audioSource.PlayOneShot(hitSound);
        }
    }

    public void PlayPlayerHitSound()
    {
        if (audioSource != null && playerHitSound != null)
        {
            audioSource.loop = false;
            audioSource.PlayOneShot(playerHitSound);
        }
    }

    public void StopMusic()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
