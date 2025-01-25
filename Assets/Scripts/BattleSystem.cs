using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public enum BattleState { START, PARTYTURN, ENEMYTURN, WON, LOST }

public class BattleSystem : MonoBehaviour
{
    public GameObject EnemyPrefab;   // Object that will be filled with the Enemy Prefab
    public CombatUI CombatUIControllerReference;
    public PartyManager PartyManagerReference;
    public BattleState currentState;
    

    

    public void Start()
    {
        PartyManagerReference = FindObjectOfType<PartyManager>();
    
        InstantiateEnemyPrefab();   // Instantiate the enemy prefab into the battle
        CombatUIControllerReference.SetUpPartyMemberButtons();   // Set up party member buttons
        DescribeParty();  // Log party members & party size
        PartyManagerReference.DeactivePartyMemberObjects(); // Deactivate party members objects in overworld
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
    void PartyTurn(){
        foreach(var partyMemberButton in CombatUIControllerReference.partyMemberButtons){
            partyMemberButton.interactable = true;     
        }  
    }
    void EnemyTurn(){
        
    }
}
