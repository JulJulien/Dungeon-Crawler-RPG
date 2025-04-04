using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class BattleSystem_START: MonoBehaviour
{
    /*
    The START state Instantiates the enemy prefab, sets up the party member buttons, and creates the turn list.
    After those are all set up, it checks for any status effects that might affect the turn order. Specficially the skip status effect.
    Usually there will be nothing to skip on the first turn, but this will be circled back to later each turn.
    After CheckStatusEffect is called the state is set to READTURNLIST.
    */
    public BattleSystem BattleSystemReference;

    public void InstantiateEnemyPrefab()    
    {
        GameObject EnemyPanel = GameObject.Find("EnemyPanel");
        GameObject EnemyPrefab = GameManager.GameManagerReference.EnemyPrefabToLoad;
        BattleSystemReference._currentNPC = GameManager.GameManagerReference.EnemyNPC;
        
        Debug.Log("InstantiateEnemyPrefab");

        if (EnemyPrefab != null)
        {
            Debug.Log("EnemyPrefab is not null");
            GameObject instantiatedEnemy = Instantiate(EnemyPrefab);
            instantiatedEnemy.transform.SetParent(EnemyPanel.transform, false);

            // Get references after instantiation
            BattleSystemReference.EnemyReference = instantiatedEnemy.GetComponent<Enemy>();
            BattleSystemReference.EnemyComponentManager = instantiatedEnemy.GetComponent<EnemyComponentManager>();
            Debug.Log("EnemyComponentManager is not null");

            if (BattleSystemReference.EnemyComponentManager == null)
            {
                Debug.LogError("EnemyComponentManager not found on instantiated enemy!");
            }

            // Center the prefab
            RectTransform rectTransform = instantiatedEnemy.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
            Debug.Log("Prefab is centered");
        }
        else
        {
            Debug.LogError("EnemyPrefab is not assigned in the GameManager.");
        }
    }
    
    private List<EnemyComponent> GetEnemyCombatants()
    {
        List<EnemyComponent> combatants = new List<EnemyComponent>();
        
        if (BattleSystemReference.EnemyComponentManager != null)
        {            
            foreach (var component in BattleSystemReference.EnemyComponentManager.ActiveComponents){                
                if (component.HasTurn){
                    combatants.Add(component);}
            }
        }
        else{Debug.LogError("EnemyComponentManager is null when getting combatants!");}
        Debug.Log($"Total combatants found: {combatants.Count}");
        return combatants;
    }

    public void CreateTurnList()
    {
        BattleSystemReference.TurnOrderList.Clear();

        // Add all party members with random initiative
        foreach (var partyMember in BattleSystemReference.PartyMemberList)
        {
            int randomInitiative = Random.Range(1, 21); // Random number between 1 and 20
            partyMember.Initiative = randomInitiative; // Assign random initiative to the party member
            BattleSystemReference.TurnOrderList.Add(partyMember);
        }
        // Sort the PartyMemberList by initiative and make it equal to PartyMemberTurnList<NPC>
         BattleSystemReference.PartyMemberTurnList = BattleSystemReference.PartyMemberList.OrderByDescending(p => p.Initiative).ToList(); 

        // Add enemy combatants with random initiative using the new method
        foreach (var component in GetEnemyCombatants())
        {
            int randomInitiative = Random.Range(1, 21); // Random number between 1 and 20
            component.Initiative = randomInitiative; // Assign random initiative to the enemy component
            BattleSystemReference.TurnOrderList.Add(component);
        }

        // Sort the turn order list by initiative value (descending)
        BattleSystemReference.TurnOrderList.Sort((a, b) => {
            int initiativeA = GetInitiativeValue(a);
            int initiativeB = GetInitiativeValue(b);
            return initiativeB.CompareTo(initiativeA);
        });

        // Combine debug logs into one line for turn order
        var turnOrderNames = new List<string>();
        for (int i = 0; i < BattleSystemReference.TurnOrderList.Count; i++)
        {
            var entity = BattleSystemReference.TurnOrderList[i];
            string entityName = entity is NPC ? ((NPC)entity).Name : ((EnemyComponent)entity).Name;
            int initiative = GetInitiativeValue(entity);
            turnOrderNames.Add($"{i + 1}. {entityName} (Initiative: {initiative})");
        }
        Debug.Log("Turn Order: " + string.Join(", ", turnOrderNames));

        BattleSystemReference.currentTurnIndex = 0;
    }

    // Helper method to get initiative value
    int GetInitiativeValue(object entity){
        if (entity is NPC){
            return ((NPC)entity).Initiative;
        }
        if (entity is EnemyComponent){
            return ((EnemyComponent)entity).Initiative;
        }
        return 0; // Default if entity type is unrecognized
    }
    public void CheckStatusEffect(){
        // If status effect is skip, then skip the turn and ReadTurnList
        Debug.Log("CheckStatusEffect");
        BattleSystemReference.SetState(BattleState.READTURNLIST);
    }

    
}
