using UnityEngine.SceneManagement;
using UnityEngine;

public class TriggerBoss : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log("Player will enter Boss cutscene!");
        UnityEngine.SceneManagement.SceneManager.LoadScene("Boss_Cutscene");
    }
}