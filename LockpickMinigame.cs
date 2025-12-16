using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class LockpickingMinigame : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform bar;
    public RectTransform movingLine;
    public RectTransform successZone;
    public Image successZoneFill;
    public Text instructionText;
    public Canvas lockpickingCanvas; // Reference to hide after complete
    
    [Header("Game Settings")]
    public int totalStages = 3;
    private int currentStage = 0;
    
    [Header("Stage Difficulties - CONFIGURED IN CODE")]
    private LockpickStage[] stages;
    
    [Header("Feedback")]
    public Color successColor = Color.green;
    public Color failColor = Color.red;
    
    [Header("Audio")]
    public AudioSource backgroundMusic;
    
    private float linePosition = 0f;
    private float lineDirection = 1f;
    private bool isActive = false;
    private bool canInput = true;

    void Awake()
    {
        Debug.Log("=== INITIALIZING STAGES ===");
        
        stages = new LockpickStage[3];
        
        stages[0] = new LockpickStage();
        stages[0].successZoneWidth = 0.3f;
        stages[0].successZonePosition = 0.5f;
        stages[0].randomPosition = false;
        stages[0].lineSpeed = 1.0f;
        
        stages[1] = new LockpickStage();
        stages[1].successZoneWidth = 0.2f;
        stages[1].successZonePosition = 0.5f;
        stages[1].randomPosition = true;
        stages[1].lineSpeed = 1.5f;
        
        stages[2] = new LockpickStage();
        stages[2].successZoneWidth = 0.15f;
        stages[2].successZonePosition = 0.5f;
        stages[2].randomPosition = true;
        stages[2].lineSpeed = 2.0f;
        
        for (int i = 0; i < stages.Length; i++)
        {
            Debug.Log($"Stage {i+1}: Width={stages[i].successZoneWidth}, Speed={stages[i].lineSpeed}");
        }
    }

    void Start()
    {
        // Don't auto-start
    }

    public void StartMinigame()
    {
        Debug.Log("=== STARTING MINIGAME ===");
        
        if (stages == null || stages.Length == 0)
        {
            Debug.LogError("❌ STAGES NOT INITIALIZED!");
            return;
        }
        
        Debug.Log($"✅ Ready to play: {stages.Length} stages");
        
        // START BACKGROUND MUSIC (LOOP)
        PlayBackgroundMusic();
        
        currentStage = 0;
        SetupStage(currentStage);
    }

    void PlayBackgroundMusic()
    {
        if (backgroundMusic != null)
        {
            backgroundMusic.loop = true;
            backgroundMusic.Play();
            Debug.Log("🎵 Background music started (looping)");
        }
        else
        {
            Debug.LogWarning("Background music AudioSource not assigned!");
        }
    }

    void StopBackgroundMusic()
    {
        if (backgroundMusic != null && backgroundMusic.isPlaying)
        {
            backgroundMusic.Stop();
            Debug.Log("🔇 Background music stopped");
        }
    }

    void Update()
    {
        if (!isActive) return;

        float currentSpeed = stages[currentStage].lineSpeed;
        linePosition += lineDirection * currentSpeed * Time.deltaTime;

        if (linePosition >= 1f)
        {
            linePosition = 1f;
            lineDirection = -1f;
        }
        else if (linePosition <= 0f)
        {
            linePosition = 0f;
            lineDirection = 1f;
        }

        UpdateLinePosition();

        if (canInput && Input.GetKeyDown(KeyCode.E))
        {
            CheckSuccess();
        }
    }

    void SetupStage(int stageIndex)
    {
        if (stageIndex >= stages.Length)
        {
            CompleteMinigame();
            return;
        }

        LockpickStage stage = stages[stageIndex];
        
        Debug.Log($"=== SETUP STAGE {stageIndex+1} ===");

        float barWidth = bar.rect.width;
        float zoneWidth = barWidth * stage.successZoneWidth;
        
        successZone.sizeDelta = new Vector2(zoneWidth, successZone.sizeDelta.y);
        
        float zonePosition = stage.successZonePosition;
        if (stage.randomPosition)
        {
            float minPos = 0.15f;
            float maxPos = 0.85f - stage.successZoneWidth;
            zonePosition = Random.Range(minPos, maxPos);
        }
        
        float zoneX = (zonePosition - 0.5f) * barWidth;
        successZone.anchoredPosition = new Vector2(zoneX, 0);
        
        linePosition = 0f;
        lineDirection = 1f;
        
        if (instructionText != null)
        {
            instructionText.text = $"Press E in Green Area ({currentStage + 1}/{totalStages})";
        }
        
        if (successZoneFill != null)
        {
            successZoneFill.color = Color.yellow;
        }
        
        isActive = true;
        canInput = true;
        
        Debug.Log($"✅ Stage {currentStage + 1}/{totalStages} READY!");
    }

    void UpdateLinePosition()
    {
        float barWidth = bar.rect.width;
        float lineX = (linePosition - 0.5f) * barWidth;
        movingLine.anchoredPosition = new Vector2(lineX, 0);
    }

    void CheckSuccess()
    {
        canInput = false;

        float lineX = movingLine.anchoredPosition.x;
        float zoneX = successZone.anchoredPosition.x;
        float zoneHalfWidth = successZone.sizeDelta.x * 0.5f;
        
        float zoneMin = zoneX - zoneHalfWidth;
        float zoneMax = zoneX + zoneHalfWidth;
        
        float tolerance = 2f;
        bool isSuccess = (lineX >= (zoneMin - tolerance)) && (lineX <= (zoneMax + tolerance));

        Debug.Log($"Line: {lineX:F1}, Zone: [{zoneMin:F1} to {zoneMax:F1}] => {(isSuccess ? "✅ SUCCESS" : "❌ FAIL")}");

        if (isSuccess)
        {
            StartCoroutine(OnSuccess());
        }
        else
        {
            StartCoroutine(OnFail());
        }
    }

    IEnumerator OnSuccess()
    {
        isActive = false;
        
        if (successZoneFill != null)
        {
            successZoneFill.color = successColor;
        }
    
        Debug.Log($"✅ STAGE {currentStage + 1} SUCCESS!");
        
        yield return new WaitForSeconds(0.5f);
        
        if (successZoneFill != null)
        {
            successZoneFill.color = Color.yellow;
        }
        
        currentStage++;
        SetupStage(currentStage);
    }

    IEnumerator OnFail()
    {
        isActive = false;
        
        if (successZoneFill != null)
        {
            successZoneFill.color = failColor;
        }
        
        StopBackgroundMusic();
        
        Debug.Log("❌ FAILED! Resetting to Stage 1...");
        
        yield return new WaitForSeconds(1f);
        
        if (successZoneFill != null)
        {
            successZoneFill.color = Color.yellow;
        }
        
        PlayBackgroundMusic();
        
        currentStage = 0;
        SetupStage(currentStage);
    }

    void CompleteMinigame()
    {
        Debug.Log("🎉 ALL STAGES COMPLETED!");
        
        StopBackgroundMusic();
        
        StartCoroutine(EscapeFromCage());
    }

    IEnumerator EscapeFromCage()
    {
        isActive = false;
        
        // Show success message
        if (instructionText != null)
        {
            instructionText.text = "UNLOCKED!";
        }
        
        Debug.Log("🎉 Cage unlocked! Preparing escape...");
        
        // Wait for player to see message
        yield return new WaitForSeconds(1.5f);
        
        // HIDE LOCKPICKING UI
        HideLockpickingUI();
        
        // Respawn player outside cage
        if (GameManager_Scene3.Instance != null)
        {
            GameManager_Scene3.Instance.respawnPlayer();
            Debug.Log("✅ Player respawned outside cage");
        }
        else
        {
            Debug.LogError("❌ GameManager_Scene3 not found!");
        }
        
        // Small delay
        yield return new WaitForSeconds(0.5f);
        
        // Re-enable player movement
        EnablePlayerMovement();
    }

    void HideLockpickingUI()
    {
        if (lockpickingCanvas != null)
        {
            lockpickingCanvas.gameObject.SetActive(false);
            Debug.Log("🔇 Lockpicking UI hidden");
        }
        else
        {
            // Fallback: try to find canvas
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                canvas.gameObject.SetActive(false);
                Debug.Log("🔇 Lockpicking UI hidden (fallback)");
            }
            else
            {
                Debug.LogWarning("⚠️ Lockpicking Canvas not found!");
            }
        }
    }

    void EnablePlayerMovement()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("⚠️ Player not found!");
            return;
        }
        
        // Enable CharacterController
        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = true;
        }
        
        // Lock cursor back to gameplay mode
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        Debug.Log("✅ Player controls re-enabled");
    }

    void OnDestroy()
    {
        StopBackgroundMusic();
    }
}

[System.Serializable]
public class LockpickStage
{
    public float successZoneWidth = 0.2f;
    public float successZonePosition = 0.5f;
    public bool randomPosition = false;
    public float lineSpeed = 1f;
}
