using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum BattleState { START, CREATETURNLIST, READTURNLIST, PARTYTURN, ENEMYTURN, WON, LOST }

public class BattleSystem : MonoBehaviour
{
    public GameObject EnemyPrefab;   // Object that will be filled with the Enemy Prefab
    public CombatUI CombatUIControllerReference;
    public PartyManager PartyManagerReference;
    public Enemy EnemyReference;
    public EnemyComponentManager EnemyComponentManager;

    public List<NPC> PartyMemberList = new List<NPC>();  // Initialize the list
    public BattleState currentState;
    
    private List<object> TurnOrderList = new List<object>();
    private int currentTurnIndex = 0;

    public void Start()
    {
        // Get the list of party members
        PartyManagerReference = FindObjectOfType<PartyManager>();
        PartyMemberList = PartyManagerReference.PartyMemberList;
        InstantiateEnemyPrefab();   // Instantiate the enemy prefab into the battle
        CombatUIControllerReference.SetUpPartyMemberButtons();   // Set up party member buttons
        DescribeParty();  // Log party members & party size
        PartyManagerReference.DeactivePartyMemberObjects(); // Deactivate party members objects in overworld

        SetState(BattleState.START, EnemyPrefab);
    }

    public void InstantiateEnemyPrefab()
    {
        GameObject EnemyPanel = GameObject.Find("EnemyPanel");
        EnemyPrefab = GameManager.GameManagerReference.EnemyPrefabToLoad;
        
        if (EnemyPrefab != null)
        {
            GameObject instantiatedEnemy = Instantiate(EnemyPrefab);
            instantiatedEnemy.transform.SetParent(EnemyPanel.transform, false);

            // Get references after instantiation
            EnemyReference = instantiatedEnemy.GetComponent<Enemy>();
            EnemyComponentManager = instantiatedEnemy.GetComponent<EnemyComponentManager>();

            if (EnemyComponentManager == null)
            {
                Debug.LogError("EnemyComponentManager not found on instantiated enemy!");
            }

            // Center the prefab
            RectTransform rectTransform = instantiatedEnemy.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;

            Debug.Log($"{instantiatedEnemy.name} instantiated and centered.");
        }
        else
        {
            Debug.LogError("EnemyPrefab is not assigned in the GameManager.");
        }
    }

    public void DescribeParty()
    {
        if (PartyManagerReference != null)
        {
            PartyManagerReference.PartyDescription();
        }
        else
        {
            Debug.LogError("PartyManagerReference is not set.");
        }
    }

    public void SetState(BattleState currentState, GameObject Enemy)
    {
        switch (currentState)
        {
            case BattleState.START:
                Debug.Log("BattleState.START");
                StartCombat(Enemy);
                SetState(BattleState.CREATETURNLIST, Enemy);
                break;
            case BattleState.CREATETURNLIST:
                Debug.Log("BattleState.CREATETURNLIST");
                CreateTurnList(Enemy);
                SetState(BattleState.READTURNLIST,Enemy);
                break;
            case BattleState.READTURNLIST:
                Debug.Log("BattleState.READTURNLIST");
                ReadTurnList(Enemy);
                break;
            case BattleState.PARTYTURN:
                PartyTurn();
                break;
            case BattleState.ENEMYTURN:
                EnemyTurn();
                break;
            case BattleState.WON:
                // Won logic
                break;
            case BattleState.LOST:
                // Lost logic
                break;
        }
    }

    void StartCombat(GameObject Enemy)
    {
        Debug.Log("Battle Start");
    }

    private List<EnemyComponent> GetEnemyCombatants()
    {
        List<EnemyComponent> combatants = new List<EnemyComponent>();
        
        if (EnemyComponentManager != null)
        {
            Debug.Log($"Found {EnemyComponentManager.ActiveComponents.Count} active components");
            
            foreach (var component in EnemyComponentManager.ActiveComponents){
                Debug.Log($"Checking component: {component.Name}, HasTurn: {component.HasTurn}");
                
                if (component.HasTurn){
                    combatants.Add(component);
                    Debug.Log($"Added combatant: {component.Name} with initiative: {component.Initiative}");}
                else{
                    Debug.Log($"Skipped {component.Name} because HasTurn is false");}
            }
        }
        else{Debug.LogError("EnemyComponentManager is null when getting combatants!");}

        Debug.Log($"Total combatants found: {combatants.Count}");
        return combatants;
    }

    void CreateTurnList(GameObject Enemy)
    {
        TurnOrderList.Clear();

        // Add all party members
        foreach (var partyMember in PartyMemberList){
            TurnOrderList.Add(partyMember);
        }

        // Add enemy combatants using the new method
        foreach (var component in GetEnemyCombatants()){
            TurnOrderList.Add(component);
        }

        // Sort the turn order list by initiative value (descending)
        TurnOrderList.Sort((a, b) => {
            int initiativeA = GetInitiativeValue(a);
            int initiativeB = GetInitiativeValue(b);
            return initiativeB.CompareTo(initiativeA);
        });

        // Display the complete turn order
        Debug.Log("Turn Order:");
        for (int i = 0; i < TurnOrderList.Count; i++){
            var entity = TurnOrderList[i];
            string entityName = entity is NPC ? ((NPC)entity).Name : ((EnemyComponent)entity).Name;
            int initiative = GetInitiativeValue(entity);
            Debug.Log($"{i + 1}. {entityName} (Initiative: {initiative})");
        }

        currentTurnIndex = 0;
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

    void ReadTurnList(GameObject Enemy){
        if (TurnOrderList.Count == 0){
            Debug.LogError("Turn order list is empty!");
            return;
        }

        var currentEntity = TurnOrderList[currentTurnIndex];
        SetState(currentEntity is NPC ? BattleState.PARTYTURN : BattleState.ENEMYTURN, Enemy);
    }

    void PartyTurn(){
        Debug.Log("PartyTurn");
        foreach(var partyMemberButton in CombatUIControllerReference.partyMemberButtons){
            partyMemberButton.interactable = true;     
        }  
    }

    void EnemyTurn(){
        Debug.Log("EnemyTurn");
    }
}
