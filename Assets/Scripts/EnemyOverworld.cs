using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyOverworld : MonoBehaviour
{

    // This is a reference to the BattleSystem in the scene
    public BattleSystem battleSystem;
    public GameObject EnemyCombatPrefab;
    private void Start()
    {
        // Find the BattleSystem in the scene
        battleSystem = FindObjectOfType<BattleSystem>();
    }

    // Trigger detection for 2D collision
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the collider belongs to the player
        if (other.CompareTag("Player"))
        {
            GameObject enemyPrefab = this.GetComponent<EnemyOverworld>().EnemyCombatPrefab;
            GameManager.GameManagerReference.SetEnemyPrefab(enemyPrefab);
            Debug.Log("Player has entered " + enemyPrefab.name + " trigger... Loading CombatUI");
            SceneManager.LoadScene("CombatUI");
            
        }
    }

}
