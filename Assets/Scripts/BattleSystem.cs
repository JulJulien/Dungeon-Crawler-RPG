using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;
using Unity.VisualScripting;


public enum BattleState { START, CREATETURNLIST, READTURNLIST, PARTYTURN, ENEMYTURN, DIALOGUE, WON, LOST }

public class BattleSystem : MonoBehaviour
{
    #region Declarations and References
    public GameObject EnemyPrefab;   // Object that will be filled with the Enemy Prefab
    public Button TalkButton;
    public CombatUI combatUI;
    public PartyMemberButton PartyMemberButtonReference;
    public PartyManager PartyManagerReference;

    public NPC _currentNPC;
    public Enemy EnemyReference;
    public EnemyComponentManager EnemyComponentManager;
    public NPC currentPartyMemebrsTurn;
    public EnemyComponent currentEnemyComponentTurn;
    public List<NPC> PartyMemberList = new List<NPC>();  // Initialize the list
    public BattleState currentState;
    private List<object> TurnOrderList = new List<object>();
    public List<NPC> PartyMemberTurnList = new List<NPC>();
    private int currentTurnIndex = 0;
    public static NPC SelectedPartyMember;   
    public static AttackSO SelectedAttack;
    public static EnemyComponent SelectedEnemyComponent;

    public Text SelectedPartyMember_Name;
    public Image SelectedPartyMember_Image;
    public Slider SelectedPartyMebmber_HealthBarSlider;
    #endregion

    public void Awake()
    {
        // Get the list of party members
        PartyManagerReference = PartyManager.Instance;
        PartyMemberList = PartyManagerReference.PartyMemberList;
    }
    public void Start(){SetState(BattleState.START);}

    public void SetState(BattleState currentState)
    {
        switch (currentState)
        {
            case BattleState.START:
                Debug.Log("BattleState.START");
                InstantiateEnemyPrefab();                       // Instantiate the enemy prefab into the battle
                PartyManagerReference.PartyDescription();     // DebugLog party members & party size
                Not_SelectableEnemyComponents();             // Make the enemy buttons not pressable yet.
                SetState(BattleState.CREATETURNLIST);
                break;
            case BattleState.CREATETURNLIST:
                Debug.Log("BattleState.CREATETURNLIST");
                CreateTurnList();                               // Creates a list of NPCs and EnemyComponents based on their initiative
                combatUI.SetUpPartyMemberButtons(PartyMemberTurnList);            // Set up party member buttons dynamically
                // WaitSeconds(2); // Wait for 2 seconds before reading the turn list: Text Appears saying the enemy approches.
                Debug.Log(PartyMemberTurnList);
                SetState(BattleState.READTURNLIST);            
                break;
            case BattleState.READTURNLIST:
                Debug.Log("BattleState.READTURNLIST");
                ReadTurnList();                             // Reads the turn list and SetsState to PartyTurn or EnemyTurn
                break;
            case BattleState.PARTYTURN:
                SetPartyMemberUI(currentPartyMemebrsTurn);                   // If it is a party members turn their Portrait, Name Text and Health will come up.
                combatUI.SelectAttackAbilityOther();     // The other choice buttons will be activated for the party member.
                break;
            case BattleState.ENEMYTURN:
                combatUI.ShowPartyMembers();                 // Displays PartyMemberButtons panel (removes player choices during enemy turn)
                StartCoroutine(WaitForSeconds(6));          // Starts Enemies turn after 2 seconds of looking at the Party Members
                break;
            case BattleState.DIALOGUE:
                Debug.Log("BattleState.DIALOGUE");
                DialogueManager.Instance.StartDialogueBySpeaker(_currentNPC.Name, _currentNPC, true);
                break;
            case BattleState.WON:
                // Won logic
                Debug.Log("VICTORY");
                GameFlags.Instance.SetFlag("needlesResolved", true);
                //DialogueManager.EndDialogue();
                SceneManager.LoadScene(OverworldBehavior.LastSceneName);

                break;
            case BattleState.LOST:
                // Lost logic
                Debug.Log("YOU LOOSE");
                break;
        }
    }

