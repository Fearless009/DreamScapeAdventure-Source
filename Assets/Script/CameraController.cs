using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class CameraController : MonoBehaviour
{
    /*
     * public:
     */
    public BoxCollider2D boundsBox;


    /*
     * private:
     */
    private GameObject player;
    private float halfHeight;
    private float halfWidth;

    void Start()
    {
        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            if (player != null)
            {
                player = PlayerHealthController.instance.gameObject;
            }
            AudioManager.instance.PlayLevelMusic();
        }


        halfHeight = Camera.main.orthographicSize;
        halfWidth = halfHeight * Camera.main.aspect;
    }

    void Update()
    {
        if (player != null)
        {
            transform.position = new Vector3(
                Mathf.Clamp(player.transform.position.x, boundsBox.bounds.min.x + halfWidth, boundsBox.bounds.max.x - halfWidth),
                Mathf.Clamp(player.transform.position.y, boundsBox.bounds.min.y + halfHeight, boundsBox.bounds.max.y - halfHeight),
                transform.position.z);
        }
        else
        {
            if (SceneManager.GetActiveScene().name != "MainMenu")
            {
                player = PlayerHealthController.instance.gameObject;
            }
        }
    }
}
