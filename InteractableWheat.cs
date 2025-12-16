using UnityEngine;

public class WheatInteractable : MonoBehaviour
{
    private bool playerInRange = false;
    private bool collected = false;

    void Update()
    {
        if (playerInRange && !collected && Input.GetKeyDown(KeyCode.E))
        {
            CollectWheat();
        }
    }

    void CollectWheat()
    {
        collected = true;

        // Tambah count
        GameManager.Instance.AddWheat(1);

        InteractPromptUI.instance.Hide();

        Debug.Log("Wheat collected!");

        // Destroy bareng prompt supaya bersih
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !collected)
        {
            playerInRange = true;
            InteractPromptUI.instance.Show("[E] Pick Wheat");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (!collected)
                InteractPromptUI.instance.Hide();
        }
    }
}
