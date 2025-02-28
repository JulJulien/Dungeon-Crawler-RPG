using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OverworldBehavior : MonoBehaviour
{

    // An NPC will only enter combat if there is an EnemyPrefab attatched in the Enemy.cs file. 
    // and if the NPC's isEnemy checkbox is set to true in the inspector.
    public bool isEnemy;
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
}
        

        