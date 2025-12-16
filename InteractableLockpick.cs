using UnityEngine;
using System.Collections;

public class LockpickInteract : MonoBehaviour
{
    public bool canInteract = false;
    public float pickDelay = 5f;

    void Update()
    {
        if (canInteract && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(PickRoutine());
        }
    }

    IEnumerator PickRoutine()
    {
        canInteract = true;
        
        // Hide prompt
        InteractPromptUI.instance.Hide();
        
        // Hide semua children (model)
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
        
        // Disable collider
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = false;
        }
        
        Debug.Log("Lockpick picked! Loading scene in " + pickDelay + " seconds...");
        
        // Wait
        yield return new WaitForSeconds(pickDelay);
        
        // Load scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("Scene3_OpenCage");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = true;
            InteractPromptUI.instance.Show("[E] Pick Lockpick");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = false;
            InteractPromptUI.instance.Hide();
        }
    }
}
