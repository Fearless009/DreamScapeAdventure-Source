using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthController : MonoBehaviour
{
    /*
     * public:
     */

    public static BossHealthController instance;
    public Slider healthSlider;
    public int currentHealth = 30;


    /*
     * private:
     */
    private BossBattle bossBattle;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        bossBattle = GetComponent<BossBattle>();
        healthSlider.maxValue = currentHealth;
        healthSlider.value = currentHealth;
    }
    
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            bossBattle.EndBattle();
            AudioManager.instance.PlaySFX(6);
        }
        else
        {
            AudioManager.instance.PlaySFXAdjusted(7);
        }

        healthSlider.value = currentHealth;
    }
}
