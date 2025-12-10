using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class VolumeController : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    public TextMeshProUGUI musicLabel;
    public TextMeshProUGUI sfxLabel;

    private void Start()
    {
        // Load saved values (default 1f)
        float musicValue = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxValue = PlayerPrefs.GetFloat("SFXVolume", 1f);

        // Set slider position FIRST
        musicSlider.value = musicValue;
        sfxSlider.value = sfxValue;

        // Apply volume to audio mixer
        SetMusicVolume(musicValue);
        SetSFXVolume(sfxValue);

        // Add listeners so slider works
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);

        UpdateLabels();
    }

    public void SetMusicVolume(float value)
    {
        float dB = (value <= 0.0001f) ? -80f : Mathf.Log10(value) * 20;
        audioMixer.SetFloat("MusicVolume", dB);
        PlayerPrefs.SetFloat("MusicVolume", value);
        UpdateLabels();
    }

    public void SetSFXVolume(float value)
    {
        float dB = (value <= 0.0001f) ? -80f : Mathf.Log10(value) * 20;
        audioMixer.SetFloat("SFXVolume", dB);
        PlayerPrefs.SetFloat("SFXVolume", value);
        UpdateLabels();
    }

    private void UpdateLabels()
    {
        if (musicLabel != null)
            musicLabel.text = "Music: " + Mathf.RoundToInt(musicSlider.value * 100);

        if (sfxLabel != null)
            sfxLabel.text = "Sound Effect: " + Mathf.RoundToInt(sfxSlider.value * 100);
    }
}
