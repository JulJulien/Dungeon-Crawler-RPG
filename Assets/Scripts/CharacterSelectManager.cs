using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using TMPro;

public class CharacterSelect : MonoBehaviour
{
    private PlayerController playerController;
    //private PartyManager partyManager;

    [Header("Character Settings")]
    [SerializeField] private List<NPC> npcPrefabs = new List<NPC>();
    [SerializeField] private bool destroyOtherNPCs = true;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    private Transform spawnPoint;

    private void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        //partyManager = FindObjectOfType<PartyManager>();
        spawnPoint = GameObject.Find("SpawnNode")?.transform;

        if (spawnPoint == null)
        {
            Debug.LogWarning("SpawnNode not found in scene! Please add a SpawnNode GameObject.");
            return;
        }

        if (buttonContainer == null || buttonPrefab == null)
        {
            Debug.LogError("Button container or button prefab not assigned!");
            return;
        }

        GenerateCharacterButtons();
    }

    private void GenerateCharacterButtons()
    {
        foreach (NPC npcPrefab in npcPrefabs)
        {
            if (npcPrefab == null) continue;

            GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);
            Button button = buttonObj.GetComponent<Button>();
            
            // Set button image to NPC sprite
            Image npcImage = buttonObj.GetComponentInChildren<Image>();
            if (npcImage != null && npcPrefab.GetComponent<SpriteRenderer>() != null)
            {
                npcImage.sprite = npcPrefab.GetComponent<SpriteRenderer>().sprite;
            }

            // Set NPC name
            TextMeshProUGUI nameText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (nameText != null)
            {
                nameText.text = npcPrefab.name.Replace("(Clone)", "").Trim();
            }

            // Add click listener
            button.onClick.AddListener(() => OnCharacterSelected(npcPrefab));
        }
    }

    private void OnCharacterSelected(NPC npcPrefab)
    {
        if (npcPrefab == null || spawnPoint == null) return;

        // If destroyOtherNPCs is true, remove all existing NPCs first
        if (destroyOtherNPCs)
        {
            NPC[] existingNPCs = FindObjectsOfType<NPC>();
            foreach (NPC npc in existingNPCs)
            {
                Destroy(npc.gameObject);
            }

            // Wait a frame to ensure all NPCs are destroyed before spawning new one
            StartCoroutine(SpawnAfterDestroy(npcPrefab));
        }
        else
        {
            // Check if an instance of this NPC already exists
            NPC[] existingNPCs = FindObjectsOfType<NPC>();
            NPC existingInstance = null;
            int duplicateCount = 0;

            foreach (NPC npc in existingNPCs)
            {
                if (npc != null && npc.Name == npcPrefab.Name)
                {
                    if (existingInstance == null)
                    {
                        existingInstance = npc;
                    }
                    else
                    {
                        Destroy(npc.gameObject);
                        duplicateCount++;
                    }
                }
            }

            if (duplicateCount > 0)
            {
                Debug.LogWarning($"Found and removed {duplicateCount} duplicate instance(s) of NPC '{npcPrefab.Name}'. Please clean up duplicate NPCs in the scene.");
            }

            if (existingInstance != null)
            {
                // Use the existing instance
                existingInstance.transform.position = spawnPoint.position;
                StartCoroutine(InitializeSelectedCharacter(existingInstance));
            }
            else
            {
                // No instance exists, create a new one
                NPC newNPC = Instantiate(npcPrefab, spawnPoint.position, Quaternion.identity);
                StartCoroutine(InitializeSelectedCharacter(newNPC));
            }
        }
    }

    private IEnumerator SpawnAfterDestroy(NPC npcPrefab)
    {
        // Wait for end of frame to ensure all destroys are processed
        yield return new WaitForEndOfFrame();
        
        // Spawn new NPC
        NPC spawnedNPC = Instantiate(npcPrefab, spawnPoint.position, Quaternion.identity);
        StartCoroutine(InitializeSelectedCharacter(spawnedNPC));
    }

    private IEnumerator InitializeSelectedCharacter(NPC spawnedNPC)
    {
        // Wait for next frame to ensure NPC is fully initialized
        yield return null;

        // Safety check to ensure NPC still exists
        if (spawnedNPC != null)
        {
            // Take control of the spawned NPC
            playerController.TakeControlOfNPC(spawnedNPC);
            Destroy(GameObject.Find("CharacterSelect"));
        }
    }
}   

    
