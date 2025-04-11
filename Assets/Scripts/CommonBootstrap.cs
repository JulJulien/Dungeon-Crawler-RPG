using UnityEngine;
using UnityEngine.SceneManagement;

public class CommonBootstrap : MonoBehaviour
{
    [Tooltip("Name of the persistent common scene to load.")]
    [SerializeField] private string commonSceneName = "Common";

    [Tooltip("Should we wait until the common scene is fully loaded before continuing?")]
    [SerializeField] private bool waitForLoad = false;

    private static bool isInitializing = false;

    private void Awake()
    {
        // If the common scene is already loaded, do nothing
        if (SceneManager.GetSceneByName(commonSceneName).isLoaded || isInitializing)
        {
            Destroy(this.gameObject); // Optional: clean up after bootstrapping
            return;
        }

        isInitializing = true;

        // Load it additively
        var asyncLoad = SceneManager.LoadSceneAsync(commonSceneName, LoadSceneMode.Additive);

        if (waitForLoad)
        {
            asyncLoad.completed += (_) => {
                Debug.Log($"Common scene '{commonSceneName}' loaded.");
                isInitializing = false;  // Reset flag after completion
                Destroy(this.gameObject);
            };
        }
        else
        {
            isInitializing = false;  // Reset flag immediately if not waiting
            Destroy(this.gameObject); // No need to keep this around
        }
    }
}
