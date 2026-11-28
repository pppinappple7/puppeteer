using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class SoundChaner : MonoBehaviour
{
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] string chanelName;
    Slider slider;
    void Start()
    {
        slider=GetComponent<Slider>();
        slider.value=PlayerPrefs.GetFloat(chanelName,60);
        text.text = slider.value.ToString();

        audioMixer.SetFloat(chanelName, Mathf.Log10(Mathf.Max(slider.value / 100, 0.0001f)) * 20f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdateSave()
    {
        text.text=slider.value.ToString();
        PlayerPrefs.SetFloat(chanelName,slider.value);
        audioMixer.SetFloat(chanelName, Mathf.Log10(Mathf.Max(slider.value/100, 0.0001f)) * 20f);
    }
}
