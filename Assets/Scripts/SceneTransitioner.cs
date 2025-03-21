using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using System.Linq;

public class SceneTransitioner : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private SceneAsset sceneDestination;
    [SerializeField] private string spawnPointName;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerSpawner.Instance != null)
            {
                PlayerSpawner.Instance.spawnPointName = spawnPointName;
                // Load the new scene
                SceneManager.LoadScene(sceneDestination.name);
            }
        }
    }
}
