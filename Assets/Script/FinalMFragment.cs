using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalMFragment : MonoBehaviour
{
    public GameObject pickupVFX;
    SpriteRenderer theSR;
    BoxCollider2D boxCollider;

    private void Start()
    {
        theSR = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            UIController.instance.AddMemoryFragments(5);
            AudioManager.instance.PlaySFX(0);

            if (pickupVFX != null)
            {
                Instantiate(pickupVFX, transform.position, Quaternion.identity);
            }
            StartCoroutine(VictoryScreenCo());
            theSR.enabled = false;
            boxCollider.enabled = false;
        }
    }

    IEnumerator VictoryScreenCo()
    {
        yield return new WaitForSeconds(2f);
        UIStaticController.instance.StartFadeToBlack();
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("VictoryScene");
        UIStaticController.instance.StartFadeFromBlack();
    }


}
