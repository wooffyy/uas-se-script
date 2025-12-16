using UnityEngine;

public class CageLockInteract : MonoBehaviour
{
    [Header("Minigame")]
    public GameObject lockpickingCanvas; // Canvas_Lockpicking
    public LockpickingMinigame minigameScript; // Script minigame
    
    private bool canInteract = false;
    private bool minigameStarted = false;

    void Update()
    {
        if (canInteract && !minigameStarted && Input.GetKeyDown(KeyCode.E))
        {
            StartMinigame();
        }
    }

    void StartMinigame()
    {
        Debug.Log("Starting lockpicking minigame...");
        minigameStarted = true;
        
        // Show canvas
        if (lockpickingCanvas != null)
        {
            lockpickingCanvas.SetActive(true);
        }
        else
        {
            Debug.LogError("Lockpicking Canvas is not assigned!");
            return;
        }
        
        // Start minigame logic
        if (minigameScript != null)
        {
            minigameScript.StartMinigame();
        }
        else
        {
            Debug.LogError("Minigame Script is not assigned!");
        }
        
        // Hide interact prompt
        if (InteractPromptUI.instance != null)
        {
            InteractPromptUI.instance.Hide();
        }
        
        // Disable player movement
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
            }
        }
        
        // Show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !minigameStarted)
        {
            canInteract = true;
            
            if (InteractPromptUI.instance != null)
            {
                InteractPromptUI.instance.Show("[E] Unlock Cage");
            }
            
            Debug.Log("Player can interact with cage lock");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = false;
            
            if (InteractPromptUI.instance != null)
            {
                InteractPromptUI.instance.Hide();
            }
        }
    }
}