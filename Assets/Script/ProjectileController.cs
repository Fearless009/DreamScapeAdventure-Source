using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    /*
     * public:
     */
    public float projectileSpeed;
    public Rigidbody2D rb;
    public Vector2 moveDirection;
    public GameObject impactFX;
    public int damageAmountRoamer = 1;
    public int damageAmountFlyer = 1;
    public int damageAmountReaper = 1;

    /*
     * private:
     */

    private void Start()
    {
        AudioManager.instance.PlaySFXAdjusted(10);
    }

    void Update()
    {
        rb.velocity = moveDirection * projectileSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "GhostRoamer")
        {
            other.GetComponent<EnemyHealthController>().DamageEnemy(damageAmountRoamer);
        }

        if (other.tag == "GhostFlyer")
        {
            other.GetComponent<EnemyHealthController>().DamageEnemy(damageAmountFlyer);
        }

        if (other.tag == "Reaper")
        {
            BossHealthController.instance.TakeDamage(damageAmountReaper);
        }

        if (impactFX != null)
        {
            Instantiate(impactFX, transform.position, Quaternion.identity);
        }
        AudioManager.instance.PlaySFXAdjusted(18);
        Destroy(gameObject);
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

}
