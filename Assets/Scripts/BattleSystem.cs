using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public enum BattleState { START, EDITTURNLIST, READTURNLIST, PARTYTURN, ENEMYTURN, APPLYEFFECTS, PMATTACK, DIALOGUE, WON, LOST }

public class BattleSystem : MonoBehaviour
{
    #region Declarations References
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
    public List<object> TurnOrderList = new List<object>();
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
        // Get the list of party members from the GameManager
        PartyMemberList = GameManager.GameManagerReference.PartyMemberList;

        PartyManagerReference = PartyManager.Instance;
    }
    public void Start(){SetState(BattleState.START);}
    public void SetState(BattleState currentState)
    {
        switch (currentState)
        {
            case BattleState.START:
                Debug.Log("BattleState.START");
                InstantiateEnemyPrefab();                      // Instantiate the enemy prefab into the battle
                PartyManagerReference.PartyDescription();     // DebugLog party members & party size
                Not_SelectableEnemyComponents();             // Make the enemy buttons not pressable yet.
                CreateTurnList();                           // Creates a list of NPCs and EnemyComponents based on their initiative
                combatUI.SetUpPartyMemberButtons(PartyMemberTurnList);  // Set up party member buttons dynamically
                CheckStatusEffect();
                break;
            case BattleState.EDITTURNLIST:
                Debug.Log("BattleState.EDITTURNLIST");
                break;
            case BattleState.READTURNLIST:
                Debug.Log("BattleState.READTURNLIST");
                ReadTurnList();                             // Reads the turn list and SetsState to PartyTurn or EnemyTurn
                break;
            case BattleState.PARTYTURN:
                Debug.Log("BattleState.PARTYTURN");
                SetPartyMemberUI();                             // If it is a party members turn their Portrait, Name Text and Health will come up.
                combatUI.ShowActions();                        // The other choice buttons will be activated for the party member.
                break;
            case BattleState.APPLYEFFECTS:
                Debug.Log("BattleState.APPLYEFFECTS");
                if (SelectedAttack != null && SelectedEnemyComponent != null)
                {
                    var targets = new List<EnemyComponent> { SelectedEnemyComponent };
                    StartCoroutine(ApplyEffectsSequence(SelectedAttack, targets));
                }
                else
                {
                    Debug.LogError("Cannot apply effects: Attack or target is null");
                    SetState(BattleState.READTURNLIST);
                }
                break;
            case BattleState.ENEMYTURN:
                Debug.Log("BattleState.ENEMYTURN");
                combatUI.ShowPartyMembers();                 // Displays PartyMemberButtons panel (removes player choices during enemy turn)
                Invoke("EnemyComponentAttack", 6f);         // Starts Enemies turn after 2 seconds of looking at the Party Members
                break;
            case BattleState.PMATTACK:
                Debug.Log("BattleState.PMATTACK");
                break;
            case BattleState.DIALOGUE:
                Debug.Log("BattleState.DIALOGUE");
                DialogueManager.Instance.StartDialogueBySpeaker(_currentNPC.Name, _currentNPC, true);
                break;
            case BattleState.WON:
                // Won logic
                Debug.Log("VICTORY");
                SetIsEnemy(_currentNPC);
                GameFlags.Instance.SetFlag("needlesResolved", true);
                Debug.Log("needlesResolved flag set to true");
                SceneManager.LoadScene(OverworldBehavior.LastSceneName);
                break;
            case BattleState.LOST:
                Debug.Log("YOU LOOSE");
                break;
        }
    }    
    
    /*
    The START state Instantiates the enemy prefab, sets up the party member buttons, and creates the turn list.
    After those are all set up, it checks for any status effects that might affect the turn order. Specficially the skip status effect.
    Usually there will be nothing to skip on the first turn, but this will be circled back to later each turn.
    After CheckStatusEffect is called the state is set to READTURNLIST.
    */
    #region START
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
            foreach (var component in EnemyComponentManager.ActiveComponents){                
                if (component.HasTurn){
                    combatants.Add(component);}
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
    public void CheckStatusEffect(){
        // If status effect is skip, then skip the turn and ReadTurnList
        Debug.Log("CheckStatusEffect");
        SetState(BattleState.READTURNLIST);
    }

    #endregion
    /* 
    If an NPC is next in the list, Set the state to PARTYTURN
    If an EnemyComponent is next in the list, Set the state to ENEMYTURN
    If the current entity is defeated, remove it from the list and read the turn list again
    If the turn list index overflows, wrap around to the beginning
    */ 
    #region READTURNLIST
    // Helper method to remove defeated entities from turn order
    private void RemoveDefeatedEntity(object entity)
    {
        int indexToRemove = TurnOrderList.IndexOf(entity);
        if (indexToRemove != -1)
        {
            TurnOrderList.RemoveAt(indexToRemove);
            
            // If we removed an entity before the current turn, adjust the index
            if (indexToRemove < currentTurnIndex)
            {
                currentTurnIndex--;
            }
            // If we removed the last entity and current index is now out of bounds
            if (currentTurnIndex >= TurnOrderList.Count)
            {
                currentTurnIndex = 0;
            }
        }
    }

    void ReadTurnList()
    {        
        // First, remove any defeated entities from the list
        for (int i = TurnOrderList.Count - 1; i >= 0; i--)
        {
            var entity = TurnOrderList[i];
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
        if (TurnOrderList.Count == 0)
        {
            Debug.LogError("Turn order list is empty!");
            return;
        }

        // Ensure current index is valid
        currentTurnIndex = Mathf.Clamp(currentTurnIndex, 0, TurnOrderList.Count - 1);
        
        // Get current entity and process turn
        var currentEntity = TurnOrderList[currentTurnIndex];

        if (currentEntity is NPC)
        {
            currentPartyMemebrsTurn = (NPC)currentEntity;
            SetState(BattleState.PARTYTURN);
        }
        else if (currentEntity is EnemyComponent)
        {
            currentEnemyComponentTurn = (EnemyComponent)currentEntity;
            SetState(BattleState.ENEMYTURN);
        }
        else
        {
            Debug.LogError($"Unknown entity type in turn order: {currentEntity.GetType()}");
            currentTurnIndex = (currentTurnIndex + 1) % TurnOrderList.Count;
            SetState(BattleState.READTURNLIST);
        }
    }
    #endregion
    /*
    All PARTYTURN does is set the UI for the party member whose turn it is.
    From there, the player will select an action and the buttons will set the next state.
    The Attack Button sets the PMATTACK state, and the Talk Button sets the TALK state.
    See AttackButton.cs for more details.
    */
    #region PARTYTURN
    void SetPartyMemberUI()
    {
        Debug.Log("PartyTurn: " + currentPartyMemebrsTurn);

        combatUI.DontShowPartyMemberButtons();

        SelectedPartyMember_Name.text = currentPartyMemebrsTurn.Name;
        SelectedPartyMember_Image.sprite = currentPartyMemebrsTurn.currentSpritePortait;
        SelectedPartyMebmber_HealthBarSlider.maxValue = currentPartyMemebrsTurn.MaxHealth;
        SelectedPartyMebmber_HealthBarSlider.value = currentPartyMemebrsTurn.Health;
        
        int attackCount = Mathf.Min(combatUI.attackButtons.Length, currentPartyMemebrsTurn.AvailableAttacks.Count); 

        // Assign PartyMembers Attack SOs to the Attack Buttons
        for (int i = 0; i < attackCount; i++)
        {
            if (currentPartyMemebrsTurn.AvailableAttacks[i] == null)
            {
                Debug.Log("Attack is null");
                combatUI.attackButtons[i].GetComponentInChildren<Text>().text = "";
            }
            else
            {
                combatUI.attackButtons[i].GetComponent<AttackButton>().attack = currentPartyMemebrsTurn.AvailableAttacks[i];
                combatUI.attackButtons[i].GetComponentInChildren<Text>().text = currentPartyMemebrsTurn.AvailableAttacks[i].attackName;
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

    #endregion
    /*
    ENEMYTURN selects a random PartyMember as the target and a random attack from the current enemy component.
    It then applies damage to the target and checks if all party members are defeated.
    */


    #region ENEMYTURN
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
    private AttackSO GetComponentAttack(EnemyComponent component)
    {
        if (component == null){Debug.LogError("Component is null");}
        if (component.AttackList_SO == null){Debug.LogError("Component has no attacks available!");}
        if (component.AttackList_SO.Count == 0){Debug.LogError("Component has no attacks available!");}
        if (component == null || component.AttackList_SO == null || component.AttackList_SO.Count == 0)
        {
            return null;
        }

        // Select random attack from component's attack list
        int randomIndex = Random.Range(0, component.AttackList_SO.Count);
        return component.AttackList_SO[randomIndex];
    }
    private IEnumerator DamagePartyMember(NPC target, AttackSO attack)
    {
        Not_SelectableEnemyComponents();
        if (target == null || attack == null) yield break;

        currentEnemyComponentTurn.StartFlashEffect();
        target.Health -= attack.baseDamage;

        // get the party member button that corresponds to the target and decrease thier healthbar
        foreach (var button in combatUI.partyMemberButtons)
        {
            if (button.GetComponent<PartyMemberButton>().NPC_PartyMemberStored == target.gameObject)
            {
                button.GetComponentInChildren<Slider>().value = target.Health;
                break;
            }
        }
        
        // Wait for both animations to complete
        yield return StartCoroutine(combatUI.ShakeAndFlickerPartyMemberButton(target, attack.baseDamage));

        // Increment turn index after attack is complete
        currentTurnIndex = (currentTurnIndex + 1) % TurnOrderList.Count;
        SetState(BattleState.READTURNLIST);
    }
    void EnemyComponentAttack()
    {
        Debug.Log($"EnemyComponentAttack - Current Index: {currentTurnIndex}");
        
        // Verify we have a valid enemy component
        if (currentEnemyComponentTurn == null)
        {
            var currentEntity = TurnOrderList[currentTurnIndex];
            if (currentEntity is EnemyComponent enemyComponent)
            {
                currentEnemyComponentTurn = enemyComponent;
                Debug.Log($"Set current enemy component to {currentEnemyComponentTurn.Name}");
            }
            else
            {
                Debug.LogError($"Expected EnemyComponent but got {currentEntity.GetType()} at index {currentTurnIndex}");
                SetState(BattleState.READTURNLIST);
                return;
            }
        }

        // Verify the enemy is still alive
        if (currentEnemyComponentTurn.CurrentHealth <= 0)
        {
            Debug.Log($"Enemy {currentEnemyComponentTurn.Name} is defeated, skipping turn");
            currentTurnIndex = (currentTurnIndex + 1) % TurnOrderList.Count;
            SetState(BattleState.READTURNLIST);
            return;
        }
        
        NPC target = SelectPartyMemberTarget();
        AttackSO attack = GetComponentAttack(currentEnemyComponentTurn);
        
        Debug.Log($"Enemy {currentEnemyComponentTurn.Name} attacking. Selected target: {target?.name}, selected attack: {attack?.attackName}");

        if (target != null && attack != null)
        {
            StartCoroutine(DamagePartyMember(target, attack));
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
        else
        {
            Debug.LogError($"Could not process enemy turn - target: {target}, attack: {attack}");
            currentTurnIndex = (currentTurnIndex + 1) % TurnOrderList.Count;
            SetState(BattleState.READTURNLIST);
        }
    }
#endregion






    #region PMATTACK
    public void DamageEnemyComponent(AttackSO attack, EnemyComponent enemyComponent)
    {
        StartCoroutine(DamageEnemyComponentSequence(attack, enemyComponent));
    }
    public void DeactivateEnemyComponents()
    {
        bool anyDeactivated = false;
        foreach (var component in EnemyComponentManager.AllComponents.ToList()) // Create a copy to avoid modification during iteration
        {
            if (component.CurrentHealth <= 0 && component.gameObject.activeSelf)
            {
                Debug.Log($"Deactivating defeated component: {component.Name}");
                component.gameObject.SetActive(false);
                anyDeactivated = true;
            }
        }

        // Only update active components if we actually deactivated something
        if (anyDeactivated)
        {
            EnemyComponentManager.UpdateActiveComponents();
            Debug.Log($"Remaining active components: {EnemyComponentManager.ActiveComponents.Count}");
        }
    }

    private IEnumerator DamageEnemyComponentSequence(AttackSO attack, EnemyComponent enemyComponent)
    {
        Not_SelectableEnemyComponents();
        
        // Apply damage
        enemyComponent.CurrentHealth -= attack.baseDamage;
        
        combatUI.DescriptionText.text = $"{enemyComponent.Name} took {attack.baseDamage} damage from {attack.attackName}. {enemyComponent.Name} has {enemyComponent.CurrentHealth} left.";
        Debug.Log($"{enemyComponent.Name} took {attack.baseDamage} damage from {attack.name}. {enemyComponent.Name} has {enemyComponent.CurrentHealth} left.");
        
        // Play effects and wait for them
        if (enemyComponent.CurrentHealth <= 0)
        {
            enemyComponent.FadeOutEffect();
            yield return new WaitForSeconds(1.5f);
            DeactivateEnemyComponents(); // This will now only deactivate the defeated component
            
            // Check if this was a critical component (head) or if all components are defeated
            if (enemyComponent.isHead || EnemyComponentManager.ActiveComponents.Count == 0)
            {
                Debug.Log(enemyComponent.isHead ? "Head is defeated" : "All components defeated");
                SetState(BattleState.WON);
                yield break; // Exit early since battle is over
            }
        }
        else 
        {
            Not_SelectableEnemyComponents();
            enemyComponent.TakeDamageEffect();
            yield return new WaitForSeconds(1.0f);
        }

        // Continue to next turn
        currentTurnIndex = (currentTurnIndex + 1) % TurnOrderList.Count;
        SetState(BattleState.READTURNLIST);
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

    public void ExecuteAction(AttackSO attack, List<EnemyComponent> targets)
    {
        StartCoroutine(ExecuteActionSequence(attack, targets));
        // Remove any state changes from here - they'll happen in the coroutine
    }

    private IEnumerator ExecuteActionSequence(AttackSO attack, List<EnemyComponent> targets)
    {
        Not_SelectableEnemyComponents(); // Disable input during sequence

        foreach (var target in targets)
        {
            // Apply damage
            yield return new WaitForSeconds(0.5f);
            ApplyDamage(target, attack);
            
            // Apply status effects
            yield return new WaitForSeconds(0.5f);
            ApplyStatusEffects(target, attack);
            
            // Show animations
            yield return new WaitForSeconds(1f);
            ShowEffectAnimations(target);

            yield return new WaitForSeconds(0.5f); // Wait for animations to complete
        }
        
        yield return new WaitForSeconds(1f);
        CheckVictoryConditions();

        // Only change state after everything is complete
        if (currentState != BattleState.WON && currentState != BattleState.LOST)
        {
            currentTurnIndex = (currentTurnIndex + 1) % TurnOrderList.Count;
            SetState(BattleState.READTURNLIST);
        }
    }

    private void ApplyDamage(EnemyComponent target, AttackSO attack)
    {
        if (target == null || attack == null) return;

        float totalDamage = CalculateDamage(attack);
        target.CurrentHealth -= totalDamage;

        // Update UI
        string damageText = $"{target.Name} took {totalDamage} damage from {attack.attackName}!";
        combatUI.DescriptionText.text = damageText;
        Debug.Log(damageText);

        // Trigger damage effect
        if (target.CurrentHealth <= 0)
        {
            target.FadeOutEffect();
            Invoke("DeactivateEnemyComponents", 1.5f);
        }
        else
        {
            target.TakeDamageEffect();
        }
    }



    private void ApplyStatusEffects(EnemyComponent target, AttackSO attack)
    {
        if (target == null || attack == null || attack.statusEffects == null) return;

        foreach (var effect in attack.statusEffects)
        {
            if (Random.value <= attack.effectChance)
            {
                target.ApplyStatusEffect(effect);
                string effectText = $"{target.Name} was affected by {effect.name}!";
                combatUI.DescriptionText.text = effectText;
                Debug.Log(effectText);
            }
        }
    }

    private void ShowEffectAnimations(EnemyComponent target)
    {
        target.TakeDamageEffect();
    }

    private bool IsEnemyCriticalComponentDefeated()
    {
        foreach (var component in EnemyComponentManager.AllComponents)
        {
            if ((component.isHead || component.isCore) && component.CurrentHealth <= 0)
            {
                return true;
            }
        }
        return false;
    }
    #endregion






    #region APPLYEFFECTS
    private IEnumerator ApplyEffectsSequence(AttackSO attack, List<EnemyComponent> targets)
    {
        Debug.Log("Entering ApplyEffectsSequence");
        foreach (var target in targets)
        {
            // Apply damage
            float totalDamage = CalculateDamage(attack);
            target.CurrentHealth -= totalDamage;
            Debug.Log($"Applied {totalDamage} damage to {target.Name}");

            // Show damage animation
            yield return new WaitForSeconds(0.5f);
            if (target.CurrentHealth <= 0)
            {
                target.FadeOutEffect();
                yield return new WaitForSeconds(1.0f);
                DeactivateEnemyComponents();
            }
            else
            {
                target.TakeDamageEffect();
                yield return new WaitForSeconds(1.0f);
            }

            // Apply status effects if any
            if (attack.statusEffects != null && attack.statusEffects.Count > 0)
            {
                foreach (var effect in attack.statusEffects)
                {
                    if (Random.value <= attack.effectChance)
                    {
                        target.ApplyStatusEffect(effect);
                        combatUI.DescriptionText.text = $"{target.Name} was affected by {effect.name}!";
                        yield return new WaitForSeconds(0.5f);
                    }
                }
            }
        }

        // Check victory conditions
        if (CheckVictoryConditions())
        {
            yield break; // Exit if battle is over
        }


        // Move to next turn
        currentTurnIndex = (currentTurnIndex + 1) % TurnOrderList.Count;
        SetState(BattleState.READTURNLIST);
    }

    private bool CheckVictoryConditions()
    {
        // Check if all enemies are defeated
        bool allEnemiesDefeated = EnemyComponentManager.ActiveComponents.Count == 0 || 
                                 EnemyComponentManager.ActiveComponents.All(e => e.CurrentHealth <= 0);

        // Check if all party members are defeated
        bool allPartyDefeated = PartyMemberList.All(p => p.Health <= 0);

        if(IsEnemyCriticalComponentDefeated()){
            SetState(BattleState.WON);
        }
        if (allEnemiesDefeated)
        {
            SetState(BattleState.WON);
            return true;
        }
        else if (allPartyDefeated)
        {
            SetState(BattleState.LOST);
            return true;
        }

        return false;
    }

    private float CalculateDamage(AttackSO attack)
    {
        // Base damage calculation with random variation
        float damageVariation = Random.Range(-attack.additionalDamage, attack.additionalDamage);
        return attack.baseDamage + damageVariation;
    }
    #endregion






    #region DIALOGUE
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
    #endregion






    #region VICTORY
    public void SetIsEnemy(NPC enemy){
        enemy.GetComponent<OverworldBehavior>().isEnemy = false;
        Debug.Log("SetIsEnemy: " + enemy.Name + " is now an enemy: " + enemy.GetComponent<OverworldBehavior>().isEnemy);
    }
    #endregion
}