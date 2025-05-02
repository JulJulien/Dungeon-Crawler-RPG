using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
public class BattleSystem_READTURNLIST: MonoBehaviour  
{
    /* 
    If an NPC is next in the list, Set the state to PARTYTURN
    If an EnemyComponent is next in the list, Set the state to ENEMYTURN
    If the current entity is defeated, remove it from the list and read the turn list again
    If the turn list index overflows, wrap around to the beginning
    */ 
    public BattleSystem BattleSystemReference;
    public void RemoveDefeatedEntity(object entity)
    {
        int indexToRemove = BattleSystemReference.TurnOrderList.IndexOf(entity);
        if (indexToRemove != -1)
        {
            BattleSystemReference.TurnOrderList.RemoveAt(indexToRemove);
            
            // If we removed an entity before the current turn, adjust the index
            if (indexToRemove < BattleSystemReference.currentTurnIndex)
            {
                BattleSystemReference.currentTurnIndex--;
            }
            // If we removed the last entity and current index is now out of bounds
            if (BattleSystemReference.currentTurnIndex >= BattleSystemReference.TurnOrderList.Count)
            {
                BattleSystemReference.currentTurnIndex = 0;
            }
        }
    }

    public void ReadTurnList()
    {        
        // First, remove any defeated entities from the list
        for (int i = BattleSystemReference.TurnOrderList.Count - 1; i >= 0; i--)
        {
            var entity = BattleSystemReference.TurnOrderList[i];
            if (entity is NPC npc && npc.Health <= 0)
            {
                Debug.Log($"{npc.Name} is defeated - removing from turn order");
                RemoveDefeatedEntity(entity);
            }
            else if (entity is EnemyComponent enemyComponent && enemyComponent.CurrentHealth <= 0)
            {
                Debug.Log($"{enemyComponent.Name} is defeated - removing from turn order");
                RemoveDefeatedEntity(entity);
            }
        }

        // Check if list is empty after removals
        if (BattleSystemReference.TurnOrderList.Count == 0)
        {
            Debug.LogError("Turn order list is empty!");
            return;
        }

        // Ensure current index is valid
        BattleSystemReference.currentTurnIndex = Mathf.Clamp(BattleSystemReference.currentTurnIndex, 0, BattleSystemReference.TurnOrderList.Count - 1);
        
        // Assign turn indices to all entities in the turn order
        for (int i = 0; i < BattleSystemReference.TurnOrderList.Count; i++)
        {
            if (BattleSystemReference.TurnOrderList[i] is EnemyComponent enemyComponent)
            {
                enemyComponent.TurnIndex = i;
            }
        }
        
        // Get current entity and process turn
        var currentEntity = BattleSystemReference.TurnOrderList[BattleSystemReference.currentTurnIndex];

        if (currentEntity is NPC)
        {
            BattleSystemReference.currentPartyMemebrsTurn = (NPC)currentEntity;
            BattleSystemReference.SetState(BattleState.PARTYTURN);
        }
        else if (currentEntity is EnemyComponent)
        {
            BattleSystemReference.currentEnemyComponentTurn = (EnemyComponent)currentEntity;
            BattleSystemReference.SetState(BattleState.ENEMYTURN);
        }
        else
        {
            Debug.LogError($"Unknown entity type in turn order: {currentEntity.GetType()}");
            BattleSystemReference.currentTurnIndex = (BattleSystemReference.currentTurnIndex + 1) % BattleSystemReference.TurnOrderList.Count;
            BattleSystemReference.SetState(BattleState.READTURNLIST);
        }
    }

    public void Not_SelectableEnemyComponents(){
        // for each bodypart in EnemyComponet make its button not pressable.
        foreach (var enemyComponent in BattleSystemReference.EnemyComponentManager.AllComponents){
            enemyComponent.canHover = false;
            enemyComponent.GetComponent<Button>().interactable = false;
        };

    }

    public void CheckIfAllPartyMembersDefeated(){
        if (BattleSystemReference.PartyMemberList.All(member => member.Health <= 0))
        {
            Debug.Log("All party members defeated, ending battle");
            BattleSystemReference.SetState(BattleState.LOST);
        }
    }
}
