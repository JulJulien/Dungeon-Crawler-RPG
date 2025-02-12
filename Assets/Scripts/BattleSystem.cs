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
    public Button TalkButton;

    public CombatUI combatUI;
    public PartyManager PartyManagerReference;
    public Enemy EnemyReference;
    public EnemyComponentManager EnemyComponentManager;
    public NPC currentPartyMemebrsTurn;
    public EnemyComponent currentEnemyComponentTurn;
    public List<NPC> PartyMemberList = new List<NPC>();  // Initialize the list
    public BattleState currentState;
    private List<object> TurnOrderList = new List<object>();
    private int currentTurnIndex = 0;
    public static NPC SelectedPartyMember;   
    public static AttackSO SelectedAttack;
    public static EnemyComponent SelectedEnemyComponent;

    public Text SelectedPartyMember_Name;
    public Image SelectedPartyMember_Image;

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
                break;
            case BattleState.ENEMYTURN:
                CombatUIControllerReference.ShowPartyMemberButtons();
                StartCoroutine(WaitForSeconds(6)); // Starts Enemies turn after 2 seconds of looking at the Party Members
                break;
            case BattleState.WON:
                // Won logic
                Debug.Log("VICTORY");
                break;
            case BattleState.LOST:
                // Lost logic
                Debug.Log("YOU LOOSE");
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

        // Add all party members with random initiative
        foreach (var partyMember in PartyMemberList)
        {
            int randomInitiative = Random.Range(1, 21); // Random number between 1 and 20
            partyMember.Initiative = randomInitiative; // Assign random initiative to the party member
            TurnOrderList.Add(partyMember);
        }

        // Add enemy combatants with random initiative using the new method
        foreach (var component in GetEnemyCombatants())
        {
            int randomInitiative = Random.Range(1, 21); // Random number between 1 and 20
            component.Initiative = randomInitiative; // Assign random initiative to the enemy component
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
        if (TurnOrderList.Count == 0)
        {
            Debug.LogError("Turn order list is empty!");
            return;
        }

        var currentEntity = TurnOrderList[currentTurnIndex];

        // Check if currentEntity is NPC or EnemyComponent and access MaxHealth accordingly
        if (currentEntity is NPC npc && npc.MaxHealth <= 0)
        {
            Debug.Log($"{npc.Name} is already defeated! Removing from turn order.");
            TurnOrderList.RemoveAt(currentTurnIndex); // Remove defeated NPC
        }
        else if (currentEntity is EnemyComponent enemyComponent && enemyComponent.MaxHealth <= 0)
        {
            Debug.Log($"{enemyComponent.Name} is already defeated! Removing from turn order.");
            TurnOrderList.RemoveAt(currentTurnIndex); // Remove defeated EnemyComponent
        }

        // If the current entity was removed, adjust the turn index
        if (TurnOrderList.Count == 0)
        {
            Debug.LogError("Turn order list is empty after removal!");
            return;
        }

        // Wrap around if the current index exceeds the list count
        currentTurnIndex %= TurnOrderList.Count;

        // Proceed with the turn for the current entity
        currentEntity = TurnOrderList[currentTurnIndex];

        Debug.Log("ReadTurnList");

        if (currentEntity is NPC)
        {
            currentPartyMemebrsTurn = (NPC)currentEntity;
            SetState(BattleState.PARTYTURN);
        }
        else if (currentEntity is EnemyComponent)
        {
            SetState(BattleState.ENEMYTURN);
        }
    }
    
    void PartyTurn(NPC PartyMember)
    {
        Debug.Log("PartyTurn: " + PartyMember);

        CombatUIControllerReference.DontShowPartyMemberButtons();

        SelectedPartyMember_Name.text = PartyMember.Name;
        SelectedPartyMember_Image.sprite = PartyMember.currentSpritePortait;

        
        int attackCount = Mathf.Min(combatUI.attackButtons.Length, PartyMember.AvailableAttacks.Count); 

        // Assign PartyMembers Attack SOs to the Attack Buttons
        for (int i = 0; i < attackCount; i++)
        {
            if (PartyMember.AvailableAttacks[i] == null)
            {
                Debug.Log("Attack is null");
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

        // Increment turn index and wrap around if needed
        currentTurnIndex = (currentTurnIndex + 1) % TurnOrderList.Count;
        
    }

    public void DamageEnemyComponent(AttackSO attack, EnemyComponent enemyComponent){
        enemyComponent.MaxHealth -= attack.baseDamage;
        CombatUIControllerReference.DescriptionText.text = $"{enemyComponent} took {attack.baseDamage} damage from {SelectedAttack.attackName}. {enemyComponent} has {enemyComponent.MaxHealth} left.";
        Debug.Log($"{SelectedEnemyComponent.Name} took {attack.baseDamage} damage from {attack.name}. {enemyComponent} has {enemyComponent.MaxHealth} left.");
        if (enemyComponent.MaxHealth <= 0){
            DeactivateEnemyComponents();
        }
        SetState(BattleState.READTURNLIST);

        if (EnemyComponentManager.AllComponents.Count == 0){
            SetState(BattleState.WON);
        }

        if(enemyComponent.isHead == true && enemyComponent.MaxHealth <= 0){
            Debug.Log("Head is defeated");
            SetState(BattleState.WON);
        }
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
        CombatUIControllerReference.DescriptionText.text = $"{target.Name} took {attack.baseDamage} damage from {attack.attackName}!";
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
        Debug.Log($"Selected target: {target}, selected attack: {attack}");

        if (target != null && attack != null)
        {
            DamagePartyMember(target, attack);
            
            // Check if all party members are defeated
            if (PartyMemberList.All(member => member.MaxHealth <= 0))
            {
                CombatUIControllerReference.DescriptionText.text = "All party members defeated.";
                Debug.Log("All party members defeated.");
                SetState(BattleState.LOST);
                return;
            }
        }
        
        // Increment turn index and wrap around if needed
        currentTurnIndex = (currentTurnIndex + 1) % TurnOrderList.Count;
        Debug.Log($"Setting state to READTURNLIST, currentTurnIndex: {currentTurnIndex}");
        SetState(BattleState.READTURNLIST);
    }

    void DeactivateEnemyComponents(){
        foreach (var component in EnemyComponentManager.AllComponents){
            if(component.MaxHealth <= 0){
                component.gameObject.SetActive(false);
            }
        }
    }

    
    IEnumerator WaitForSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        EnemyTurn();
    }

    public void Talk(){Debug.Log("Dialouge Button pressed");}
}
   