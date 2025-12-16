using UnityEngine;

public class EndingTrigger : MonoBehaviour
{
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;
            Debug.Log("Ending triggered!");

            if (GameManager_Scene4.Instance != null)
            {
                GameManager_Scene4.Instance.TriggerEnding();
            }
        }
    }
}