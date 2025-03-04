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
        if (npcToControl == null){
            Debug.LogWarning("NPC to control is null");
            return;
        } 

        // If we're already controlling an NPC, return control first
        if (playerCharacter != null)
        {
            ReturnToPlayerControl();
        }

        // Switch control to new NPC
        playerCharacter = npcToControl;
        transform.position = npcToControl.transform.position;
        npcToControl.transform.SetParent(transform);

        OverworldBehavior behavior = playerCharacter.GetComponent<OverworldBehavior>();
        if (behavior != null){
            Debug.Log("Setting NPC to CONTROLLED state");
            behavior.currentState = OverworldState.CONTROLLED;
        }
        if (PartyManager.Instance != null){
            PartyManager.Instance.PartyMemberList.Add(playerCharacter);
            Debug.Log("Added NPC to party: " + playerCharacter.Name);
        }

        canMove = true;
        Debug.Log($"Now controlling: {npcToControl.Name}");
    }

    // Update ReturnToPlayerControl method
    public void ReturnToPlayerControl()
    {
        if (playerCharacter != null)
        {
            // Set NPC back to IDLE state
            OverworldBehavior behavior = playerCharacter.GetComponent<OverworldBehavior>();
            if (behavior != null)
            {
                behavior.SetOverworldState(OverworldState.IDLE);
            }

            // Leave NPC at current position
            playerCharacter.transform.position = transform.position;
            playerCharacter.transform.SetParent(null);
            playerCharacter = null;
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

        if (canMove && playerCharacter != null)
        {
            Vector2 playerInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
            float currentSpeed = sprint ? moveSpeed * sprintSpeedMultiplier : moveSpeed;

            // Calculate the target position
            Vector3 targetPosition = transform.position + (Vector3)playerInput * currentSpeed * Time.deltaTime;
            transform.position = targetPosition;

        }
    }
}