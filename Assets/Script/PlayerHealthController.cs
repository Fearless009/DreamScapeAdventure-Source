using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealthController : MonoBehaviour
{
    /*
     * public:
     */
    //[HideInInspector]

    public static PlayerHealthController instance;
    public float iFrameLength;
    public float flashLength;
    public SpriteRenderer playerSprite;
    public GameObject deathVFX;

    /*
     * private
     */
    private float iFrameCounter;
    private float flashCounter;
    private PlayerAbilityTracker abilities;
    private int currentHealth;
    private int maxHealth;
    private PlayerController playerController;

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

    void Start()
    {
        abilities = GetComponent<PlayerAbilityTracker>();
        playerController = GetComponent<PlayerController>();
        maxHealth = abilities.maxHealth;
        currentHealth = maxHealth;
        if (UIController.instance != null)
        {
            UIController.instance.UpdateHealth(currentHealth, maxHealth);
        }
    }

    void Update()
    {
        if (iFrameCounter > 0)
        {
            iFrameCounter -= Time.deltaTime;
            flashCounter -= Time.deltaTime;

            if (flashCounter <= 0)
            {
                playerSprite.enabled = !playerSprite.enabled;
                flashCounter = flashLength;
            }
        }
        else
        {
            playerSprite.enabled = true;

            flashCounter = 0f;
        }
    }

    public void DamagePlayer(int damageAmount)
    {
        if (iFrameCounter <= 0)
        {
            currentHealth -= damageAmount;
            if (currentHealth <= 0)
            {
                currentHealth = 0;
                gameObject.SetActive(false);  // This is the 1st implementation of respawn system.
                Instantiate(deathVFX, transform.position, Quaternion.identity);
                playerController.currentMana = abilities.maxMana;
                AudioManager.instance.PlaySFX(1);
                UIController.instance.GameOver();
                if (BossBattle.instance != null)
                {
                    BossBattle.instance.PlayerDied();
                }
            }
            else
            {
                iFrameCounter = iFrameLength;
                AudioManager.instance.PlaySFXAdjusted(15);
            }
            UIController.instance.UpdateHealth(currentHealth, maxHealth);
        }
    }

    public void UpdateMaxHealth()
    {
        maxHealth = abilities.maxHealth;
        UIController.instance.UpdateHealth(currentHealth, maxHealth);
    }

    public void HealPlayer(int healAmount)
    {
        currentHealth += healAmount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        UIController.instance.UpdateHealth(currentHealth, maxHealth);
    }
    
    public void FillHealth()
    {
        currentHealth = maxHealth;
        //UIController.instance.UpdateHealth(currentHealth, maxHealth);
    }
}
