using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [Header("Audio")]
    public AudioMixer musicMixer;
    public AudioMixer soundMixer;
    public Slider musicSlider;
    public Slider soundSlider;
    
    public void Awake()
    {
        LoadVolumeValues();
    }
    
    private void LoadVolumeValues()
    {
        float sliderValue = PlayerPrefs.GetFloat("MusicVol", 0.7f);
        SetMusicLevel(sliderValue);
        musicSlider.value = sliderValue;
        
        sliderValue = PlayerPrefs.GetFloat("SoundVol", 0.7f);
        SetSoundLevel(sliderValue);
        soundSlider.value = sliderValue;
    }

    public void SetMusicLevel(float sliderValue)
    {
        musicMixer.SetFloat("MusicVol", Mathf.Log10(sliderValue) * 20);
        PlayerPrefs.SetFloat("MusicVol", musicSlider.value);
    }
    
    public void SetSoundLevel(float sliderValue)
    {
        soundMixer.SetFloat("SoundVol", Mathf.Log10(sliderValue) * 20);
        PlayerPrefs.SetFloat("SoundVol", soundSlider.value);
    }
}
