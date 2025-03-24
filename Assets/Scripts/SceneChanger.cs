using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private SceneConnect sceneConnect;
    [SerializeField] private string targetSceneName;
    [SerializeField] private Transform spawnPoint;

    private void Start()
    {
        if(SceneConnect.ActivateConnection == sceneConnect){
            var playerObject = GameObject.Find("PlayerObject");
            // get the child of the player object   
            var playerNPC = playerObject.transform.GetChild(1);
            playerObject.transform.position = spawnPoint.position;
            playerNPC.transform.position = spawnPoint.position;
        }   
    }
    private void OnCollisionEnter2D(Collision2D other)       
    {
        var controlledNPC = other.gameObject;
        if(controlledNPC.CompareTag("Player")){
            SceneConnect.ActivateConnection = sceneConnect;
            SceneManager.LoadSceneAsync(targetSceneName); 
        }
    }
}