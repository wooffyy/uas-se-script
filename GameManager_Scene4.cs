using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager_Scene4 : MonoBehaviour
{
    public static GameManager_Scene4 Instance;

    [Header("Player")]
    public GameObject player;
    public PlayerHealth playerHealth;
    public Transform playerSpawnPoint;

    [Header("Player Movement Control")]
    public MonoBehaviour playerMovementScript; // Assign FPS movement script
    public MonoBehaviour playerMouseLookScript; // Assign mouse look script

    [Header("UI")]
    public Canvas objectiveCanvas;
    public TMP_Text objectiveText;
    public CanvasGroup gameOverScreen;
    public TMP_Text gameOverText;
    public Canvas endingCanvas;

    [Header("Audio")]
    public AudioSource finalStageMusic; // Final stage BGM (bukan DDOL)
    public AudioSource shootHimVoice; // "Shoot him!" voice
    public AudioSource gunshotSound; // Gunshot SFX untuk setiap QTE
    public AudioSource anonymous;

    private bool gameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        SetupPlayer();
        SetupUI();

        // PENTING: Shoot him DULU, baru music
        PlayShootHimVoice();

        // Delay music sedikit supaya voice kedengeran dulu
        StartCoroutine(PlayMusicAfterDelay(0f));

        // Stop boss theme
        StopBossTheme();
    }

    IEnumerator PlayMusicAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        PlayFinalStageMusic();
    }

    void SetupPlayer()
    {
        // Find player
        if (player == null)
        {
            player = GameObject.FindWithTag("Player");
        }

        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();

            // Spawn di spawn point
            if (playerSpawnPoint != null)
            {
                player.transform.position = playerSpawnPoint.position;
                player.transform.rotation = playerSpawnPoint.rotation;
                ForcePlayerLookForward();
            }

            // RESTRICT MOVEMENT: Only forward (W key)
            RestrictPlayerMovement();

            Debug.Log($"✅ Player setup complete. HP: {playerHealth.currentHealth}");
        }
        else
        {
            Debug.LogError("❌ Player not found!");
        }
    }

    void RestrictPlayerMovement()
    {
        if (player == null) return;

        // Add RestrictedMovementScene4 component
        RestrictedMovementScene4 restriction = player.GetComponent<RestrictedMovementScene4>();
        if (restriction == null)
        {
            restriction = player.AddComponent<RestrictedMovementScene4>();
        }

        // Enable restriction
        restriction.EnableRestriction();

        Debug.Log("🔒 Player movement restricted: W only, camera locked");
    }

    void ForcePlayerLookForward()
{
    // Force player body rotation
    player.transform.rotation = playerSpawnPoint.rotation;
    
    // Force camera rotation (reset pitch/yaw)
    FirstPersonLook look = player.GetComponentInChildren<FirstPersonLook>();
    if (look != null)
        {
            // Reset velocity to zero (ini yang control rotation)
            var velocityField = typeof(FirstPersonLook).GetField("velocity", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (velocityField != null)
            {
                velocityField.SetValue(look, Vector2.zero);
            }
            
            // Reset frame velocity
            var frameVelocityField = typeof(FirstPersonLook).GetField("frameVelocity", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (frameVelocityField != null)
            {
                frameVelocityField.SetValue(look, Vector2.zero);
            }
            
            // Force camera transform to look straight
            Transform cameraTransform = look.transform;
            cameraTransform.localRotation = Quaternion.identity; // Reset to (0,0,0)
            
            Debug.Log("📷 Camera forced to look forward");
        }
    }
    void SetupUI()
    {
        // Show objective
        if (objectiveCanvas != null)
        {
            objectiveCanvas.gameObject.SetActive(true);
        }

        if (objectiveText != null)
        {
            objectiveText.text = "Run";
        }

        // Hide game over & ending
        if (gameOverScreen != null)
        {
            gameOverScreen.gameObject.SetActive(false);
        }

        if (endingCanvas != null)
        {
            endingCanvas.gameObject.SetActive(false);
        }

        Debug.Log("UI setup complete");
    }

    void PlayFinalStageMusic()
    {
        if (finalStageMusic != null)
        {
            finalStageMusic.loop = true;
            finalStageMusic.Play();
            Debug.Log("Final stage music started");
        }
    }

    void PlayShootHimVoice()
    {
        if (shootHimVoice != null)
        {
            shootHimVoice.Play();
            Debug.Log("'Shoot him!' voice played");
        }
    }

    void StopBossTheme()
    {
        // Stop boss theme dari cutscene kalau masih playing
        GameObject bossTheme = GameObject.Find("BossThemeAudio");
        if (bossTheme != null)
        {
            AudioSource audio = bossTheme.GetComponent<AudioSource>();
            if (audio != null && audio.isPlaying)
            {
                audio.Stop();
                Destroy(bossTheme); // Hapus karena sudah ga perlu
                Debug.Log("Boss theme stopped and destroyed");
            }
        }
    }

    public void PlayGunshotSound()
    {
        if (gunshotSound != null)
        {
            gunshotSound.Play();
            Debug.Log("Gunshot sound played");
        }
    }

    public void TriggerGameOver()
    {
        if (gameOver) return;
        gameOver = true;

        Debug.Log("GAME OVER!");
        StartCoroutine(GameOverRoutine());
    }

    IEnumerator GameOverRoutine()
    {
        // Stop music
        if (finalStageMusic != null)
        {
            finalStageMusic.Stop();
        }

        // Disable player
        if (player != null)
        {
            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
            }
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

        // Show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void TriggerEnding()
    {
        Debug.Log("ENDING TRIGGERED!");
        StartCoroutine(EndingRoutine());
    }

    IEnumerator EndingRoutine()
    {
        // Stop music
        if (finalStageMusic != null)
        {
            finalStageMusic.Stop();
        }

        // Hide objective
        if (objectiveCanvas != null)
        {
            objectiveCanvas.gameObject.SetActive(false);
        }

        // Disable player movement
        if (player != null)
        {
            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
            }
        }

        // Show ending canvas
        if (endingCanvas != null)
        {
            endingCanvas.gameObject.SetActive(true);
        }

        if (gunshotSound != null && anonymous != null)
        {
            yield return new WaitForSeconds(2f);
            anonymous.Play();
            yield return new WaitForSeconds(4f);
            gunshotSound.Play();
        }

        // Show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("ABSOLUTE CINEMA");
    }

    void Update()
    {
        // Check death
        if (playerHealth != null && playerHealth.IsDead() && !gameOver)
        {
            TriggerGameOver();
        }
    }
}