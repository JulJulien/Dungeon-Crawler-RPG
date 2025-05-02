using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System;

public class SceneChanger : MonoBehaviour
{
    public enum DoorType{Open, Locked, OneWay};
    public string Key;
    public DoorType doorType;
    private DescriptionBoxManager descriptionBox;
    private Inventory inventory;

    [SerializeField] private SceneConnect sceneConnect;
    [SerializeField] private string targetSceneName;
    [SerializeField] private Transform spawnPoint;   

    void Start(){
        descriptionBox = FindObjectOfType<DescriptionBoxManager>();
        inventory = FindObjectOfType<Inventory>();
    }

    private void OnEnable()
    {
        // Reset fade panel to fully transparent
        if (FadeEffect.Instance != null)
        {
            StartCoroutine(FadeEffect.Instance.Clear());
        }

        if (sceneConnect == SceneConnect.ActivateConnection){
            Debug.Log("sceneConnect: " + SceneConnect.ActivateConnection);
            TransformPlayer();
        }else{Debug.Log("SceneChanger: No connection found");};

        if(PlayerController.Instance != null){
            // if this scene is not in the list, add it
            if(!PlayerController.Instance.scenes.Contains(SceneManager.GetActiveScene().name)){
                PlayerController.Instance.scenes.Add(SceneManager.GetActiveScene().name);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        
        Debug.Log($"Door triggered by player. Door type: {doorType}");
        
        switch(doorType){
            case DoorType.Open:
                StartCoroutine(TransitionScene());
                break;
            case DoorType.Locked:
                if(inventory != null && inventory.HasItem(Key)){
                    descriptionBox.ShowDescription("You unlock the door with the "+ Key + ".", gameObject);
                    doorType = DoorType.Open;
                }else{
                    descriptionBox.ShowDescription("The door is locked.", gameObject);
                }
                break;
            case DoorType.OneWay:
                descriptionBox.ShowDescription("The door does not open from this side.", gameObject);
                break;
        }
    }

    private IEnumerator TransitionScene()
    {
        // Fade to black
        if (FadeEffect.Instance != null)
        {
            yield return FadeEffect.Instance.FadeToBlack();
        }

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

        // Fade from black
        if (FadeEffect.Instance != null)
        {
            yield return FadeEffect.Instance.Clear();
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

            // Get the player's OverworldBehavior component
            var playerBehavior = playerNPC.GetComponent<OverworldBehavior>();
            if (playerBehavior != null) {
                // Update all position arrays for the player
                for (var i = 0; i < playerBehavior.array_size; i++) {
                    playerBehavior.pos_x[i] = spawnPoint.position.x;
                    playerBehavior.pos_y[i] = spawnPoint.position.y;
                }
                playerBehavior.previousX = spawnPoint.position.x;
                playerBehavior.previousY = spawnPoint.position.y;
            }

            // Update position arrays for all party members
            foreach (NPC partyMember in PartyManager.Instance.PartyMemberList) {
                var behavior = partyMember.GetComponent<OverworldBehavior>();
                if (behavior != null) {
                    // Update all position arrays for each party member
                    for (var i = 0; i < behavior.array_size; i++) {
                        behavior.pos_x[i] = spawnPoint.position.x;
                        behavior.pos_y[i] = spawnPoint.position.y;
                    }
                    behavior.previousX = spawnPoint.position.x;
                    behavior.previousY = spawnPoint.position.y;
                    
                    // Move the party member to the spawn point
                    partyMember.transform.position = spawnPoint.position;
                }
            }
        }
    }
}