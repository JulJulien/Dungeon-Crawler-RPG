using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

// IDLE will be the default state for all NPCs. As long as it is first in this list of Enums. 
public enum OverworldState { IDLE, CONTROLLED, FOLLOW, HOSTILECHASE, DEAD}
public class OverworldBehavior : MonoBehaviour
{

    // An NPC will only enter combat if there is an EnemyPrefab attatched in the Enemy.cs file. 
    // and if the NPC's isEnemy checkbox is set to true in the inspector.
    public int moveSpeed;
    [ReadOnly]public bool isEnemy;
    public OverworldState currentState;
    [ReadOnly] public static string LastSceneName;

    [SerializeField] Transform AI_Target;
    NavMeshAgent agent;
    private static Queue<Vector2> positionHistory = new Queue<Vector2>();
    private float recordInterval = 0.1f; // Record position every 0.1 seconds
    private float lastRecordTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

    }

    // Update is called once per frame
    // When Player or PartyMember collides with an Enemy, the Enemy will enter combat.
    private void OnTriggerEnter2D(Collider2D collider)
    {
        // Check if the Enemy collided with the Player or a PartyMember
        if (isEnemy)
        {
            Debug.Log("OverworldBehavior OnTriggerEnter2D");
            if (collider.CompareTag("Player") || collider.CompareTag("PartyMember"))
            {
                Debug.Log("OverworldBehavior OnTriggerEnter2D Player");
                Enemy enemy = GetComponent<Enemy>();
                if (enemy.EnemyCombatPrefab != null)
                {
                    Debug.Log("OverworldBehavior OnTriggerEnter2D Enemy");
                    GameManager.GameManagerReference.SetPartyMemberList(PartyManager.Instance.PartyMemberList);
                    GameManager.GameManagerReference.SetEnemyObject(enemy.gameObject);
                    GameObject enemyPrefab = enemy.EnemyCombatPrefab;
                    GameManager.GameManagerReference.SetEnemyPrefab(enemyPrefab);
                    GameManager.GameManagerReference.SetEnemyNPC(enemy.GetComponentInParent<NPC>());
                    Debug.Log("OverwolrdBehavior  SetEnemyNPC");

                    Debug.Log("Player has entered " + enemyPrefab.name + " trigger... Loading CombatUI");

                    LastSceneName = SceneManager.GetActiveScene().name;
                    SceneManager.LoadScene("CombatUI");
                }
                else
                {
                    Debug.LogWarning("Missing Enemy Prefab");
                }
            }
        }
    }



    // This switch statement will set the current state of the NPC. And the Update function will handle the movement.
    public void SetOverworldState(OverworldState currentState){
        switch (currentState)
        {
            case OverworldState.CONTROLLED:
                isEnemy = false;
                gameObject.tag = "Player";      // This will trigger the OnTriggerEnter2D method for combat.
                break;
            case OverworldState.FOLLOW:
                isEnemy = false;
                gameObject.tag = "PartyMember";
                break;
            case OverworldState.IDLE:
                isEnemy = false;
                break;
            case OverworldState.HOSTILECHASE:
                isEnemy = true;
                break;
            case OverworldState.DEAD:
                isEnemy = false;
                break;
        }  
    }

    // Movement will be updated every frame.
    private void Update()
    {
        // Update the camera position to follow the object while keeping Z at -10
        switch(currentState){
            case OverworldState.CONTROLLED:
                Controlled();
                break;
            case OverworldState.FOLLOW:
                Follow();
                break;
            case OverworldState.IDLE:
                Idle();
                break;
            case OverworldState.HOSTILECHASE:
                Chase();
                break;
        }
    }

    public void Controlled()
    {
        agent.enabled = false;
        // Main Camera follows the NPC
        Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y, -10);

        // Record position at intervals
        if (Time.time - lastRecordTime >= recordInterval)
        {
            positionHistory.Enqueue(transform.position);
            if (positionHistory.Count > 50) // Increased history size
            {
                positionHistory.Dequeue();
            }
            lastRecordTime = Time.time;
            Debug.Log($"Recorded position {transform.position}, history size: {positionHistory.Count}");
        }
    }


    public void Follow()
    {
        GameObject PartyLeader = PartyManager.Instance.PartyMemberList[0].gameObject;
        if (PartyLeader == null) return;

        NPC npc = GetComponent<NPC>();
        if (npc == null || !PartyManager.Instance.PartyMemberList.Contains(npc)){
            Debug.LogWarning("NPC is not in the party");
            return;
        }

        // Make the NPC position equal to the last position in the positionHistory queue.
        // and their index in the Queue is the same as their index in the PartyMemberList.
        int partyIndex = npc.PartyMemberIndex;
        
    }

    public void Idle(){
    }
    public void Chase(){
        isEnemy = true;
        if (PlayerController.Instance.playerCharacter != null){
            AI_Target = PlayerController.Instance.playerCharacter.transform;
        };
        agent.SetDestination(AI_Target.position);
    }

}
        

        