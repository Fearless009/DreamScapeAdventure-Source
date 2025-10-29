using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBattle : MonoBehaviour
{
    /*
     * public:
     */

    public static BossBattle instance;
    public Transform bossBattleCameraTransform;
    public float cameraSpeed;

    public int threshold1;
    public int threshold2;
    public float activeTime;
    public float fadeoutTime;
    public float inactiveTime;
    public Transform[] spawnPoints;
    public float moveSpeed;
    public Transform bossSpriteTransform;

    public float timeBetweenShots1;
    public float timeBetweenShots2;
    public GameObject fireball;
    public Transform fireballSpawnPoint;
    public int collisionDamage;
    public GameObject rewardDrop;
    /*
     * private
     */
    private CameraController cameraController;

    private float activeCounter;
    private float fadeCounter;
    private float inactiveCounter;
    private Transform targetPoint;
    private Animator animator;
    private SpriteRenderer theSR;
    private float shotCounter;
    private bool battleEnded;
    private bool playerDied;


    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        //Initial Camera Lock and disabling player movement while camera is moving.
        cameraController = FindObjectOfType<CameraController>();
        cameraController.enabled = false;
        PlayerHealthController.instance.GetComponent<PlayerController>().cineCameraOn(2.5f);
        //

        theSR = GetComponentInChildren<SpriteRenderer>();
        activeCounter = activeTime;
        animator = GetComponentInChildren<Animator>();

        shotCounter = 3f;

        AudioManager.instance.PlayBossMusic();
    }

    void Update()
    {
        //Initial Camera Lock
        cameraController.transform.position = Vector3.MoveTowards(
            cameraController.transform.position,
            bossBattleCameraTransform.position,
            cameraSpeed * Time.deltaTime
            );
        //

        //Always keeping checking for which direction our sprite is looking towards.
        FlipSprite();

        if (!battleEnded && !playerDied)
        {
            if (BossHealthController.instance.currentHealth > threshold1)
            {
                //In First Phase of fight.
                if (activeCounter > 0)
                {
                    activeCounter -= Time.deltaTime;
                    if (activeCounter <= 0)
                    {
                        fadeCounter = fadeoutTime;
                        animator.SetTrigger("VanishTrigger");
                    }

                    shotCounter -= Time.deltaTime;
                    if (shotCounter <= 0)
                    {
                        shotCounter = timeBetweenShots1;
                        SpawnFireball();
                    }
                }
                else if (fadeCounter > 0)
                {
                    fadeCounter -= Time.deltaTime;
                    if (fadeCounter <= 0)
                    {
                        bossSpriteTransform.gameObject.SetActive(false);
                        inactiveCounter = inactiveTime;
                    }
                }
                else if (inactiveCounter > 0)
                {
                    inactiveCounter -= Time.deltaTime;
                    if (inactiveCounter <= 0)
                    {
                        bossSpriteTransform.position = spawnPoints[Random.Range(0, spawnPoints.Length)].position;
                        bossSpriteTransform.gameObject.SetActive(true);
                        activeCounter = activeTime;
                        shotCounter = timeBetweenShots1;
                    }
                }
            }
            //Second Phase
            else
            {
                if (targetPoint == null)
                {
                    targetPoint = bossSpriteTransform;
                    fadeCounter = fadeoutTime;
                    animator.SetTrigger("VanishTrigger");
                }
                else
                {
                    if (Vector3.Distance(bossSpriteTransform.position, targetPoint.position) > 0.02f)
                    {
                        bossSpriteTransform.position = Vector3.MoveTowards(
                            bossSpriteTransform.position,
                            targetPoint.position,
                            moveSpeed * Time.deltaTime
                            );

                        if (Vector3.Distance(bossSpriteTransform.position, targetPoint.position) <= 0.02f)
                        {
                            fadeCounter = fadeoutTime;
                            animator.SetTrigger("VanishTrigger");
                        }

                        shotCounter -= Time.deltaTime;
                        if (shotCounter <= 0)
                        {
                            if (BossHealthController.instance.currentHealth > threshold2)
                            {
                                shotCounter = timeBetweenShots1;
                            }
                            else
                            {
                                shotCounter = timeBetweenShots2;
                            }

                            SpawnFireball();
                        }
                    }
                    else if (fadeCounter > 0)
                    {
                        fadeCounter -= Time.deltaTime;
                        if (fadeCounter <= 0)
                        {
                            bossSpriteTransform.gameObject.SetActive(false);
                            inactiveCounter = inactiveTime;
                        }
                    }
                    else if (inactiveCounter > 0)
                    {
                        inactiveCounter -= Time.deltaTime;
                        if (inactiveCounter <= 0)
                        {
                            bossSpriteTransform.position = spawnPoints[Random.Range(0, spawnPoints.Length)].position;
                            targetPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
                            int whileBreaker = 0;
                            while (targetPoint.position == bossSpriteTransform.position && whileBreaker < 100)
                            {
                                targetPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
                                whileBreaker++;
                            }
                            bossSpriteTransform.gameObject.SetActive(true);


                            if (BossHealthController.instance.currentHealth > threshold2)
                            {
                                shotCounter = timeBetweenShots1;
                            }
                            //Third Phase
                            else
                            {
                                shotCounter = timeBetweenShots2;
                            }
                        }
                    }
                }
            }
        }
        else if (battleEnded && !playerDied)
        {
            fadeCounter -= Time.deltaTime;
            if (fadeCounter <= 0)
            {
                if (rewardDrop != null)
                {
                    rewardDrop.SetActive(true);
                    rewardDrop.transform.SetParent(null);
                }

                cameraController.enabled = true;
                gameObject.SetActive(false);
                AudioManager.instance.PlayLevelMusic();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            PlayerHealthController.instance.DamagePlayer(collisionDamage);
        }
    }

    public void EndBattle()
    {
        battleEnded = true;
        fadeCounter = fadeoutTime;
        animator.SetTrigger("VanishTrigger");
        bossSpriteTransform.gameObject.GetComponent<Collider2D>().enabled = false;
        BossFireball[] fireballsOnScene = FindObjectsOfType<BossFireball>();
        if (fireballsOnScene.Length > 0)
        {
            foreach (BossFireball fireball in fireballsOnScene)
            {
                Destroy(fireball.gameObject);
            }
        }

    }

    public void PlayerDied()
    {
        playerDied = true;
    }

    void FlipSprite()
    {
        GameObject player = PlayerHealthController.instance.gameObject;
        if (player.transform.position.x > theSR.transform.position.x)
        {
            theSR.transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else
        {
            theSR.transform.localScale = Vector3.one;
        }
    }

    void SpawnFireball()
    {
        Instantiate(fireball, fireballSpawnPoint.position, Quaternion.identity);
        AudioManager.instance.PlaySFXAdjusted(2);
    }
}
