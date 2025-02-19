using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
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
    public List<AttackSO> AvailableAttacks;
    public List<DamageTypeSO> Weaknesses_SO;
    public List<DamageTypeSO> Resistances_SO;
    public Sprite currentSpritePortait;
    public Sprite Portrait1;
    public Sprite PoisonedPortrait;
    public Sprite BurnedPortrait;
    public Sprite PortaitHurt2;
    public Sprite PortaitHurt3;
    public Sprite PortaitDead4;
    
    private bool playerInRange = false;
   
    void Awake()
    {
        DontDestroyOnLoad(this);
        Health = MaxHealth;
    }

    void Update()
    {
        // Check if the player is in range and pressed the interaction key
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            // Start the dialogue by ID, passing this NPC reference
            DialogueManager.Instance.StartDialogueBySpeaker(Name, this);
        }
    }

    // Assuming your NPC has a trigger collider:
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            // (Optional) Show a UI prompt: "Press E to interact"
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            // (Optional) Hide the interaction prompt.
        }
    }
}