using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public AudioSource hurtSound;

    public Image healthBarFill;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(90f);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (hurtSound != null)
        {
            hurtSound.Play();
        }
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthUI();

        Debug.Log($"Player took {damage} damage. Current HP: {currentHealth}");
    }

    public bool IsCritical()
    {
        return currentHealth <= 10 && currentHealth > 0;
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    public void Heal(){
        currentHealth = maxHealth;
        UpdateHealthUI();
        Debug.Log("Player healed!");
    }

    void UpdateHealthUI()
    {
        if (healthBarFill != null)
        {
            float percent = currentHealth / maxHealth;

            // scale X berdasarkan health
            healthBarFill.rectTransform.localScale = new Vector3(percent, 1f, 1f);
        }
    }
}