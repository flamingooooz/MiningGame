using UnityEngine;

public class Audiomanager : MonoBehaviour
{
    public static Audiomanager Instance;

    [Range(0f, 1f)] public float sfxVolume = 1f;
    [Range(0f, 1f)] public float musicVolume = 0.6f;


    public AudioClip hit;
    public AudioClip charge;
    public AudioClip destroyed;
    public AudioClip sell;





    private AudioSource sfxSource;
    private AudioSource musicSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
    }

    private void Update()
    {
        musicSource.volume = musicVolume;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource.clip == clip) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }


    public void PlayCharge()
    {
        PlaySFX(charge);
    }

    public void PlayHit()
    {
        PlaySFX(hit);
    }

    public void PlayDestroyed()
    {
        PlaySFX(destroyed);
    }

    public void StopCharge()
    {
        sfxSource.Stop();
    }

    public void PlaySell()
    {
        PlaySFX(sell);
    }

}