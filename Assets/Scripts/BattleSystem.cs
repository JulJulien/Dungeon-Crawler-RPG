using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum BattleState { START, TURNLIST, PARTYTURN, ENEMYTURN, WON, LOST }

public class BattleSystem : MonoBehaviour
{
    public GameObject EnemyPrefab;   // Object that will be filled with the Enemy Prefab
    public CombatUI CombatUIControllerReference;
    public PartyManager PartyManagerReference;
    public Enemy EnemyReference;
    public EnemyComponentManager EnemyComponentManagerReference;

    public List<NPC> PartyMemberList;
    public List<EnemyComponent> EnemyComponents;
    public Enemy EnemyReference;

    public List<NPC> PartyMemberList;
    public List<EnemyComponent> EnemyComponents;
    public BattleState currentState;
    
    private List<object> TurnOrderList = new List<object>();
    private int currentTurnIndex = 0;

    public void Start()
    {
        // Get the list of party members
        PartyManagerReference = FindObjectOfType<PartyManager>();
        PartyMemberList = PartyManagerReference.PartyMemberList;
        PartyMemberList = PartyManagerReference.PartyMemberList;

        // Get the list of enemy components
        EnemyReference = FindObjectOfType<Enemy>();
        EnemyComponents = EnemyReference.Components;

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
            EnemyComponentManagerReference = instantiatedEnemy.GetComponent<EnemyComponentManager>();

            if (EnemyComponentManagerReference == null)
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
        Debug.Log("StateSet");
        switch (currentState)
        {
            case BattleState.START:
                Debug.Log("BattleState.START");
                StartCombat(Enemy);
                CreateTurnList(Enemy);
                SetState(BattleState.TURNLIST, Enemy);
                break;
            case BattleState.TURNLIST:
                Debug.Log("BattleState.TURNLIST");
                ReadTurnList(Enemy);
                break;
            case BattleState.PARTYTURN:
                // Party's turn logic
                PartyTurn();
                break;
            case BattleState.ENEMYTURN:
                // Enemy's turn logic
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
    void CreateTurnList(GameObject Enemy)
    {
        TurnOrderList.Clear();

        // Add all party members and enemy components to the turn order list
        foreach (var partyMember in PartyMemberList)
        {
            TurnOrderList.Add(partyMember);
        }

        // Get active components directly from EnemyComponentManager
        if (EnemyComponentManagerReference != null)
        {
            foreach (var component in EnemyComponentManagerReference.ActiveComponents)
            {
                if (component.HasTurn)
                {
                    TurnOrderList.Add(component);
                }
            }
        }
        else
        {
            Debug.LogError("EnemyComponentManager is null when creating turn list!");
        }

        // Sort the turn order list by initiative value (descending)
        TurnOrderList.Sort((a, b) => {
            int initiativeA = GetInitiativeValue(a);
            int initiativeB = GetInitiativeValue(b);
            return initiativeB.CompareTo(initiativeA);
        });

        // Display the complete turn order
        Debug.Log("Turn Order:");
        for (int i = 0; i < TurnOrderList.Count; i++)
        {
            var entity = TurnOrderList[i];
            string entityName = entity is NPC ? ((NPC)entity).Name : ((EnemyComponent)entity).Name;
            int initiative = GetInitiativeValue(entity);
            Debug.Log($"{i + 1}. {entityName} (Initiative: {initiative})");
        }

        currentTurnIndex = 0;
        ReadTurnList(Enemy);
    }

    // Helper method to get initiative value
    int GetInitiativeValue(object entity){
        // Check if the entity is a party member
        if (entity is NPC){
            return ((NPC)entity).Initiative;
        }

        // Check if the entity is an enemy component
        if (entity is EnemyComponent){
            return ((EnemyComponent)entity).Initiative;
        }
        return 0; // Default if entity type is unrecognized
    }

    void ReadTurnList(GameObject Enemy)
    {
        if (TurnOrderList.Count == 0)
        {
            Debug.LogError("Turn order list is empty!");
            return;
        }

        var currentEntity = TurnOrderList[currentTurnIndex];
        SetState(currentEntity is NPC ? BattleState.PARTYTURN : BattleState.ENEMYTURN, Enemy);
    }

    void CreateTurnList(GameObject Enemy)
    {
        // Combined turn list
        List<object> TurnOrderList = new List<object>();
        Debug.Log("penis");

        // Add all party members to the turn order list
        foreach (var partyMember in PartyMemberList){
            TurnOrderList.Add(partyMember);
        }

        // Add all enemy components to the turn order list
        foreach (var enemyComponent in EnemyComponents){
            TurnOrderList.Add(enemyComponent);
        }

        // Sort the turn order list by initiative value (descending)
        TurnOrderList.Sort((a, b) =>{
            int initiativeA = GetInitiativeValue(a);
            int initiativeB = GetInitiativeValue(b);

            // Descending order (higher initiative acts first)
            return initiativeB.CompareTo(initiativeA);
        });

        // Debug: Display the turn order
        foreach (var entity in TurnOrderList){
            Debug.Log(entity + " Initiative: " + GetInitiativeValue(entity));
        }
    }

    // Helper method to get initiative value
    int GetInitiativeValue(object entity){
        // Check if the entity is a party member
        if (entity is NPC){
            return ((NPC)entity).Initiative;
        }

        // Check if the entity is an enemy component
        if (entity is EnemyComponent){
            return ((EnemyComponent)entity).Initiative;
        }
        return 0; // Default if entity type is unrecognized
    }

    void ReadTurnList(GameObject Enemy){}
    void PartyTurn(){
        foreach(var partyMemberButton in CombatUIControllerReference.partyMemberButtons){
            partyMemberButton.interactable = true;     
        }  
    }
    void EnemyTurn(){
        
    }
}
