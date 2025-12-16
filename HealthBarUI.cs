using UnityEngine;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
    [Header("UI Reference")]
    public Image healthBarFill;

    private PlayerHealth playerHealth;

    void Update()
    {
        // Find player kalau belum ada atau null
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<PlayerHealth>();
            }
        }

        // Update health bar
        if (playerHealth != null && healthBarFill != null)
        {
            float fillAmount = (float)playerHealth.currentHealth / playerHealth.maxHealth;
            healthBarFill.fillAmount = fillAmount;
        }
    }
}