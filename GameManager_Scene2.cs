using UnityEngine;
using TMPro;
using System.Collections;

public class GameManagerScene2 : MonoBehaviour
{
    public static GameManagerScene2 Instance;

    [Header("Player")]
    public PlayerHealth playerHealth;
    public Transform playerSpawnPoint;

    [Header("Game Over UI")]
    public CanvasGroup gameOverScreen;
    public TMP_Text gameOverText;
    public Canvas sceneCanvas; // ← TAMBAH INI (Canvas Scene 2)

    private bool gameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();

            if (playerSpawnPoint != null)
            {
                player.transform.position = playerSpawnPoint.position;
                player.transform.rotation = playerSpawnPoint.rotation;
            }

            Debug.Log($"Player found in Scene 2! Current HP: {playerHealth.currentHealth}");
        }
        else
        {
            Debug.LogError("Player tidak ditemukan! Pastikan Player memakai tag 'Player'.");
        }
    }

    void Update()
    {
        if (playerHealth != null && playerHealth.IsDead() && !gameOver)
        {
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        if (gameOver) return;
        gameOver = true;

        Debug.Log("Game Over triggered in Scene 2!");
        StartCoroutine(GameOverRoutine_Scene2());
    }

    IEnumerator GameOverRoutine_Scene2()
    {
        // HIDE CANVAS OBJECTIVE (TAMBAH INI)
        if (sceneCanvas != null)
        {
            sceneCanvas.enabled = false;
        }

        // Show game over screen
        if (gameOverScreen != null)
        {
            gameOverScreen.gameObject.SetActive(true);

            float t = 0;
            while (t < 1f)
            {
                t += Time.deltaTime;
                gameOverScreen.alpha = Mathf.Lerp(0, 1f, t);
                yield return null;
            }
        }

        if (gameOverText != null)
        {
            gameOverText.alpha = 1f;
        }

        // Disable player movement
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            var controller = player.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
            }

            // Disable camera movement (kalau pakai FPS controller)
            var fpsController = player.GetComponentInChildren<MonoBehaviour>();
            if (fpsController != null)
            {
                fpsController.enabled = false;
            }
        }

        // Unlock cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}