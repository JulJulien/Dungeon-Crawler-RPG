using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;
    public NPC playerCharacter;
    public Rigidbody2D NPC_Rigidbody;
    private bool select;
    private bool pause;
    private bool sprint;
    public bool canMove = true;
    public float moveSpeed = 5f;
    public float sprintSpeedMultiplier =2f;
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

    void Start(){
        if (NPC_Rigidbody != null) {
            SetupRigidbody();
        }
    }

    private void SetupRigidbody() {
        NPC_Rigidbody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        NPC_Rigidbody.freezeRotation = true;
        NPC_Rigidbody.gravityScale = 0f;
        NPC_Rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;

        // Get all BoxCollider2D components on the NPC
        BoxCollider2D[] colliders = playerCharacter.GetComponents<BoxCollider2D>();
        
        // If we only have one collider, create a second one for triggers
        if (colliders.Length == 1) {
            BoxCollider2D physicsCollider = colliders[0];
            physicsCollider.isTrigger = false; // For wall collisions

            // Add a second collider for combat triggers
            BoxCollider2D triggerCollider = playerCharacter.gameObject.AddComponent<BoxCollider2D>();
            triggerCollider.isTrigger = true;
            triggerCollider.size = physicsCollider.size; // Match the size of the physical collider
            triggerCollider.offset = physicsCollider.offset;
        }
        // If we already have multiple colliders, ensure one is trigger and one isn't
        else if (colliders.Length >= 2) {
            colliders[0].isTrigger = false; // For wall collisions
            colliders[1].isTrigger = true;  // For combat triggers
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
        // Get the Rigidbody2D component from the NPC for Movement
        NPC_Rigidbody = playerCharacter.GetComponent<Rigidbody2D>();
        SetupRigidbody();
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
        
        // Get the player input
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        // Create a movement vector
        Vector2 movement = new Vector2(horizontalInput, verticalInput).normalized;
        
        if (canMove && playerCharacter != null){
            MoveNPC(movement);
        }
    }

    public void MoveNPC(Vector2 direction){
        if (direction == Vector2.zero) {
            NPC_Rigidbody.velocity = Vector2.zero;
            return;
        }

        Vector2 newPosition = NPC_Rigidbody.position + direction * moveSpeed * Time.fixedDeltaTime;
        NPC_Rigidbody.MovePosition(newPosition);
    }
}