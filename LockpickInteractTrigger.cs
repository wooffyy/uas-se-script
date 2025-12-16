using UnityEngine;

public class LockpickInteractTrigger : MonoBehaviour
{
    public GameObject lockpickingUI; // Canvas minigame
    public GameObject player;
    
    private bool canInteract = false;
    private bool isMinigameActive = false;

    void Update()
    {
        if (canInteract && !isMinigameActive && Input.GetKeyDown(KeyCode.E))
        {
            StartMinigame();
        }
    }

    void StartMinigame()
    {
        isMinigameActive = true;
        
        // Show UI
        if (lockpickingUI != null)
        {
            lockpickingUI.SetActive(true);
        }
        
        // Disable player movement
        if (player != null)
        {
            var controller = player.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
            }
            
            // Disable mouse look (sesuaikan dengan FPS controller kamu)
            var fpsController = player.GetComponentInChildren<MonoBehaviour>();
            if (fpsController != null)
            {
                fpsController.enabled = false;
            }
        }
        
        // Show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        // Hide interact prompt
        if (InteractPromptUI.instance != null)
        {
            InteractPromptUI.instance.Hide();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = true;
            
            if (InteractPromptUI.instance != null)
            {
                InteractPromptUI.instance.Show("[E] Unlock Cage");
            }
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