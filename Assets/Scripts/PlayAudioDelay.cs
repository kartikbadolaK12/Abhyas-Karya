using UnityEngine;

public class PlayAudioDelay : MonoBehaviour
{
    public AudioSource audioSource;
    public float delay = 1f;

    void Start()
    {
        Invoke("PlayAudio", delay);
    }

    void PlayAudio()
    {
        audioSource.Play();
    }
}