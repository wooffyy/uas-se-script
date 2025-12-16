using UnityEngine;
using TMPro;

public class InteractPromptUI : MonoBehaviour
{
    public static InteractPromptUI instance;

    [Header("UI References")]
    public GameObject promptPanel; // Panel yang akan di-show/hide
    public TMP_Text promptText;

    void Awake()
    {
        // Singleton
        if (instance == null)
        {
            instance = this;
            // JANGAN destroy on load dulu, kita test per-scene dulu
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Default: hide panel (bukan GameObject ini!)
        Hide();
        
        Debug.Log("InteractPromptUI initialized");
    }

    public void Show(string message)
    {
        if (promptPanel != null)
        {
            promptPanel.SetActive(true);
            
            if (promptText != null)
            {
                promptText.text = message;
            }
            
            Debug.Log($"InteractPrompt showing: {message}");
        }
        else
        {
            Debug.LogError("Prompt Panel is not assigned!");
        }
    }

    public void Hide()
    {
        if (promptPanel != null)
        {
            promptPanel.SetActive(false);
        }
    }
}