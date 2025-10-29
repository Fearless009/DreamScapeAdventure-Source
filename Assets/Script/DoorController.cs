using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorController : MonoBehaviour
{
    /*
     * public:
     */
    public float distanceToOpen;
    public Transform exitPoint;
    public string levelToLoad;
    public bool CollectedAllMFragments = false;
    public float movePlayerSpeed = 15f;
    /*
     * private:
     */
    private Animator animator;
    private PlayerController player;
    private bool playerExiting;



    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        player = PlayerHealthController.instance.GetComponent<PlayerController>();
    }
    void Update()
    {
        CheckingMFragments();
        
        if (CollectedAllMFragments)
        {
            if (Vector3.Distance(transform.position, player.transform.position) < distanceToOpen)
            {
                animator.SetBool("doorOpen", true);
            }
            else
            {
                animator.SetBool("doorOpen", false);
            }

            if (playerExiting)
            {
                player.transform.position = Vector3.MoveTowards(player.transform.position, exitPoint.position, movePlayerSpeed * Time.deltaTime);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && CollectedAllMFragments)
        {
            if (!playerExiting)
            {
                player.bCanMove = false;
                StartCoroutine(UseDoorCo());
            }
        }
    }

    IEnumerator UseDoorCo()
    {
        playerExiting = true;
        player.animator.enabled = false;
        UIStaticController.instance.StartFadeToBlack();
        yield return new WaitForSeconds(2f);
        RespawnController.instance.SetSpawnPoint(exitPoint.position);
        player.bCanMove = true;
        player.animator.enabled = true;
        UIStaticController.instance.StartFadeFromBlack();

        PlayerPrefs.SetString("ContinueLevel", levelToLoad);
        PlayerPrefs.SetFloat("PosX", exitPoint.position.x);
        PlayerPrefs.SetFloat("PosY", exitPoint.position.y);
        PlayerPrefs.SetFloat("PosZ", exitPoint.position.z);

        SceneManager.LoadScene(levelToLoad); //public string levelToLoad; is declared above
    }

    void CheckingMFragments()
    {
        if (UIController.instance.memoryFragmentsCount >= 5)
        {
            CollectedAllMFragments = true;
        }
    }
}
