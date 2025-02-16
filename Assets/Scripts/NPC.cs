using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;

public class NPC: MonoBehaviour
{
    public string Name;
    [ReadOnly] public int PartyMemberIndex;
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
   
    void Awake(){
        DontDestroyOnLoad(this);
        Health = MaxHealth;
    }

    private bool playerInRange = false;

    void Update()
    {
        // Check if the player is in range and has pressed the interaction key.
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            // Attempt to fetch dialogue for this NPC from the CSV-loaded dictionary.
            if (CSVLoader.Instance.dialoguesDictionary.TryGetValue(Name, out Dialogue dialogue))
            {
                DialogueManager.Instance.StartDialogue(dialogue, this);
            }
            else
            {
                Debug.LogWarning($"No dialogue found for NPC: {Name}");
            }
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
