using UnityEngine;
using UnityEngine.Audio;

public class SoundApplyer : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mixer.SetFloat("SFX", Mathf.Log10(Mathf.Max(PlayerPrefs.GetFloat("SFX") / 100, 0.0001f)) * 20f);
        mixer.SetFloat("Mus", Mathf.Log10(Mathf.Max(PlayerPrefs.GetFloat("Mus") / 100, 0.0001f)) * 20f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
