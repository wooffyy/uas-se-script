using UnityEngine;
using System.Collections;

public class MovingWall : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f; // Kecepatan wall bergerak (adjust sesuai kebutuhan)
    public Vector3 moveDirection = Vector3.forward; // Arah gerak (biasanya ke depan)
    
    [Header("Settings")]
    public float startDelay = 2f; // Delay sebelum mulai bergerak (optional)
    public AudioSource gunshotSound;

    private bool isMoving = false;
    private float delayTimer = 0f;

    void Start()
    {
        delayTimer = startDelay;
        
        if (startDelay <= 0f)
        {
            isMoving = true;
        }
    }

    void Update()
    {
        // Handle delay
        if (!isMoving && delayTimer > 0f)
        {
            delayTimer -= Time.deltaTime;
            if (delayTimer <= 0f)
            {
                isMoving = true;
                Debug.Log("🧱 Moving wall started!");
            }
            return;
        }

        // Move forward
        if (isMoving)
        {
            transform.position += moveDirection.normalized * moveSpeed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player caught by moving wall!");
            
            StartCoroutine(CaughtRoutine());
        }
    }

    IEnumerator CaughtRoutine(){
        gunshotSound.Play();
        yield return new WaitForSeconds(0.2f);
        
        if (GameManager_Scene4.Instance != null)
        {
            GameManager_Scene4.Instance.TriggerGameOver();
        }
    }

}