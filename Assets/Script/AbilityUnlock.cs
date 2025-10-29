using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AbilityUnlock : MonoBehaviour
{
    public bool unlockDoubleJump;
    public bool unlockDash;
    public bool upgradeStats;
    public float manaRegenRate = 1f;
    public float maxMana = 10f;
    public int maxHealth = 10;
    public GameObject pickupFX;
    public string unlockMessage;
    public TMP_Text unlockText;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            AudioManager.instance.PlaySFX(20);
            PlayerAbilityTracker player = other.GetComponentInParent<PlayerAbilityTracker>();

            if (unlockDash)
            {
                player.bCanDash = true;
                PlayerPrefs.SetInt("DashUnlocked", 1);
            }

            if (unlockDoubleJump)
            {
                player.bCanDoubleJump = true;
                PlayerPrefs.SetInt("DoubleJumpUnlocked", 1);
            }

            if (upgradeStats)
            {
                player.maxHealth = maxHealth;
                player.maxMana = maxMana;
                player.manaRegenRate = manaRegenRate;
                PlayerHealthController.instance.UpdateMaxHealth();
            }

            Instantiate(pickupFX, transform.position, Quaternion.identity);
            unlockText.transform.parent.SetParent(null);
            unlockText.transform.parent.position = transform.position;
            unlockText.text = unlockMessage;
            unlockText.gameObject.SetActive(true);
            Destroy(unlockText.transform.parent.gameObject, 2.3f); ;
            Destroy(gameObject);
        }
    }
}
