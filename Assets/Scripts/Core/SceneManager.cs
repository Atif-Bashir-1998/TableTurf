using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneManager : MonoBehaviour
{
    // 1. --- Enum for Scene Names ---
    public enum SceneName
    {
        // This MUST match the name of the scene that contains this script at the start.
        MainMenu, 
        
        // Other scenes that the manager can load:
        Level_Tabletop,
        Level_Tutorial,
        GameOver
    }

    // 2. --- Singleton Pattern ---
    public static SceneManager Instance { get; private set; }

    [Header("Configuration")]
    [Tooltip("The time delay before loading starts, useful for showing UI fade-outs.")]
    [SerializeField] private float loadDelayTime = 0.5f;

    private void Awake()
    {
        // Implement the Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            // IMPORTANT: Makes the SceneManager persist across scenes.
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            // Destroy duplicate instances
            Destroy(gameObject);
        }
        
        // At this point, the MainMenu scene is the only one loaded.
        // All other scene loading must be initiated via the public LoadScene method.
        Debug.Log($"SceneManager Initialized. Current Scene: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}");
    }

    // 3. --- Public Scene Loading Function (Main Entry Point) ---

    /// <summary>
    /// Loads a specified scene using its Enum identifier.
    /// </summary>
    /// <param name="scene">The target scene name from the SceneName Enum.</param>
    public void LoadScene(SceneName scene)
    {
        // Convert the Enum to its string name
        string sceneToLoad = scene.ToString();

        if (!Application.CanStreamedLevelBeLoaded(sceneToLoad))
        {
            Debug.LogError($"SceneManager: Scene '{sceneToLoad}' is not in the Build Settings or does not exist.");
            return;
        }

        // Start the loading coroutine
        StartCoroutine(LoadSceneAsyncRoutine(sceneToLoad));
    }

    // 4. --- Asynchronous Loading Coroutine ---

    private IEnumerator LoadSceneAsyncRoutine(string sceneName)
    {
        // Optional: Delay the start of loading (for transition effects)
        yield return new WaitForSeconds(loadDelayTime);

        // Start the asynchronous loading operation
        // This function will unload the current scene before loading the new one.
        AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            // Loading progress feedback can go here
            yield return null; 
        }
        
        Debug.Log($"Scene '{sceneName}' loaded successfully.");
    }

    // --- Utility Function to Load the Main Menu ---
    /// <summary>
    /// Utility function to easily load the main menu from any script.
    /// </summary>
    public void LoadMainMenu()
    {
        LoadScene(SceneName.MainMenu);
    }
    
    // --- Example Usage Function ---
    public void QuitGame()
    {
        Debug.Log("Quitting Application.");
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}