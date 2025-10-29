using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostFlyerController : MonoBehaviour
{
    /*
     * public:
     */

    public float rangeToStartChase;
    public float moveSpeed;
    public float turnSpeed;
    public AudioSource wingsFlapSFX;

    /*
     * private:
     */
    private bool bIsChasing;
    private Transform player;
    private Animator animator;

    void Start()
    {
        player = PlayerHealthController.instance.transform;
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (!bIsChasing)
        {
            if (Vector3.Distance(transform.position, player.position) < rangeToStartChase)
            {
                bIsChasing = true;
                animator.SetBool("isChasing", true);
                //AudioManager.instance.PlaySFX(5); Instead of playing it from Audio Manager, we will play it from the gameObject, so that
                                                    //it stops playing after its destroyed
                wingsFlapSFX.Play();
            }
        }
        else
        {
            if (player.gameObject.activeSelf)
            {
                Vector3 direction = transform.position - player.position;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;
                Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

                //transform.position = Vector3.MoveTowards(transform.position, player.position,moveSpeed * Time.deltaTime);
                transform.position += transform.up * moveSpeed * Time.deltaTime;
            }
        }

        if (!player.gameObject.activeSelf && animator != null)
        {
            animator.SetBool("isChasing", false);
        }
    }
}
