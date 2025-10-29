using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioSource[] sfxAudioArray;
    public AudioSource mainMenuMusic;
    public AudioSource bossMusic;
    public AudioSource levelMusic;

    private void Awake()
    {
        instance = this;
    }

    public void PlayMainMenuMusic()
    {
        levelMusic.Stop();
        bossMusic.Stop();
        mainMenuMusic.Play();
    }
    public void StopMusic()
    {
        levelMusic.Stop();
        bossMusic.Stop();
        mainMenuMusic.Stop();
    }

    public void PlayLevelMusic()
    {
        if (!levelMusic.isPlaying)
        {
            bossMusic.Stop();
            mainMenuMusic.Stop();
            levelMusic.Play();
        }
    }

    public void PlayBossMusic()
    {
        levelMusic.Stop();
        mainMenuMusic.Stop();
        bossMusic.Play();
    }
     
    public void PlaySFX(int sfxToPlay)
    {
        sfxAudioArray[sfxToPlay].Play();
    }

    public void PlaySFXAdjusted(int sfxToAdjust)
    {
        sfxAudioArray[sfxToAdjust].pitch = Random.Range(0.8f, 1.2f);
        PlaySFX(sfxToAdjust);
    }

    public void StopSFX(int sfxToStop)
    {
        sfxAudioArray[sfxToStop].Stop();
    }
}
