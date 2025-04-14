using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System;
public class SceneChanger : MonoBehaviour
{

    [SerializeField] private SceneConnect sceneConnect;
    [SerializeField] private string targetSceneName;
    [SerializeField] private Transform spawnPoint;   

    private void OnEnable()
    {
        if (sceneConnect == SceneConnect.ActivateConnection){
            Debug.Log("sceneConnect: " + SceneConnect.ActivateConnection);
            TransformPlayer();
        }else{Debug.Log("SceneChanger: No connection found");};

        if(PlayerController.Instance != null){
            // if this scene is not in the list, add it
            if(!PlayerController.Instance.scenes.Contains(SceneManager.GetActiveScene().name)){
                PlayerController.Instance.scenes.Add(SceneManager.GetActiveScene().name);
            }

            // if this scene is not in the list, add it
            if(!PlayerController.Instance.scenes.Contains(SceneManager.GetActiveScene().name)){
                PlayerController.Instance.scenes.Add(SceneManager.GetActiveScene().name);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D other)       
    {
        if(other.gameObject.CompareTag("Player")){
            SceneConnect.ActivateConnection = sceneConnect;

            // Load scene if not in list, otherwise just activate it
            if (!PlayerController.Instance.scenes.Contains(targetSceneName))
            {
                SceneManager.LoadSceneAsync(targetSceneName, LoadSceneMode.Additive);
                PlayerController.Instance.scenes.Add(targetSceneName);
                DeactivateEverythingElse();
                ReactivateEverything();
            }
            else
            {
                DeactivateEverythingElse();
                SceneManager.SetActiveScene(SceneManager.GetSceneByName(targetSceneName));
                ReactivateEverything();
            }
        }
    }

    public void DeactivateEverythingElse(){
        // In every scene that is not targetSceneName or Common, deactivate all objects
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.name != targetSceneName && scene.name != "Common")
            {
                GameObject[] allObjects = scene.GetRootGameObjects();
                foreach (GameObject obj in allObjects)
                {
                    obj.SetActive(false);
                }
            }
        }
    }

    public void ReactivateEverything(){
        // activate all objects in the target scene
        Scene targetScene = SceneManager.GetSceneByName(targetSceneName);
        GameObject[] allObjects = targetScene.GetRootGameObjects();
        foreach (GameObject obj in allObjects)
        {
            obj.SetActive(true);
        }   
    }

    public void TransformPlayer(){
        var playerObject = GameObject.Find("PlayerObject");
        // get the child of the player object   
        if(playerObject.transform.childCount > 1){
            var playerNPC = playerObject.transform.GetChild(1);
            playerObject.transform.position = spawnPoint.position;
            playerNPC.transform.position = spawnPoint.position;
        }
    }
}