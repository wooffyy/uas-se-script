using UnityEngine;

public class WhipZoneScene1 : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log("Player hit whip zone in Scene 1!");

        // Trigger whip punishment via GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerWhipPunishment();
        }
    }
}