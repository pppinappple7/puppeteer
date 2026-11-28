using UnityEngine;
using UnityEngine.Audio;
[RequireComponent(typeof(AudioSource))]
public class SoundPlayer : MonoBehaviour
{
    [SerializeField] AudioClip[] audioClips;
    AudioSource audioSource;
    [SerializeField]AudioMixerGroup mixerGroup;
    void Start()
    {
        audioSource=GetComponent<AudioSource>();
        audioSource.outputAudioMixerGroup = mixerGroup;
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }
    public void Play()
    {
        if (audioClips.Length > 0) {
            {
                audioSource.pitch = Random.Range(0.85f, 1.15f);
                audioSource.clip = audioClips[Random.Range(0, audioClips.Length)];
                audioSource.Play();
            }
        }
    }
}
