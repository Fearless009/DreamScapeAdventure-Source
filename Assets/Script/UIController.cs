using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    /*
     *  public:
     */
    public static UIController instance;
    public TMP_Text memoryFragmentsText;
    public Slider healthSlider;
    public Slider manaSlider;
    public GameObject GameOverScreen;
    public GameObject PauseScreen;
    public GameObject OptionScreen;
    public int memoryFragmentsCount;
    public Image dashImg;
    public Sprite dashCross;
    public Sprite dashTick;
    public Image doubleJumpImg;
    public Sprite doubleJumpCross;
    public Sprite doubleJumpTick;
    /*
     * private:
     */
    PlayerAbilityTracker playerAbilityTracker;
    PlayerController playerController;

    void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        playerAbilityTracker = PlayerHealthController.instance.gameObject.GetComponent<PlayerAbilityTracker>();
        playerController = PlayerHealthController.instance.gameObject.GetComponent<PlayerController>();
    }

    void Update()
    {   
        if  (SceneManager.GetActiveScene().name != "MainMenu")
        {
            if (playerAbilityTracker.bCanDash && playerController.dashCooldownCounter <= 0)
            {
                dashImg.sprite = dashTick;
            }
            else
            {
                dashImg.sprite = dashCross;
            }

            if (playerAbilityTracker.bCanDoubleJump && playerController.canDoubleJumpForUI)
            {
                doubleJumpImg.sprite = doubleJumpTick;
            }
            else
            {
                doubleJumpImg.sprite = doubleJumpCross;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }
    }

    [ContextMenu("Increase Score")]
    public void AddMemoryFragments(int Amount)
    {
        memoryFragmentsCount += Amount;
        memoryFragmentsText.text = memoryFragmentsCount.ToString() + "/5";
    }

    public void UpdateHealth(int currentHealth, int maxHealth)
    {
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;
    }

    public void UpdateMana(int currentMana, int maxMana)
    {
        manaSlider.maxValue = maxMana;
        manaSlider.value = currentMana;
    }

    public void GameOver()
    {
        GameOverScreen.SetActive(true);
    }

    public void RestartLevel() 
    {
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        RespawnController.instance.player = PlayerHealthController.instance.gameObject;
        RespawnController.instance.Respawn();
        
    }
    public void ExitGame()
    {
        Application.Quit();
    }

    public void TogglePause()
    {
        if (OptionScreen.activeSelf)
        {
            OptionScreen.SetActive(false);
            PauseScreen.SetActive(true);
            Time.timeScale = 0f;
        }

        if (!PauseScreen.activeSelf)
        {
            PauseScreen.SetActive(true);
            Time.timeScale = 0f;
        }
        else if (PauseScreen.activeSelf)
        {
            PauseScreen.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
        Destroy(PlayerHealthController.instance.gameObject);
        //PlayerHealthController.instance.gameObject.SetActive(false);
    }

    public void OptionsButton()
    {
        if (OptionScreen != null && PauseScreen != null)
        {
            if (!OptionScreen.activeSelf)
            {
                OptionScreen.SetActive(true);
                PauseScreen.SetActive(false);
            }
            else
            {
                OptionScreen.SetActive(false);
                PauseScreen.SetActive(true);
            }
        }
    }

    public void OptionsToPauseScreen()
    {
        if (OptionScreen != null && PauseScreen != null)
        {
            if (OptionScreen.activeSelf)
            {
                OptionScreen.SetActive(false);
                PauseScreen.SetActive(true);
            }
        }
    }
}
