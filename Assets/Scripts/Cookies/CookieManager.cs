using UnityEngine;
using System.Collections.Generic;

public class CookieManager : MonoBehaviour
{
    [Header("Setup")]
    [Tooltip("The prefab of the cookie to be spawned.")]
    [SerializeField] private GameObject cookiePrefab;
    
    [Tooltip("The empty GameObject under which all cookies will be placed.")]
    [SerializeField] private Transform cookieSpawner;

    [Tooltip("The number of cookies to spawn at the start.")]
    [SerializeField] private int initialCookieCount = 7;

    [Header("Runtime Data")]
    // List to keep track of all active cookie GameObjects (optional but useful)
    private List<GameObject> activeCookies = new List<GameObject>(); 
    private int remainingCookies;

    void Start()
    {
        if (cookiePrefab == null)
        {
            Debug.LogError("Cookie Prefab is not assigned in the CookieManager.");
            return;
        }

        if (cookieSpawner == null)
        {
            Debug.LogError("Cookie Spawner Transform is not assigned in the CookieManager. Using this manager's transform instead.");
            cookieSpawner = this.transform;
        }

        // Initialize the count
        remainingCookies = initialCookieCount;
        
        SpawnInitialCookies();
    }

    private void SpawnInitialCookies()
    {
        // For a simple example, we'll spawn them randomly within a small area
        // Replace this with your actual placement logic (e.g., specific table positions)
        for (int i = 0; i < initialCookieCount; i++)
        {
            // Vector3 randomPosition = cookieSpawner.position + new Vector3(
            //     Random.Range(-1.0f, 1.0f), 
            //     0.1f, // Place slightly above the spawner's y position
            //     Random.Range(-1.0f, 1.0f)
            // );

            Vector3 randomPosition = cookieSpawner.position + new Vector3(
                Random.Range(-5,6),
                5f, // Place slightly above the spawner's y position
                Random.Range(-5,6)
            );

            // 1. Instantiate the cookie
            GameObject newCookie = Instantiate(cookiePrefab, randomPosition, Quaternion.identity, cookieSpawner);
            newCookie.name = "Cookie_" + i;

            // 2. Add the cookie to the list
            activeCookies.Add(newCookie);

            // 3. Get the CookieHealth script and set its manager reference
            CookieHealth cookieHealth = newCookie.GetComponent<CookieHealth>();
            if (cookieHealth != null)
            {
                // Pass a reference to THIS manager script to the new cookie
                cookieHealth.SetManager(this);
            }
        }
        
        Debug.Log($"Cookie spawning complete. Total cookies: {remainingCookies}");
    }

    /// <summary>
    /// Called by a CookieHealth script when it is destroyed by an enemy.
    /// </summary>
    public void CookieEaten()
    {
        remainingCookies--;
        
        // Remove the destroyed cookie from the list (optional)
        // Note: For simplicity, we skip removing from the list here,
        // as the object reference will become null when destroyed.

        Debug.Log($"A cookie was eaten! Remaining cookies left: {remainingCookies}");

        if (remainingCookies <= 0)
        {
            Debug.LogWarning("ALL COOKIES HAVE BEEN EATEN! GAME OVER.");
            // Implement your game over logic here
        }
    }

    public Transform[] GetAllActiveCookieTransforms()
    {
        // activeCookies is the List<GameObject> you created earlier
        // Convert the list of GameObjects to an array of Transforms
        List<Transform> transforms = new List<Transform>();
        foreach (GameObject cookie in activeCookies)
        {
            if (cookie != null) // Only include cookies that haven't been destroyed yet
            {
                transforms.Add(cookie.transform);
            }
        }
        return transforms.ToArray();
    }
}