using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount;
    public GameObject pickupFX;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            AudioManager.instance.PlaySFX(19);
            PlayerHealthController.instance.HealPlayer(healAmount);
            if (pickupFX != null)
            {
                Instantiate(pickupFX, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}
