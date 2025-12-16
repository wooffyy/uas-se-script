using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager_Scene3 : MonoBehaviour
{
    public static GameManager_Scene3 Instance;
    [Header("Player")]
    public PlayerHealth playerHealth;
    public Transform playerSpawnPoint;
    public Transform respawnPoint;
    private GameObject player;

    void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            playerHealth.Heal();

            if (playerSpawnPoint != null)
            {
                player.transform.position = playerSpawnPoint.position;
                player.transform.rotation = playerSpawnPoint.rotation;
                
            }

            UIManagerScene3.Instance.SetObjective("Open the cage");
            Debug.Log($"Player found in Scene 3! Current HP: {playerHealth.currentHealth}");
        }
        else
        {
            Debug.LogError("Player tidak ditemukan! Pastikan Player memakai tag 'Player'.");
        }
    }

    public void respawnPlayer(){
        if (respawnPoint != null && player != null)
        {
            player.transform.position = respawnPoint.position;
            player.transform.rotation = respawnPoint.rotation;
            UIManagerScene3.Instance.SetObjective("Escape");
        }
        else if (respawnPoint == null)
        {
            Debug.LogError("respawnPoint is not assigned!");
        }
        else if (player == null)
        {
            Debug.LogError("Player is not assigned!");
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}

