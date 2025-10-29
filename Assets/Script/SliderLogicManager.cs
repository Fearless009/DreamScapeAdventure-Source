using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SliderLogicManager : MonoBehaviour
{
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;
    public AudioMixer mainMixer;


    private void Start()
    {
        //AudioMixer
        if (PlayerPrefs.HasKey("MasterVolPref") && PlayerPrefs.HasKey("MasterSliderValue"))
        {
            mainMixer.SetFloat("MasterVol", PlayerPrefs.GetFloat("MasterVolPref"));
            masterSlider.value = PlayerPrefs.GetFloat("MasterSliderValue");
        }

        if (PlayerPrefs.HasKey("MusicVolPref") && PlayerPrefs.HasKey("MusicSliderValue"))
        {
            mainMixer.SetFloat("MusicVol", PlayerPrefs.GetFloat("MusicVolPref"));
            musicSlider.value = PlayerPrefs.GetFloat("MusicSliderValue");
        }

        if (PlayerPrefs.HasKey("SFXVolPref") && PlayerPrefs.HasKey("SFXSliderValue"))
        {
            mainMixer.SetFloat("SFXVol", PlayerPrefs.GetFloat("SFXVolPref"));
            sfxSlider.value = PlayerPrefs.GetFloat("SFXSliderValue");
        }
    }

    //VolumeSliders
    public void SetMasterVolume(float sliderValue)
    {
        mainMixer.SetFloat("MasterVol", Mathf.Log10(sliderValue) * 20);
        PlayerPrefs.SetFloat("MasterVolPref", Mathf.Log10(sliderValue) * 20);
        PlayerPrefs.SetFloat("MasterSliderValue", sliderValue);
    }

    public void SetMusicVolume(float sliderValue)
    {
        mainMixer.SetFloat("MusicVol", Mathf.Log10(sliderValue) * 20);
        PlayerPrefs.SetFloat("MusicVolPref", Mathf.Log10(sliderValue) * 20);
        PlayerPrefs.SetFloat("MusicSliderValue", sliderValue);
    }

    public void SetSFXVolume(float sliderValue)
    {
        mainMixer.SetFloat("SFXVol", Mathf.Log10(sliderValue) * 20);
        PlayerPrefs.SetFloat("SFXVolPref", Mathf.Log10(sliderValue) * 20);
        PlayerPrefs.SetFloat("SFXSliderValue", sliderValue);
    }
    //
}
