using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SliderValues : MonoBehaviour
{
    public static SliderValues instance;
    public float masterSliderStoredValue;
    public float musicSliderStoredValue;
    public float sfxSliderStoredValue;
    private void Awake()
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

    public void UpdateSliderValues()
    {
        masterSliderStoredValue = PlayerPrefs.GetFloat("MasterSliderValue");
        musicSliderStoredValue = PlayerPrefs.GetFloat("MusicSliderValue");
        sfxSliderStoredValue = PlayerPrefs.GetFloat("SFXSliderValue");
    }
}
