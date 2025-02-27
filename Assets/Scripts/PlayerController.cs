using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
public class PlayerController : MonoBehaviour
{
    private bool select;
    private bool pause;
    private bool sprint;
    public bool canMove = true;
    public float moveSpeed = 5f;
    public float sprintSpeedMultiplier =2f;

    // Add new variables for NPC control
    public NPC currentlyControlledNPC;
    private Vector3 lastControlledPosition;
    public NPC playerCharacter;

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    // Add new method to switch control to an NPC
    public void TakeControlOfNPC(NPC npcToControl)
    {
        if (npcToControl == null) return;

        // Store current position if we're controlling an NPC
        if (currentlyControlledNPC != null)
        {
            playerCharacter = npcToControl;
            currentlyControlledNPC.transform.position = transform.position;
            currentlyControlledNPC.transform.SetParent(null); // Remove previous NPC as child
        }

        // Switch control to new NPC
        currentlyControlledNPC = npcToControl;
        transform.position = npcToControl.transform.position;
        npcToControl.transform.SetParent(transform); // Make NPC a child of player
        PartyManager.Instance.AddSpecificPartyMember(playerCharacter);

        Debug.Log($"Now controlling: {npcToControl.Name}");
    }

    // Add method to return to player character
    public void ReturnToPlayerControl()
    {
        if (currentlyControlledNPC != null)
        {
            // Leave NPC at current position
            currentlyControlledNPC.transform.position = transform.position;
            currentlyControlledNPC.transform.SetParent(null); // Remove NPC as child
            currentlyControlledNPC = null;
            Debug.Log("Returned to player control");
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Check for Select and Pause input
        select = Input.GetKeyDown(KeyCode.Space);
        pause = Input.GetKeyDown(KeyCode.Escape);
        sprint = Input.GetKey(KeyCode.LeftShift);
        //Debug.Log("Player Update");

        if (canMove)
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