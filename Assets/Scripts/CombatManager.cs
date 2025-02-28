using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager GameManagerReference;

    public GameObject EnemyObject;
    public GameObject EnemyPrefabToLoad;
    public NPC EnemyNPC;
    public List<NPC> PartyMemberList;

    private void Awake(){
        if (GameManagerReference == null){
            GameManagerReference = this;
            DontDestroyOnLoad(gameObject);
        }
        else{
            Destroy(gameObject);
        }
    }

    public void SetEnemyObject(GameObject enemyObject){
        EnemyObject = enemyObject;
    }

    public void SetEnemyPrefab(GameObject enemyPrefab){
        EnemyPrefabToLoad = enemyPrefab;
    }

    public void SetEnemyNPC(NPC enemyNPC){
        EnemyNPC = enemyNPC;
        if (enemyNPC != null) {
            DontDestroyOnLoad(enemyNPC.gameObject);
        }
        Debug.Log("CombatManager: Current NPC: " + EnemyNPC);
    }

    public void SetPartyMemberList(List<NPC> partyMemberList){
        PartyMemberList = partyMemberList;
        Debug.Log("CombatManager: PartyMemberList: " + PartyMemberList);
    }
}
