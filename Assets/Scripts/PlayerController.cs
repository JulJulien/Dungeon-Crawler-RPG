using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;
    private bool select;
    private bool pause;
    private bool sprint;
    public bool canMove = true;
    public float moveSpeed = 5f;
    public float sprintSpeedMultiplier =2f;

    // Remove currentlyControlledNPC and use playerCharacter only
    public NPC playerCharacter;
    private Vector3 lastControlledPosition;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    // Update TakeControlOfNPC method
    public void TakeControlOfNPC(NPC npcToControl)
    {
        if (npcToControl == null) return;

        // Store current position if we're controlling an NPC
        if (playerCharacter != null)
        {
            playerCharacter.transform.position = transform.position;
            playerCharacter.transform.SetParent(null); // Remove previous NPC as child
        }

        // Switch control to new NPC
        playerCharacter = npcToControl;
        transform.position = npcToControl.transform.position;
        npcToControl.transform.SetParent(transform); // Make NPC a child of player
        
        if (PartyManager.Instance != null)
        {
            PartyManager.Instance.AddSpecificPartyMember(playerCharacter);
        }

        canMove = true;
        Debug.Log($"Now controlling: {npcToControl.Name}");
    }

    // Update ReturnToPlayerControl method
    public void ReturnToPlayerControl()
    {
        if (playerCharacter != null)
        {
            // Leave NPC at current position
            playerCharacter.transform.position = transform.position;
            playerCharacter.transform.SetParent(null); // Remove NPC as child
            playerCharacter = null; // Reset playerCharacter to null
            Debug.Log("Returned to player control");
        }
    }

    // Update Update method if necessary
    void Update()
    {
        // Check for Select and Pause input
        select = Input.GetKeyDown(KeyCode.Space);
        pause = Input.GetKeyDown(KeyCode.Escape);
        sprint = Input.GetKey(KeyCode.LeftShift);
        //Debug.Log("Player Update");

        if (canMove && playerCharacter != null) // Ensure playerCharacter is not null
        {
            // Automatically configures WASD and arrow keys to x and y axis movement
            Vector2 playerInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
            //Debug.Log("Player Input: " + playerInput);

            // Apply sprint multiplier if sprinting
            float currentSpeed = sprint ? moveSpeed * sprintSpeedMultiplier : moveSpeed;
            //Debug.Log("Current Speed: " + currentSpeed);

            // Move the player
            transform.position += (Vector3)playerInput * currentSpeed * Time.deltaTime;
            //Debug.Log("Player Position Before: " + transform.position);
        }
    }
}