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

    [SerializeField] Transform PlayerTarget;
    NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        PlayerTarget = GameObject.Find("Player").transform;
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
    }


    // This switch statement will set the current state of the NPC. And the Update function will handle the movement.
    public void SetOverworldState(OverworldState currentState){
        switch (currentState)
        {
            case OverworldState.CONTROLLED:
                break;
            case OverworldState.FOLLOW:
                break;
            case OverworldState.IDLE:
                break;
            case OverworldState.HOSTILECHASE:
                break;
            case OverworldState.DEAD:
                break;
        }  
    }

    // Movement will be updated every frame.
    private void Update()
    {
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
        ///transform.position = PlayerTarget.position;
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
        agent.SetDestination(PlayerTarget.position);
    }

}
        

        