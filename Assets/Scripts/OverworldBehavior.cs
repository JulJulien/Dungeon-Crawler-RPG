using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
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

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collider)
    {
        // Check if the collider belongs to the player
        if (isEnemy)
        {
            if (collider.CompareTag("Player"))
            {
                Enemy enemy = GetComponent<Enemy>();
                if (enemy.EnemyCombatPrefab != null)
                {
                    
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
        
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Player has entered " + collider.name + " trigger... Loading CombatUI");
            // (Optional) Show a UI prompt: "Press E to interact"
        }
        if (collider.CompareTag("NotWalkable")) // Assuming walls are tagged as "Wall"
        {
            Debug.Log("Wall collision detected");
        }
    }

    


    // This switch statement will set the current state of the NPC. And the Update function will handle the movement.
    public void SetOverworldState(OverworldState currentState){
        switch (currentState)
        {
            case OverworldState.CONTROLLED:
                isEnemy = false;
                break;
            case OverworldState.FOLLOW:
                isEnemy = false;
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
        isEnemy = false;
        agent.enabled = false;
        // Main Camera follows the NPC
        Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
    }


    public void Follow()
    {
        isEnemy = false;
        GameObject PartyLeader = PartyManager.Instance.PartyMemberList[0].gameObject;
        if (PartyLeader == null) return;

        NPC npc = GetComponent<NPC>();
        if (npc == null || !PartyManager.Instance.PartyMemberList.Contains(npc)){
            Debug.LogWarning("NPC is not in the party");
            return;
        }

        int partyIndex = npc.PartyMemberIndex;
        if (partyIndex <= 0) return;

        GameObject npcToFollow = PartyManager.Instance.PartyMemberList[partyIndex - 1].gameObject;
        float followDistance = 1f;
        Vector3 directionToLeader = (npcToFollow.transform.position - transform.position).normalized;
        Vector3 targetPosition = npcToFollow.transform.position - (directionToLeader * followDistance);

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, 8f * Time.deltaTime);
    }

    public void Idle(){
        isEnemy = false;
    }
    public void Chase(){
        if (PlayerController.Instance.playerCharacter == null){
            AI_Target = PlayerController.Instance.playerCharacter.transform;
        };
        agent.SetDestination(AI_Target.position);
    }

}
        

        