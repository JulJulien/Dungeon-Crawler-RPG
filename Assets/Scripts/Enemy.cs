using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string Name;
     public GameObject EnemyCombatPrefab;
    public int MaxTurns;
    public int MinTurns;
    public List<EnemyComponent> Components;
    public List<EnemyComponent> InactiveComponents;
    public List<AttackSO> AvailableAttacks;


    public void HideComponents(){
        foreach(var inactiveComponent in InactiveComponents){
            inactiveComponent.gameObject.SetActive(false);
        }
    }
    public void GetAllAttacks(){       
        foreach(var component in Components){
            Debug.Log("$component");
            
            foreach (var attack in component.AttackList_SO){
                Debug.Log("$attack");
                AvailableAttacks.Add(attack);
            }
        }
    }

    public void RemoveAttack(AttackSO attack){
        AvailableAttacks.Remove(attack);
    }
}
