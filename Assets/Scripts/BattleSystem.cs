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

    public List<NPC> PartyMemberList;
    public List<EnemyComponent> EnemyComponents;
    public BattleState currentState;
    
    public void Start()
    {
        // Get the list of party members
        PartyManagerReference = FindObjectOfType<PartyManager>();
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
        GameObject EnemyPanel = GameObject.Find("EnemyPanel"); // Object that will be filled with the Enemy Prefab
        EnemyPrefab = GameManager.GameManagerReference.EnemyPrefabToLoad; // Load the enemy prefab from the GameManager
        if (EnemyPrefab != null)
        {
            // Instantiate the enemy in the battle scene
            GameObject instantiatedEnemy = Instantiate(EnemyPrefab); // Create an instance of the prefab
            instantiatedEnemy.transform.SetParent(EnemyPanel.transform, false); // Set the parent to EnemyPanel

            // Center-middle the prefab
            RectTransform rectTransform = instantiatedEnemy.GetComponent<RectTransform>();
            
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f); // Set anchor point to center
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);     // Set pivot to center
            rectTransform.anchoredPosition = Vector2.zero;     // Position it at the center


            Debug.Log(instantiatedEnemy.name + " instantiated and centered.");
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
