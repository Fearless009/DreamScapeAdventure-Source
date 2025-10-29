using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossFireball : MonoBehaviour
{
    public float moveSpeed;
    public int damageAmount;
    public GameObject impactFX;

    private Rigidbody2D theRB;
    void Start()
    {
        theRB = GetComponent<Rigidbody2D>(); 

        Vector3 direction = transform.position - PlayerHealthController.instance.transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void Update()
    {
        theRB.velocity = -transform.right * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            PlayerHealthController.instance.DamagePlayer(damageAmount);
        }

        if (impactFX != null)
        {
            Instantiate(impactFX, transform.position, Quaternion.identity);
        }
        AudioManager.instance.PlaySFX(3);
        Destroy(gameObject);
    }
}
