using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    //GameDriveLine: https://drive.google.com/file/d/1eDMTBko94v2fSy2RzUN9vmnQwL-kjvm6/view?usp=sharing
    public GameObject creditScreen;
    public GameObject optionsScreen;
    public GameObject howToPlayScreen;
    public GameObject mainMenuScreen;
    public GameObject continueButton;
    public PlayerAbilityTracker player;


    private void Start()
    {
        player.gameObject.SetActive(false);
        AudioManager.instance.PlayMainMenuMusic();

        //PlayerPrefs.DeleteAll(); //Deleting key before build

        if (PlayerPrefs.HasKey("ContinueLevel"))
        {
            continueButton.SetActive(true);
        }
    }

    public void PlayButton() //Later renamed to NEWBUTTON
    {
        PlayerPrefs.DeleteKey("PosX");
        PlayerPrefs.DeleteKey("PosY");
        PlayerPrefs.DeleteKey("PosZ");
        PlayerPrefs.DeleteKey("ContinueLevel");
        PlayerPrefs.DeleteKey("DoubleJumpUnlocked");
        PlayerPrefs.DeleteKey("DashUnlocked");
        SceneManager.LoadScene("Level1");
    }


    public void ContinueButton() 
    {
        player.gameObject.SetActive(true);
        player.transform.position = new Vector3(
            PlayerPrefs.GetFloat("PosX"),
            PlayerPrefs.GetFloat("PosY"),
            PlayerPrefs.GetFloat("PosZ")
            );
        if (PlayerPrefs.HasKey("DoubleJumpUnlocked"))
        {
            if (PlayerPrefs.GetInt("DoubleJumpUnlocked") == 1)
            {
                player.bCanDoubleJump = true;
            }
        }

        if (PlayerPrefs.HasKey("DashUnlocked"))
        {
            if (PlayerPrefs.GetInt("DashUnlocked") == 1)
            {
                player.bCanDash = true;
            }
        }

        SceneManager.LoadScene(PlayerPrefs.GetString("ContinueLevel"));
    }

    public void ExitButton()
    {
        Application.Quit();
    }

    public void CreditButton()
    {
        if (creditScreen != null)
        {
            if (!creditScreen.activeSelf)
            {
                creditScreen.SetActive(true);
            }
            else
            {
                creditScreen.SetActive(false);
            }
        }
    }

    public void OptionsButton()
    {
        if (optionsScreen != null && mainMenuScreen != null)
        {
            if (!optionsScreen.activeSelf)
            {
                optionsScreen.SetActive(true);
                mainMenuScreen.SetActive(false);
            }
            else
            {
                optionsScreen.SetActive(false);
                mainMenuScreen.SetActive(true);
            }
        }
    }

    public void OptionsToMainMenu()
    {
        if (optionsScreen != null && mainMenuScreen != null)
        {
            if (optionsScreen.activeSelf)
            {
                optionsScreen.SetActive(false);
                mainMenuScreen.SetActive(true);
            }
        }
    }

    public void HowToPlayButton()
    {
        if (howToPlayScreen != null && mainMenuScreen != null)
        {
            if (!howToPlayScreen.activeSelf)
            {
                howToPlayScreen.SetActive(true);
                mainMenuScreen.SetActive(false);
            }
            else
            {
                howToPlayScreen.SetActive(false);
                mainMenuScreen.SetActive(true);
            }
        }
    }

    public void HowToPlayToMainMenu()
    {
        if (howToPlayScreen != null && mainMenuScreen != null)
        {
            if (howToPlayScreen.activeSelf)
            {
                howToPlayScreen.SetActive(false);
                mainMenuScreen.SetActive(true);
            }
        }
    }
}
