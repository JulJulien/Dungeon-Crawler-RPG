using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager GameManagerReference;

    public GameObject EnemyPrefabToLoad;
    public NPC EnemyNPC;

    private void Awake(){
        if (GameManagerReference == null){
            GameManagerReference = this;
            DontDestroyOnLoad(gameObject);
        }
        else{
            Destroy(gameObject);
        }
    }


    public void SetEnemyPrefab(GameObject enemyPrefab){
        EnemyPrefabToLoad = enemyPrefab;
    }

    public void SetEnemyNPC(NPC enemyNPC){
        EnemyNPC = enemyNPC;
        Debug.Log("CombatManager: Current NPC: " + EnemyNPC);

    }
}
