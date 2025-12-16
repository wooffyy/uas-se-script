using UnityEngine;
using TMPro;
using System.Collections;

public class IntroScene3 : MonoBehaviour
{
    [Header("Intro")]
    public CanvasGroup introGroup;
    public float showDuration = 2f;

    private Canvas healthBarCanvas;
    private Canvas objectiveCanvas;

    void Start()
    {
        // AUTO-FIND UI CANVASES
        FindGameUICanvases();
        
        // HIDE UI saat intro
        HideGameUI();
        
        StartCoroutine(IntroRoutine());
    }

    void FindGameUICanvases()
    {
        // Find all canvases in scene (including DDOL)
        Canvas[] allCanvases = FindObjectsOfType<Canvas>(true); // true = include inactive
        
        foreach (Canvas canvas in allCanvases)
        {
            // Identify by GameObject name or component
            if (canvas.name.Contains("Health") || canvas.name.Contains("Persistent"))
            {
                healthBarCanvas = canvas;
                Debug.Log($"✅ Found health bar canvas: {canvas.name}");
            }
            else if (canvas.name.Contains("Objective") || canvas.name.Contains("UI Manager"))
            {
                objectiveCanvas = canvas;
                Debug.Log($"✅ Found objective canvas: {canvas.name}");
            }
        }

        // Fallback: Find by checking components
        if (healthBarCanvas == null)
        {
            // Cari canvas yang punya HealthBarUI atau sejenisnya
            foreach (Canvas canvas in allCanvases)
            {
                if (canvas.GetComponentInChildren<UnityEngine.UI.Image>() != null)
                {
                    // Check if it's health bar (misalnya ada "HealthBarFill")
                    UnityEngine.UI.Image[] images = canvas.GetComponentsInChildren<UnityEngine.UI.Image>();
                    foreach (var img in images)
                    {
                        if (img.name.Contains("Health") || img.name.Contains("healthBarFill"))
                        {
                            healthBarCanvas = canvas;
                            Debug.Log($"✅ Found health bar canvas via image: {canvas.name}");
                            break;
                        }
                    }
                }
            }
        }

        if (objectiveCanvas == null)
        {
            // Cari canvas yang punya UIManager component
            UIManager uiManager = FindObjectOfType<UIManager>();
            if (uiManager != null)
            {
                objectiveCanvas = uiManager.GetComponent<Canvas>();
                Debug.Log($"✅ Found objective canvas via UIManager: {objectiveCanvas.name}");
            }
        }
    }

    void HideGameUI()
    {
        if (healthBarCanvas != null)
        {
            healthBarCanvas.enabled = false;
            Debug.Log("🔇 Health bar hidden during intro");
        }
        else
        {
            Debug.LogWarning("⚠️ Health bar canvas not found!");
        }

        if (objectiveCanvas != null)
        {
            objectiveCanvas.enabled = false;
            Debug.Log("🔇 Objective UI hidden during intro");
        }
        else
        {
            Debug.LogWarning("⚠️ Objective canvas not found!");
        }
    }

    void ShowGameUI()
    {
        if (healthBarCanvas != null)
        {
            healthBarCanvas.enabled = true;
            Debug.Log("✅ Health bar shown");
        }

        if (objectiveCanvas != null)
        {
            objectiveCanvas.enabled = true;
            Debug.Log("✅ Objective UI shown");
        }
    }

    IEnumerator IntroRoutine()
    {
        introGroup.alpha = 1f;

        yield return new WaitForSeconds(showDuration);

        // Fade out intro
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            introGroup.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }

        introGroup.gameObject.SetActive(false);

        // SHOW UI setelah intro selesai
        ShowGameUI();
        
        Debug.Log("✅ Intro complete, game UI shown");
    }
}