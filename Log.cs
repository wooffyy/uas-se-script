using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoadDebugger : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.LogError($"SCENE LOADED: {scene.name} | Mode: {mode} | Time: {Time.time}");
        Debug.LogError($"Stack Trace: {System.Environment.StackTrace}");
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}