using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeScript : MonoBehaviour
{
    /*
     * public
     */
    public Sprite greenTile;
    public Sprite redTile;
    public bool badTile;
    public GameObject redTileDestroyFX;

    /*
     * private
     */
    private SpriteRenderer theSR;
    private Rigidbody2D theRB;

    void Start()
    {
        theSR = GetComponent<SpriteRenderer>();
        theRB = GetComponent<Rigidbody2D>();
        if (badTile)
        {
            gameObject.layer = 0;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (badTile)
            {
                theSR.sprite = redTile;
                theRB.bodyType = RigidbodyType2D.Dynamic;
                theRB.gravityScale = 10f;
                StartCoroutine(BadTileCo());
            }
            else
            {
                theSR.sprite = greenTile;
            }
            AudioManager.instance.PlaySFXAdjusted(4);
        }

        if (other.gameObject.tag == "Spike")
        {
            if (redTileDestroyFX != null)
            {
                Instantiate(redTileDestroyFX, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
     
    IEnumerator BadTileCo()
    {
        yield return new WaitForSeconds(0.15f);
        gameObject.layer = 3;
    }
}
