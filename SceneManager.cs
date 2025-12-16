using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class CutsceneManager : MonoBehaviour
{
    [Header("Fade Screen")]
    public CanvasGroup fadeScreen;
    
    [Header("Subtitle")]
    public Canvas subtitleCanvas; // Canvas subtitle
    
    [Header("Timing")]
    [Tooltip("Durasi fade in (dari hitam ke transparan)")]
    public float fadeInDuration = 2f;
    
    [Tooltip("Durasi cutscene visible (alpha 0, scene terlihat)")]
    public float cutsceneDuration = 5f;
    
    [Tooltip("Durasi fade out (dari transparan ke hitam)")]
    public float fadeOutDuration = 2f;
    
    [Header("Audio")]
    public AudioSource bossThemeMusic;
    
    [Header("Scene Transition")]
    public string nextSceneName = "Scene4_Escape";
    
    private bool cutsceneStarted = false;

    void Start()
    {
        // HIDE SUBTITLE dulu (akan dimunculkan di phase 2)
        if (subtitleCanvas != null)
        {
            subtitleCanvas.enabled = false;
        }
        
        StartCutscene();
    }

    void StartCutscene()
    {
        if (cutsceneStarted) return;
        cutsceneStarted = true;
        
        Debug.Log("=== CUTSCENE STARTED ===");
        
        PlayBossTheme();
        StartCoroutine(CutsceneSequence());
    }

    void PlayBossTheme()
    {
        if (bossThemeMusic != null)
        {
            bossThemeMusic.loop = true;
            bossThemeMusic.Play();
            Debug.Log("🎵 Boss theme started");
        }
        else
        {
            Debug.LogWarning("⚠️ Boss theme not assigned!");
        }
    }

    IEnumerator CutsceneSequence()
    {
        // PHASE 1: Fade IN
        Debug.Log("📽️ Phase 1: Fade IN");
        yield return StartCoroutine(FadeIn(fadeInDuration));
        
        // PHASE 2: Cutscene visible - SHOW SUBTITLE
        Debug.Log("📽️ Phase 2: Cutscene playing");
        ShowSubtitle();
        yield return new WaitForSeconds(cutsceneDuration);
        
        // PHASE 3: Fade OUT - HIDE SUBTITLE
        Debug.Log("📽️ Phase 3: Fade OUT");
        HideSubtitle();
        yield return StartCoroutine(FadeOut(fadeOutDuration));
        
        // PHASE 4: Load next scene
        Debug.Log("📽️ Phase 4: Loading next scene");
        LoadNextScene();
    }

    void ShowSubtitle()
    {
        if (subtitleCanvas != null)
        {
            subtitleCanvas.enabled = true;
            Debug.Log("📝 Subtitle shown");
        }
    }

    void HideSubtitle()
    {
        if (subtitleCanvas != null)
        {
            subtitleCanvas.enabled = false;
            Debug.Log("🔇 Subtitle hidden");
        }
    }

    IEnumerator FadeIn(float duration)
    {
        if (fadeScreen == null)
        {
            Debug.LogWarning("⚠️ Fade screen not assigned!");
            yield break;
        }
        
        fadeScreen.alpha = 1f;
        float elapsed = 0f;
        float targetAlpha = 0f;
        float targetElapsedTime = duration * 0.2f;
        
        while (elapsed < targetElapsedTime)
        {
            elapsed += Time.deltaTime;
            targetAlpha = Mathf.Lerp(1f, 0f, elapsed / targetElapsedTime);
            fadeScreen.alpha = Mathf.Lerp(1f, targetAlpha, elapsed / duration);
            yield return null;
        }
        
        fadeScreen.alpha = targetAlpha;
        Debug.Log("✅ Fade IN complete");
    }

    IEnumerator FadeOut(float duration)
    {
        if (fadeScreen == null)
        {
            Debug.LogWarning("⚠️ Fade screen not assigned!");
            yield break;
        }
        
        fadeScreen.alpha = 0f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            fadeScreen.alpha = Mathf.Lerp(0f, 1f, elapsed / duration);
            yield return null;
        }
        
        fadeScreen.alpha = 1f;
        Debug.Log("✅ Fade OUT complete");
    }

    void LoadNextScene()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("❌ Next scene name is empty!");
            return;
        }
        
        Debug.Log($"🎬 Loading: {nextSceneName}");
        SceneManager.LoadScene(nextSceneName, LoadSceneMode.Single);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space))
        {
            SkipCutscene();
        }
    }

    void SkipCutscene()
    {
        Debug.Log("⏭️ Cutscene skipped");
        StopAllCoroutines();
        
        if (fadeScreen != null)
        {
            fadeScreen.alpha = 1f;
        }
        
        LoadNextScene();
    }
}
