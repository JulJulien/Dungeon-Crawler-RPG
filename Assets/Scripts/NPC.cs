using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;

public class NPC: MonoBehaviour
{
    [ReadOnly] public int PartyMemberIndex;

    [Header("Dialogue Settings")]
    public string Name;
    public int dialogueID;
    
    [Header("Combat/Stats")]
    public int Health;
    public int MaxHealth;
    public int Initiative;
    public DamageTypeSO Type;
    public List<AttackSO> AvailableAttacks;
    public Sprite currentSpritePortait;
    
    [Header("Interaction")]
    [Tooltip("Child object with the interaction trigger collider")]
    public Transform interactionTrigger;
    [Tooltip("Optional UI element to show when player is in range")]
    public GameObject interactionPrompt;
    public bool canTalk;
    private bool playerInRange = false;
    private SpriteRenderer spriteRenderer;
   
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Debug.Log("NPC Awake");
        
        // Get the OverworldBehavior component to check if this is an enemy
        var overworldBehavior = GetComponent<OverworldBehavior>();
        bool isEnemy = overworldBehavior != null && overworldBehavior.isEnemy;

        // Only check for duplicates if this is not an enemy
        if (!isEnemy)
        {
            // Check if this NPC already exists in the scene
            NPC[] npcsInScene = FindObjectsOfType<NPC>();
            foreach (NPC npc in npcsInScene)
            {
                if (npc != this && npc.Name == this.Name)
                {
                    Destroy(gameObject);
                    Debug.Log("NPC Awake: Destroyed duplicate NPC");
                    Debug.Log("NPC Awake: " + this.Name);
                    return;
                }
            }

            // Check if this NPC already exists in the party
            if (PartyManager.Instance != null)
            {   
                //Destroys Duplicate NPCs
                foreach (NPC member in PartyManager.Instance.PartyMemberList)
                {
                    if (member != null && member.Name == this.Name)
                    {
                        Destroy(gameObject);
                        return;
                    }
                }
            }
        }
        
        Health = MaxHealth;
        
        // Find interaction trigger if not set
        if (interactionTrigger == null)
        {
            interactionTrigger = transform.Find("interactionTrigger");
        }
        
        // Hide interaction prompt initially if it exists
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }
    }

    void Update()
    {
        // Check if the player is in range and pressed the interaction key
        // If they are in the IDLE state, canTalk will be set to True. 
        // Once dialouge starts, they will be set to DIALOGUE state.
        if (playerInRange && canTalk &&Input.GetKeyDown(KeyCode.E))
        {
            // Start the dialogue by ID, passing this NPC reference
            DialogueManager.Instance.StartDialogue(dialogueID, this);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            // Show interaction prompt if it exists
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            // Hide interaction prompt if it exists
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }
        }
    }

}