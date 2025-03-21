using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawner : MonoBehaviour
{
    public static PlayerSpawner Instance { get; private set; }

    [SerializeField] public string previousSpawnPositionName;
    [SerializeField] public string spawnPointName;
    [SerializeField] public Transform spawnPointTransform;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded; // Subscribe to scene load event
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (previousSpawnPositionName != spawnPointName)
        {
            GameObject spawnPointObject = GameObject.Find(spawnPointName);
            if (spawnPointObject != null)
            {
                spawnPointTransform = spawnPointObject.transform;
                // Convert spawn point position to world space
                Vector3 worldPosition = spawnPointTransform.position;
                // Set player position in world space
                transform.position = worldPosition;
                Debug.Log($"Player spawned at world position: {worldPosition}");
            }
            else
            {
                Debug.LogWarning("Spawn point not found: " + spawnPointName);
            }

            previousSpawnPositionName = spawnPointName;
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; // Unsubscribe to prevent memory leaks
    }
}
