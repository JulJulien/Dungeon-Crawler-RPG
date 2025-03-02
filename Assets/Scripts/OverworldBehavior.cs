using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


// IDLE will be the default state for all NPCs. As long as it is first in this list of Enums. 
public enum OverworldState { IDLE, FOLLOW, PASSIVEIDLE, PASSIVEWANDER, HOSTILEIDLE, HOSTILEWANDER, HOSTILECHASE, DEAD}
public class OverworldBehavior : MonoBehaviour
{

    // An NPC will only enter combat if there is an EnemyPrefab attatched in the Enemy.cs file. 
    // and if the NPC's isEnemy checkbox is set to true in the inspector.
    public int moveSpeed;
    /*[ReadOnly]*/ public bool isEnemy;
    public OverworldState currentState;
    [ReadOnly] public static string LastSceneName;
    public int passiveWanderRadius;
    public int hostileWanderRadius;
    public int hostileChaseRadius;
    public int passiveWanderSpeed;
    public int hostileWanderSpeed;
    public int hostileChaseSpeed;
    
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
            case OverworldState.FOLLOW:
                currentState = OverworldState.FOLLOW;
                break;
            case OverworldState.IDLE:
                currentState = OverworldState.IDLE;
                break;
            case OverworldState.PASSIVEIDLE:
                currentState = OverworldState.PASSIVEIDLE;
                break;
            case OverworldState.PASSIVEWANDER:
                currentState = OverworldState.PASSIVEWANDER;
                break;
            case OverworldState.HOSTILEIDLE:
                currentState = OverworldState.HOSTILEIDLE;
                break;
            case OverworldState.HOSTILEWANDER:
                currentState = OverworldState.HOSTILEWANDER;
                break;
            case OverworldState.HOSTILECHASE:
                currentState = OverworldState.HOSTILECHASE;
                break;
            case OverworldState.DEAD:
                currentState = OverworldState.DEAD;
                break;
        }  
    }

    // Movement will be updated every frame.
    private void Update()
    {
        switch(currentState){
            case OverworldState.FOLLOW:
                Follow();
                break;
            case OverworldState.IDLE:
                Idle();
                break;
        }
    }

    public void Follow()
    {
        GameObject PartyLeader = PartyManager.Instance.PartyMemberList[0].gameObject;
        if (PartyLeader == null) return;

        // Get this NPC's index in the party
        NPC npc = GetComponent<NPC>();
        if (npc == null || !PartyManager.Instance.PartyMemberList.Contains(npc)){
            Debug.LogWarning("NPC is not in the party");
            return;
        }

        int partyIndex = npc.PartyMemberIndex;
        if (partyIndex <= 0) return; // Leader doesn't follow anyone

        // Follow the NPC ahead of us in the party list
        GameObject npcToFollow = PartyManager.Instance.PartyMemberList[partyIndex - 1].gameObject;
        float followDistance = 1f; // Distance between each party member
        Vector3 directionToLeader = (npcToFollow.transform.position - transform.position).normalized;
        Vector3 targetPosition = npcToFollow.transform.position - (directionToLeader * followDistance);

        // the leader can move through any party member.
        if (PartyManager.Instance.PartyMemberList[1] != null)
        {
            if (PartyManager.Instance.PartyMemberList[1].gameObject.GetComponent<Collider2D>().IsTouching(PartyManager.Instance.PartyMemberList[0].gameObject.GetComponent<Collider2D>()))
            {
                transform.position = targetPosition;
            }
        }
        // Move to target position with faster speed
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, 8f * Time.deltaTime);
    }

    public void Idle(){
        isEnemy = false;
    }

}
        

        