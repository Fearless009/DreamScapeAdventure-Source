using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{

    /*
     * public:
     */
    public Rigidbody2D theRB;
    public float moveSpeed;
    public float jumpForce;
    public LayerMask groundLayer;
    public Transform groundPoint;
    public ProjectileController projectileToFire;
    public Transform projectileSpawnPoint;
    public GameObject projectileSpawnFX;
    public float dashSpeed;
    public float dashTime;
    public SpriteRenderer theSR;
    public SpriteRenderer afterImage;
    public float afterImageLifetime;
    public float timeBetweenAfterImages;
    public Color afterImageColor;
    public float dashCooldownDelay;
    public bool bCanMove;
    public Animator animator;
    public float currentMana;
    public float dashCooldownCounter;
    public bool canDoubleJumpForUI;


    /*
     * private:
     */

    private bool bIsOnGround;
    private bool bCanDoubleJump;
    private float dashCounter;
    private float afterImageCounter;
    private PlayerAbilityTracker abilities;
    private bool bCanShoot;
    private float manaRegenCounter;
    private float manaRegenCooldown;
    private bool bCanManaRegen = true;
    private int manaSliderCurrent;
    private int manaSliderMax;
    private float cineCameraCounter;
    private bool cinematicCameraOn;


    void Start()
    {
        bCanMove = true;
        abilities = GetComponent<PlayerAbilityTracker>();
        animator = GetComponentInChildren<Animator>();
        dashSpeed = 100f;
        dashTime = 0.3f;
        afterImageLifetime = 0.5f;
        timeBetweenAfterImages = 0.03333334f;
        dashCooldownDelay = 1f;
        manaRegenCooldown = 0.5f;
        currentMana = abilities.maxMana;
        manaSliderMax = System.Convert.ToInt32(abilities.maxMana);
        cineCameraCounter = 0f;
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "VictoryScene")
        {
            gameObject.SetActive(false);
        }

        bIsOnGround = Physics2D.OverlapCircle(groundPoint.position, 1f, groundLayer);
        bCanManaRegen = true;
        Move();
        Jump();
        Shoot();
        Dash();
        ManaTracker();
        SetAnimVariables();
        if (UIController.instance != null)
        {
            UIController.instance.UpdateMana(manaSliderCurrent, manaSliderMax);
        }


        // Disabling movement when Camera is in cinematic mode.
        // Call function cineCameraOn() from other class to start this method.
        // Being called when camera moves into places when boss battle starts.
        if (cineCameraCounter > 0)
        {
            cineCameraCounter -= Time.deltaTime;
            cinematicCameraOn = true;
        }
        else if (cineCameraCounter <= 0)
        {
            cinematicCameraOn = false;
        }
        bCanMove = cinematicCameraOn ? false : true;
        //
    }

    void Move()
    {
        if (bCanMove && Time.timeScale != 0f)
        {
            float moveDirection = Input.GetAxisRaw("Horizontal");
            theRB.velocity = new Vector2(moveDirection * moveSpeed, theRB.velocity.y);

            //Handling direction change
            if (Input.GetAxisRaw("Horizontal") == -1)
            {
                transform.localScale = new Vector3(-1f, 1f, 1f);
            }
            else if (Input.GetAxisRaw("Horizontal") == 1)
            {
                transform.localScale = Vector3.one;
            }
        }
        else
        {
            theRB.velocity = Vector2.zero;
        }
    }

    void Jump()
    {
        if (Input.GetButtonDown("SpaceBar") && Time.timeScale != 0f && bCanMove && (bIsOnGround || (bCanDoubleJump && abilities.bCanDoubleJump)))
        {
            if (bIsOnGround)
            {
                bCanDoubleJump = true;
                AudioManager.instance.PlaySFXAdjusted(16);
            }
            else
            {
                bCanDoubleJump = false;
                animator.SetTrigger("DoubleJumpTrigger");
                AudioManager.instance.PlaySFXAdjusted(13);
            }
            theRB.velocity = new Vector2(theRB.velocity.x, jumpForce); //JumpLine
        }

        //Updating UI Icon for DoubleJump
        if (!bCanDoubleJump)
        {
            canDoubleJumpForUI = false;
        }
        
        if (bIsOnGround)
        {
            canDoubleJumpForUI = true;
        }
    }

    void Shoot()
    {
        if (Input.GetButtonDown("Fire1") && bCanShoot && Time.timeScale != 0f)
        {
            manaRegenCounter = manaRegenCooldown;

            //Projectile Object
            ProjectileController projectile = Instantiate(projectileToFire, projectileSpawnPoint.position, projectileSpawnPoint.rotation);
            projectile.moveDirection = new Vector2(transform.localScale.x, 0f);

            //Projectile Effect
            Quaternion ForwardRotation = new Quaternion(0f, 200f, 0f, 150f);
            Instantiate(projectileSpawnFX, projectileSpawnPoint.position, ForwardRotation);

            //Mana Deduction
            currentMana -= 3;
        }
    }

    void Dash()
    {
        if (dashCooldownCounter > 0)
        {
            dashCooldownCounter -= Time.deltaTime;
        }
        else
        {
            if (Input.GetButtonDown("Fire2") && abilities.bCanDash)
            {
                AudioManager.instance.PlaySFXAdjusted(11);
                dashCounter = dashTime;
                ShowAfterImage();
            }
        }

        if (dashCounter > 0)
        {
            bCanMove = false;
            dashCounter -= Time.deltaTime;
            theRB.velocity = new Vector2(dashSpeed * transform.localScale.x, theRB.velocity.y); //DashLine
            afterImageCounter -= Time.deltaTime;

            if (afterImageCounter <= 0)
            {
                ShowAfterImage();
            }

            dashCooldownCounter = dashCooldownDelay; //Set it last otherwise lines below this will return
        }
        else
        {
            bCanMove = true;
        }
    }

    public void ShowAfterImage()
    {
        SpriteRenderer image = Instantiate(afterImage, transform.position, transform.rotation);
        image.sprite = theSR.sprite;
        image.transform.localScale = transform.localScale;
        image.color = afterImageColor;
        Destroy(image.gameObject, afterImageLifetime);

        afterImageCounter = timeBetweenAfterImages;
    }

    void ManaTracker()
    {
        // Max and Min value of currentMana
        if (currentMana < 0)
        {
            currentMana = 0;
        } 
        else if (currentMana > abilities.maxMana)
        {
            currentMana = abilities.maxMana;
        }

        // bCanShoot
        if (currentMana >= 3)
        {
            bCanShoot = true;
        }
        else
        {
            bCanShoot = false;
        }

        if (manaRegenCounter > 0)
        {
            manaRegenCounter -= Time.deltaTime;
            bCanManaRegen = false;
        }
        else
        {
            manaRegenCounter = 0;
            bCanManaRegen = true;
        }

        // Mana Regen
        if (currentMana < abilities.maxMana && bCanManaRegen)
        {
            currentMana += Time.deltaTime * abilities.manaRegenRate;
        }

        manaSliderCurrent = System.Convert.ToInt32(currentMana);
        manaSliderMax = System.Convert.ToInt32(abilities.maxMana);
    }

    void SetAnimVariables()
    {
        animator.SetFloat("AnimSpeed", Mathf.Abs(theRB.velocity.x));
        animator.SetBool("AnimOnGround", bIsOnGround);
        //bIsOnGround = Physics2D.OverlapCircle(groundPoint.position, 1f, groundLayer);
        //Declared above
    }

    public void cineCameraOn(float durationToDisableMovement)
    {
        cineCameraCounter = durationToDisableMovement;
    }
}
