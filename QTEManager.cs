using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class QTEManager : MonoBehaviour
{
    public static QTEManager Instance;

    [Header("UI")]
    public Canvas qteCanvas;
    public TMP_Text qteKeyText; // Display key (e.g., "A")
    public Image qteTimerFill; // Fill bar untuk timer
    public Image qteTimerBackground; // Background bar (optional)

    [Header("Player")]
    private GameObject player;
    private CharacterController playerController;

    private bool qteActive = false;
    private KeyCode currentKey;
    private float currentTimeLimit;
    private int currentDamage;
    private float qteTimer;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Hide QTE UI by default
        if (qteCanvas != null)
        {
            qteCanvas.gameObject.SetActive(false);
        }

        // Find player
        player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerController = player.GetComponent<CharacterController>();
        }
    }

    public void StartQTE(KeyCode key, float timeLimit, int damage)
    {
        if (qteActive) return;

        currentKey = key;
        currentTimeLimit = timeLimit;
        currentDamage = damage;
        qteTimer = timeLimit;
        qteActive = true;

        // Show QTE UI
        if (qteCanvas != null)
        {
            qteCanvas.gameObject.SetActive(true);
        }

        if (qteKeyText != null)
        {
            qteKeyText.text = $"{key.ToString()}";
        }

        // Reset fill bar (full)
        if (qteTimerFill != null)
        {
            qteTimerFill.fillAmount = 1f;
        }

        // LOCK PLAYER MOVEMENT
        LockPlayer();

        // Play gunshot
        if (GameManager_Scene4.Instance != null)
        {
            GameManager_Scene4.Instance.PlayGunshotSound();
        }

        Debug.Log($"⏱️ QTE Started: Press {key} in {timeLimit}s or take {damage} damage!");
    }

    void Update()
    {
        
        if (!qteActive) return;

        qteTimer -= Time.deltaTime;

        // Update fill bar using SCALE (alternative method)
        if (qteTimerFill != null)
        {
            float fillPercent = qteTimer / currentTimeLimit;
            
            // Scale X dari 1.0 → 0.0
            Vector3 scale = qteTimerFill.rectTransform.localScale;
            scale.x = Mathf.Clamp01(fillPercent);
            qteTimerFill.rectTransform.localScale = scale;
            
            Debug.Log($"Timer: {qteTimer:F2}s | Scale X: {scale.x:F2}");
        }

        // Check input
        if (Input.GetKeyDown(currentKey))
        {
            QTESuccess();
        }

        // Check timeout
        if (qteTimer <= 0f)
        {
            QTEFail();
        }
    }

    void QTESuccess()
    {
        Debug.Log($"✅ QTE SUCCESS! Pressed {currentKey} in time!");
        EndQTE();
    }

    void QTEFail()
    {
        Debug.Log($"❌ QTE FAILED! Didn't press {currentKey} in time. Taking {currentDamage} damage!");

        // Apply damage
        if (player != null)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(currentDamage);
            }
        }

        EndQTE();
    }

    void EndQTE()
    {
        qteActive = false;

        // Hide QTE UI
        if (qteCanvas != null)
        {
            qteCanvas.gameObject.SetActive(false);
        }

        // UNLOCK PLAYER MOVEMENT
        UnlockPlayer();
    }

    void LockPlayer()
    {
        if (playerController != null)
        {
            playerController.enabled = false;
            Debug.Log("🔒 Player movement LOCKED for QTE");
        }
    }

    void UnlockPlayer()
    {
        if (playerController != null)
        {
            playerController.enabled = true;
            Debug.Log("🔓 Player movement UNLOCKED after QTE");
        }
    }
}