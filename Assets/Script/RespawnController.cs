using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnController : MonoBehaviour
{
    /*
     * public:
     */

    public static RespawnController instance;
    public GameObject player;

    /*
     * private:
     */
    private Vector3 respawnPoint;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        player = PlayerHealthController.instance.gameObject;
        if (player != null)
        {
            respawnPoint = player.transform.position;
        }
    }

    void Update()
    {

    }

    public void Respawn()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        player.transform.position = respawnPoint;
        player.SetActive(true);
        PlayerHealthController.instance.FillHealth();
    }

    public void SetSpawnPoint(Vector3 spawnPoint)
    {
        respawnPoint = spawnPoint;
    }
}
