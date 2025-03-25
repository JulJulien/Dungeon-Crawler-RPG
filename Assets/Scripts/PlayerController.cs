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
    [SerializeField] public List<string> scenes;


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
        // Switch control to new NPC
        playerCharacter = npcToControl;

        transform.position = npcToControl.transform.position;
        npcToControl.transform.SetParent(transform);

        OverworldBehavior behavior = playerCharacter.GetComponent<OverworldBehavior>();
        PartyManager.Instance.PartyMemberList.Add(playerCharacter);
        Debug.Log("Added NPC to party: " + playerCharacter.Name);

        if (behavior != null){
            Debug.Log("Setting NPC to CONTROLLED state");
            behavior.currentState = OverworldState.CONTROLLED;
            behavior.SetOverworldState(OverworldState.CONTROLLED);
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
            playerCharacter.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            return;
        }

        Vector2 newPosition = playerCharacter.GetComponent<Rigidbody2D>().position + direction * moveSpeed * Time.fixedDeltaTime;
        playerCharacter.GetComponent<Rigidbody2D>().MovePosition(newPosition);
    }
}