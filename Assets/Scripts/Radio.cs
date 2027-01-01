using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Radio : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] songs;
    public GameObject radiotext;

    private int currentSong = 0;
    private bool playerInRange = false;

    void Start()
    {
        PlaySong();
    }

    void Update()
    {
        if (!playerInRange || Keyboard.current == null) return;

        
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            NextSong();
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            PreviousSong();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            radiotext.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            radiotext.SetActive(false);
        }
    }

    void NextSong()
    {
        if (songs.Length == 0) return;

        currentSong = (currentSong + 1) % songs.Length;
        PlaySong();
    }

    void PreviousSong()
    {
        if (songs.Length == 0) return;

        currentSong = (currentSong - 1 + songs.Length) % songs.Length;
        PlaySong();
    }

    void PlaySong()
    {
        if (songs.Length == 0) return;

        audioSource.Stop();
        audioSource.clip = songs[currentSong];
        audioSource.Play();
    }
}