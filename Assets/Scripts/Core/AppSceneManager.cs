using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AppSceneManager : MonoBehaviour
{
    // 1. --- Enum for Scene Names (Prevents Typos) ---
    public enum GameScene
    {
        Menu,
        Game,
        // GameOver,
        Credits
    }

    // 2. --- Singleton Pattern ---
    // Allows easy access like: AppSceneManager.Instance.LoadScene(AppSceneManager.GameScene.Game);
    public static AppSceneManager Instance { get; private set; }

    [Header("Configuration")]
    [Tooltip("Delay before the scene starts loading (e.g., for fade-out effects).")]
    [SerializeField] private float loadDelayTime = 0.5f;

    private void Awake()
    {
        // Enforce Singleton pattern and ensure persistence
        if (Instance == null)
        {
            Instance = this;
            // Keeps the manager active across scene changes
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            // Destroy duplicate instances
            Destroy(gameObject);
        }
    }

    // 3. --- Public Scene Loading Function (Main Entry Point) ---

    /// <summary>
    /// Loads a specified scene using its Enum identifier, replacing the current scene.
    /// </summary>
    /// <param name="scene">The target scene name from the GameScene Enum.</param>
    public void LoadScene(GameScene scene)
    {
        // Convert the Enum to its string name for the Unity API
        string sceneToLoad = scene.ToString();

        if (!Application.CanStreamedLevelBeLoaded(sceneToLoad))
        {
            Debug.LogError($"AppSceneManager: Scene '{sceneToLoad}' is not in the Build Settings or does not exist.");
            return;
        }

        // Start the loading coroutine for an asynchronous transition
        StartCoroutine(LoadSceneAsyncRoutine(sceneToLoad));
    }

    // 4. --- Asynchronous Loading Coroutine ---

    private IEnumerator LoadSceneAsyncRoutine(string sceneName)
    {
        // 1. Wait for delay (for smooth transitions)
        yield return new WaitForSeconds(loadDelayTime);

        // 2. Start the asynchronous loading operation
        AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);

        // 3. Wait until the new scene is fully loaded
        while (!operation.isDone)
        {
            // Optional: You can use operation.progress to update a loading bar here.
            yield return null; 
        }
        
        Debug.Log($"Scene '{sceneName}' loaded successfully.");
    }
}