    #region Functions
    public void InstantiateEnemyPrefab()    
    {
        GameObject EnemyPanel = GameObject.Find("EnemyPanel");
        EnemyPrefab = GameManager.GameManagerReference.EnemyPrefabToLoad;
        _currentNPC = GameManager.GameManagerReference.EnemyNPC;
        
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
        // Sort the PartyMemberList by initiative and make it equal to PartyMemberTurnList<NPC>
         PartyMemberTurnList = PartyMemberList.OrderByDescending(p => p.Initiative).ToList(); 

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
        if (currentEntity is NPC npc && npc.Health <= 0)
        {
            Debug.Log($"{npc.Name} is already defeated! Removing from turn order.");
            TurnOrderList.RemoveAt(currentTurnIndex); // Remove defeated NPC
        }
        else if (currentEntity is EnemyComponent enemyComponent && enemyComponent.CurrentHealth <= 0)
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
    
    void SetPartyMemberUI(NPC PartyMember)
    {
        Debug.Log("PartyTurn: " + PartyMember);

        combatUI.DontShowPartyMemberButtons();

        SelectedPartyMember_Name.text = PartyMember.Name;
        SelectedPartyMember_Image.sprite = PartyMember.currentSpritePortait;
        SelectedPartyMebmber_HealthBarSlider.maxValue = PartyMember.MaxHealth;
        SelectedPartyMebmber_HealthBarSlider.value = PartyMember.Health;

        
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
        Not_SelectableEnemyComponents();
        enemyComponent.CurrentHealth -= attack.baseDamage;
        combatUI.DescriptionText.text = $"{enemyComponent} took {attack.baseDamage} damage from {SelectedAttack.attackName}. {enemyComponent} has {enemyComponent.CurrentHealth} left.";
        Debug.Log($"{SelectedEnemyComponent.Name} took {attack.baseDamage} damage from {attack.name}. {enemyComponent} has {enemyComponent.CurrentHealth} left.");
        
        if (enemyComponent.CurrentHealth <= 0){
            enemyComponent.FadeOutEffect();
        }else enemyComponent.TakeDamageEffect();
        SetState(BattleState.READTURNLIST);

        if (EnemyComponentManager.AllComponents.Count == 0){
            SetState(BattleState.WON);
        }

        if(enemyComponent.isHead == true && enemyComponent.CurrentHealth <= 0){
            Debug.Log("Head is defeated");
            SetState(BattleState.WON);
        }
    }

    private NPC SelectPartyMemberTarget()
    {
        // Filter party members with health > 0
        var validTargets = PartyMemberList.FindAll(member => member.Health > 0);
        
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
        Not_SelectableEnemyComponents();
        if (target == null || attack == null) return;

        // Flash the enemy component and apply damage
        currentEnemyComponentTurn.StartFlashEffect();
        target.Health -= attack.baseDamage;
        
        // Update PartyMemberButton health bar
        combatUI.partyMemberButtons[PartyMemberTurnList.IndexOf(target)].GetComponent<PartyMemberButton>().SetHealth(target.Health);    // This is the nastiest line of code I have ever written.
        Debug.Log("Helath bar updated");   
        SelectedPartyMebmber_HealthBarSlider.value = target.Health;

        
        combatUI.DescriptionText.text = $"{target.Name} took {attack.baseDamage} damage from {attack.attackName}!";
        
        // Ensure health doesn't go below 0
        target.Health = Mathf.Max(0, target.Health);
        
        if (target.Health <= 0)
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
    void EnemyComponentAttack()
    {
        NPC target = SelectPartyMemberTarget();
        AttackSO attack = GetComponentAttack();
        currentEnemyComponentTurn = (EnemyComponent)TurnOrderList[currentTurnIndex];
        
        Debug.Log($"Selected target: {target.name}, selected attack: {attack.attackName}");

        if (target != null && attack != null)
        {
            DamagePartyMember(target, attack);
            Not_SelectableEnemyComponents();
            
            // Check if all party members are defeated
            if (PartyMemberList.All(member => member.Health <= 0))
            {
                combatUI.DescriptionText.text = "All party members defeated.";
                Debug.Log("All party members defeated.");
                SetState(BattleState.LOST);
                return;
            }
        }
        
        // Increment turn index and wrap around if needed
        currentTurnIndex = (currentTurnIndex + 1) % TurnOrderList.Count;
        SetState(BattleState.READTURNLIST);
    }

    public void DeactivateEnemyComponents(){
        foreach (var component in EnemyComponentManager.AllComponents){
            if(component.CurrentHealth <= 0){
                component.gameObject.SetActive(false);
            }
        }
    }

    IEnumerator WaitForSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        EnemyComponentAttack();
    }

    public void Talk()
    {
        // Debug.Log("Dialogue Button pressed");
        combatUI.Panel_PartyMemberChoices.SetActive(false);
        combatUI.Panel_OtherSelect.SetActive(false);

        // Make sure we have a reference to the enemy's NPC component
        //_currentNPC = EnemyReference.GetComponent<NPC>();
        if (_currentNPC == null)
        {
            Debug.LogError("No NPC component found on enemy!");
            return;
        }

        SetState(BattleState.DIALOGUE);
    }

    public void SelectableEnemyComponents(){
        // for each bodypart in EnemyComponet make its button pressable.
        foreach (EnemyComponent bodypart in EnemyComponentManager.AllComponents){
            Button button = bodypart.GetComponent<Button>();
            if (button != null)
            {
                button.interactable = true; // Make the button selectable
            }
        };
    }

    public void Not_SelectableEnemyComponents(){
        // for each bodypart in EnemyComponet make its button not pressable.
        foreach (var bodypart in EnemyComponentManager.AllComponents){
            Button button = bodypart.GetComponent<Button>();
            if (button != null)
            {
                button.interactable = false; // Make the button not selectable
            }
            foreach (var enemyComponent in EnemyComponentManager.AllComponents){
            enemyComponent.canHover = false;
            };
        };

    }

    public void SelectEnemyComponent(){
        combatUI.ShowPartyMembers();
        foreach (var enemyComponent in EnemyComponentManager.AllComponents){
            enemyComponent.canHover = true;
        };
        SelectableEnemyComponents();
    }
    
    public void UpdatePartyMemberButtons(){
        // Health bar changes
    }
    #endregion 
}
   