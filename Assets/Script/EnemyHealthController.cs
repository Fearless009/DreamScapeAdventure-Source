using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealthController : MonoBehaviour
{
    /*
     * public:
     */

    public int totalHealth = 3;
    public GameObject deathFX;

    /*
     * private:
     */

    public void DamageEnemy(int damageAmount)
    {
        totalHealth -= damageAmount;

        if (totalHealth <= 0)
        {
            if (deathFX != null)
            {
                Instantiate(deathFX, transform.position, transform.rotation);
            }
            AudioManager.instance.PlaySFX(8);
            Destroy(gameObject);
        }
    }
}

