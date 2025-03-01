using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public enum OverworldState { FOLLOW, IDLE, PASSIVEIDLE, PASSIVEWANDER, HOSTILEIDLE, HOSTILEWANDER, HOSTILECHASE, DEAD}
public class OverworldBehavior : MonoBehaviour
{

    // An NPC will only enter combat if there is an EnemyPrefab attatched in the Enemy.cs file. 
    // and if the NPC's isEnemy checkbox is set to true in the inspector.
    public bool isEnemy;
    public OverworldState currentState;
    public static string LastSceneName;
    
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


    public void SetOverworldState(OverworldState currentState){
        switch (currentState)
        {
            case OverworldState.FOLLOW:
                break;
            case OverworldState.IDLE:
                break;
            case OverworldState.PASSIVEIDLE:
                break;
            case OverworldState.PASSIVEWANDER:
                break;
            case OverworldState.HOSTILEIDLE:
                break;
            case OverworldState.HOSTILEWANDER:
                break;
            case OverworldState.HOSTILECHASE:
                break;
            case OverworldState.DEAD:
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

        // Calculate follow position (further back based on party position)
        float followDistance = 1.5f * partyIndex; // Adjust 1.5f to change spacing
        Vector3 directionToLeader = (PartyLeader.transform.position - transform.position).normalized;
        Vector3 targetPosition = PartyLeader.transform.position - (directionToLeader * followDistance);

        // Move to target position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, 5f * Time.deltaTime);
    }

    private void Update()
    {
        if (currentState == OverworldState.FOLLOW)
        {
            Follow();
        }
    }
}
        

        