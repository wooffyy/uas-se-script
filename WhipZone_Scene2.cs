using UnityEngine;

public class WhipZoneScene2 : MonoBehaviour
{
    public AudioSource whipAudio;
    
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("Player tidak punya PlayerHealth component!");
            return;
        }

        Debug.Log("Player hit whip zone in Scene 2!");
        
        whipAudio.Play();
        // Damage player (ini akan trigger death event kalau HP jadi 0)
        playerHealth.TakeDamage(10);
    }
}