using UnityEngine;

public class QTETrigger : MonoBehaviour
{
    [Header("QTE Settings")]
    public KeyCode requiredKey = KeyCode.A;
    public float qteTimeLimit = 4f;
    public int damageOnFail = 50;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;
            Debug.Log($"QTE Trigger {gameObject.name}: Key {requiredKey}, Time {qteTimeLimit}s");

            // Start QTE
            if (QTEManager.Instance != null)
            {
                QTEManager.Instance.StartQTE(requiredKey, qteTimeLimit, damageOnFail);
            }
        }
    }
}