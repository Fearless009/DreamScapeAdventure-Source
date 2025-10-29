using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MFragmentPickup : MonoBehaviour
{
    public GameObject pickupVFX;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Destroy(gameObject);
            UIController.instance.AddMemoryFragments(1);
            AudioManager.instance.PlaySFX(0);

            if (pickupVFX != null)
            {
                Instantiate(pickupVFX, transform.position, Quaternion.identity);
            }
        }
    }
}