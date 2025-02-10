using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    public NPC currentPartyMemebrsTurn;
    public List<NPC> PartyMemberList = new List<NPC>();  // Initialize the list
    public BattleState currentState;
    private List<object> TurnOrderList = new List<object>();
    private int currentTurnIndex = 0;
    public NPC SelectedPartyMember;   
    public static AttackSO SelectedAttack;
    public static EnemyComponent SelectedEnemyComponent;

    public void Start()
    {
        // Get the list of party members
        PartyManagerReference = FindObjectOfType<PartyManager>();
        PartyMemberList = PartyManagerReference.PartyMemberList;
        InstantiateEnemyPrefab();   // Instantiate the enemy prefab into the battle
        CombatUIControllerReference.SetUpPartyMemberButtons();   // Set up party member buttons
        DescribeParty();  // Log party members & party size
        PartyManagerReference.DeactivePartyMemberObjects(); // Deactivate party members objects in overworld

        SetState(BattleState.START);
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

    public void SetState(BattleState currentState)
    {
        switch (currentState)
        {
            case BattleState.START:
                Debug.Log("BattleState.START");
                StartCombat();
                SetState(BattleState.CREATETURNLIST);
                break;
            case BattleState.CREATETURNLIST:
                Debug.Log("BattleState.CREATETURNLIST");
                CreateTurnList();
                SetState(BattleState.READTURNLIST);
                break;
            case BattleState.READTURNLIST:
                Debug.Log("BattleState.READTURNLIST");
                ReadTurnList();
                break;
            case BattleState.PARTYTURN:
                PartyTurn(currentPartyMemebrsTurn);
                DamagePartyMember(SelectedAttack, SelectedEnemyComponent);
                SelectedAttack = null;
                SelectedEnemyComponent = null;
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

    void StartCombat()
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

    void CreateTurnList()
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

        // Combine debug logs into one line for turn order
        var turnOrderNames = new List<string>();
        for (int i = 0; i < TurnOrderList.Count; i++)
        {
            var entity = TurnOrderList[i];
            string entityName = entity is NPC ? ((NPC)entity).Name : ((EnemyComponent)entity).Name;
            int initiative = GetInitiativeValue(entity);
            turnOrderNames.Add($"{i + 1}. {entityName} (Initiative: {initiative})");
        }
        Debug.Log("Turn Order: " + string.Join(", ", turnOrderNames));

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

    void ReadTurnList()
    {
        Debug.Log("ReadTurnList");
        if (TurnOrderList.Count == 0)
        {
            Debug.LogError("Turn order list is empty!");
            return;
        }

        var currentEntity = TurnOrderList[currentTurnIndex];
        if (currentEntity is NPC)
        {
            currentPartyMemebrsTurn = (NPC)currentEntity;
            SetState(BattleState.PARTYTURN);  
        }
        if(currentEntity is EnemyComponent)
        {
            SetState(BattleState.ENEMYTURN);
        }
    }
    
    void PartyTurn(NPC PartyMember)
    {
        Debug.Log("PartyTurn: " + PartyMember);

        CombatUI combatUI = FindObjectOfType<CombatUI>();
        
        int attackCount = Mathf.Min(combatUI.attackButtons.Length, PartyMember.AvailableAttacks.Count); 

        // Assign PartyMembers Attack SOs to the Attack Buttons
        for (int i = 0; i < attackCount; i++)
        {
            if (PartyMember.AvailableAttacks[i] == null)
            {
                combatUI.attackButtons[i].GetComponentInChildren<Text>().text = "";
            }
            else
            {
                combatUI.attackButtons[i].GetComponent<AttackButton>().attack = PartyMember.AvailableAttacks[i];
                combatUI.attackButtons[i].GetComponentInChildren<Text>().text = PartyMember.AvailableAttacks[i].attackName;
            }
        }

        // Clear any remaining buttons that are not assigned an attack
        for (int i = attackCount; i < combatUI.attackButtons.Length; i++)
        {
            combatUI.attackButtons[i].GetComponentInChildren<Text>().text = "";
            combatUI.attackButtons[i].GetComponent<AttackButton>().attack = null; // Optional: prevent outdated attacks
        }

        combatUI.Panel_PartyMemberChoices.SetActive(true);
        combatUI.Panel_PartySelect.SetActive(false);
        combatUI.Panel_AttackSelect.SetActive(false);

        
    }

     private void DamagePartyMember(AttackSO attack, EnemyComponent enemyComponent){
        enemyComponent.MaxHealth -= attack.baseDamage;
        Debug.Log($"{enemyComponent} took {attack.baseDamage} damage from {attack.name}. {enemyComponent} has {enemyComponent.MaxHealth} left.");
    }

    private NPC SelectPartyMemberTarget()
    {
        // Filter party members with health > 0
        var validTargets = PartyMemberList.FindAll(member => member.MaxHealth > 0);
        
        if (validTargets.Count == 0)
        {
            Debug.LogError("No valid targets found - all party members are defeated!");
            return null;
        }

        // Select random valid target
        int randomIndex = Random.Range(0, validTargets.Count);
        return validTargets[randomIndex];
    }
    private AttackSO GetComponentAttack()
    {
        var currentEntity = TurnOrderList[currentTurnIndex] as EnemyComponent;
        if (currentEntity == null || currentEntity.AttackList_SO == null || currentEntity.AttackList_SO.Count == 0)
        {
            Debug.LogError("Current entity has no attacks available!");
            return null;
        }

        // Select random attack from component's attack list
        int randomIndex = Random.Range(0, currentEntity.AttackList_SO.Count);
        return currentEntity.AttackList_SO[randomIndex];
    }
    private void DamagePartyMember(NPC target, AttackSO attack)
    {
        if (target == null || attack == null) return;

        target.MaxHealth -= attack.baseDamage;
        Debug.Log($"{target.Name} took {attack.baseDamage} damage from {attack.attackName}!");
        
        // Ensure health doesn't go below 0
        target.MaxHealth = Mathf.Max(0, target.MaxHealth);
        
        if (target.MaxHealth <= 0)
        {
            Debug.Log($"{target.Name} has been defeated!");
            PartyMemberList.Remove(target);
            
            // Check if party is completely defeated
            if (PartyMemberList.Count == 0)
            {
                SetState(BattleState.LOST);
            }
        }
    }
    void EnemyTurn()
    {
        Debug.Log("EnemyTurn");

        NPC target = SelectPartyMemberTarget();
        AttackSO attack = GetComponentAttack();

        if (target != null && attack != null)
        {
            DamagePartyMember(target, attack);
            
            // Check if all party members are defeated
            if (PartyMemberList.All(member => member.MaxHealth <= 0))
            {
                Debug.Log("All party members defeated, setting state to LOST.");
                SetState(BattleState.LOST);
                return;
            }
        }
        
        // Increment turn index and wrap around if needed
        currentTurnIndex = (currentTurnIndex + 1) % TurnOrderList.Count;
        Debug.Log($"Setting state to READTURNLIST, currentTurnIndex: {currentTurnIndex}");
        SetState(BattleState.READTURNLIST);
    }
    
}
   