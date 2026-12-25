using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

[Header("Audio Source")]
    public AudioSource sfxSource;

    public AudioSource musicSource;

    [Header("SFX")]
    public AudioClip coinSound;

    public AudioClip buttonSound;

    public AudioClip winSound;

    public AudioClip respawnSound;

    [Header("Music")]
    public AudioClip gameplayMusic;

    void Awake()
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
        if (gameplayMusic != null)
        {
            musicSource.clip =
                gameplayMusic;

            musicSource.loop = true;

            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

}
