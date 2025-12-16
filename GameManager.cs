using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player References")]
    public GameObject player;
    public PlayerHealth playerHealth;

    [Header("Wheat System")]
    public int wheatCollected = 0;
    public int wheatNeeded = 10;

    private bool finalWheatPhase = false;
    private bool continuousDamageRunning = false;

    [Header("Whip Punishment")]
    public Transform respawnPoint;
    public AudioSource whipAudio;
    public CanvasGroup fadeScreen;
    private bool whipLocked = false;
    private bool isTransitioning = false;

    [Header("Game Over UI")]
    public CanvasGroup gameOverScreen;
    public Canvas objectiveCanvas;
    private bool gameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        Debug.Log("Active Scene: " + SceneManager.GetActiveScene().name);
        Debug.Log("Loaded Scenes Count: " + SceneManager.sceneCount);

        for(int i = 0; i < SceneManager.sceneCount; i++)
        {
            Debug.Log("Scene " + i + ": " + SceneManager.GetSceneAt(i).name);
        }

        // Find player kalau belum di-assign
        if (player == null)
        {
            player = GameObject.FindWithTag("Player");
        }

        if (player != null && playerHealth == null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        // Monitor player health untuk critical HP dan death
        if (playerHealth != null && !isTransitioning)
        {
            // Cek critical HP (<=10)
            if (playerHealth.IsCritical())
            {
                PlayerReachedCriticalHP();
            }

            // Cek death
            if (playerHealth.IsDead() && !gameOver)
            {
                TriggerGameOver();
            }
        }
    }

    // Dipanggil dari WheatInteractable.cs
    public void AddWheat(int amount)
    {
        Debug.Log("HP PLAYER = " + playerHealth.currentHealth);
        Debug.Log("Wheat Collected = " + wheatCollected);
        Debug.Log("FinalWheatPhase = " + finalWheatPhase);

        if (isTransitioning) return;

        wheatCollected += amount;

        // Update UI
        UIManager.Instance.UpdateWheatText(wheatCollected, wheatNeeded);

        // Jika 9 wheat → mulai countdown
        if (wheatCollected == 9 && !finalWheatPhase)
        {
            StartCoroutine(FinalWheatCountdown());
        }
    }

    public void PlayerReachedCriticalHP()
    {
        if (isTransitioning) return;
        
        Debug.Log("Player reached critical HP! Transitioning to Scene 2...");
        isTransitioning = true;
    
        SceneManager.LoadScene("Scene2_Lockpick", LoadSceneMode.Single);
    }

    // ============================
    //    FINAL WHEAT COUNTDOWN
    // ============================

    IEnumerator FinalWheatCountdown()
    {
        finalWheatPhase = true;

        // Timer 15 detik
        yield return new WaitForSeconds(15f);

        // Jika HP tinggal 10 → langsung pindah scene
        if (playerHealth.currentHealth <= 10)
        {
            PlayerReachedCriticalHP();
            yield break;
        }

        // Jika HP >10 → mulai continuous damage
        StartCoroutine(ContinuousDamage());
    }

    // ============================
    //     CONTINUOUS DAMAGE
    // ============================

    IEnumerator ContinuousDamage()
    {
        if (continuousDamageRunning) yield break;
        continuousDamageRunning = true;

        while (playerHealth.currentHealth > 10)
        {
            playerHealth.TakeDamage(10);
            
            if (whipAudio != null)
            {
                whipAudio.Play();
            }
            
            yield return new WaitForSeconds(5f);
        }

        // Setelah HP <= 10, trigger transisi
        if (playerHealth.currentHealth <= 10)
        {
            PlayerReachedCriticalHP();
        }
    }

    // ============================
    //     WHIP PUNISHMENT ZONES
    // ============================

    public void TriggerWhipPunishment()
    {
        if (whipLocked) return;

        whipLocked = true;
        StartCoroutine(WhipRoutine());
    }

    IEnumerator WhipRoutine()
    {
        // Fade to black
        yield return StartCoroutine(FadeToBlack(1f));

        if (whipAudio != null)
        {
            whipAudio.Play();
        }
        
        playerHealth.TakeDamage(10);

        // Respawn player
        if (respawnPoint != null)
        {
            player.transform.position = respawnPoint.position;
        }

        yield return new WaitForSeconds(2f);

        // Fade from black
        yield return StartCoroutine(FadeFromBlack(1f));

        whipLocked = false;
    }

    IEnumerator FadeToBlack(float dur)
    {
        float t = 0;
        while (t < dur)
        {
            t += Time.deltaTime;
            fadeScreen.alpha = Mathf.Lerp(0, 1, t / dur);
            yield return null;
        }
    }

    IEnumerator FadeFromBlack(float dur)
    {
        float t = 0;
        while (t < dur)
        {
            t += Time.deltaTime;
            fadeScreen.alpha = Mathf.Lerp(1, 0, t / dur);
            yield return null;
        }
    }

    public void TriggerGameOver()
    {
        if (gameOver) return;
        gameOver = true;

        Debug.Log("Game Over triggered in Scene 1!");
        StartCoroutine(GameOverRoutine());
    }

    IEnumerator GameOverRoutine()
    {
        // HIDE CANVAS OBJECTIVE (TAMBAH INI)
        if (objectiveCanvas != null)
        {
            objectiveCanvas.enabled = false;
        }
        gameOverScreen.gameObject.SetActive(true);

        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime;
            gameOverScreen.alpha = Mathf.Lerp(0, 1, t);
            yield return null;
        }
    }
}