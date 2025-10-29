using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePlayer : MonoBehaviour
{

    /*
     * public:
     */

    public int damageAmount = 1;
    public float reverseImpactForce = 1300f;
    public bool destroyOnDamage;
    public GameObject destroyFX;

    /*
     * private:
     */
    private GhostRoamerController roamerController;

    private void Start()
    {
        roamerController = GetComponent<GhostRoamerController>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            DealDamage();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            DealDamage();
        }
    }

    void DealDamage()
    {
        PlayerHealthController.instance.DamagePlayer(damageAmount);

        if (destroyOnDamage)
        {
            if (destroyFX != null)
            {
                Instantiate(destroyFX, transform.position, Quaternion.identity);
            }
            AudioManager.instance.PlaySFX(8);
            Destroy(gameObject);
        }

        if (gameObject.tag == "GhostRoamer")
        {
            roamerController.ReverseImpactForce(reverseImpactForce);
        }
    }
}
