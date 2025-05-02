using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using System.IO;

public enum BattleState { START, EDITTURNLIST, READTURNLIST, PARTYTURN, ENEMYTURN, APPLYEFFECTS, PMATTACK, DIALOGUE, WON, LOST }

public class BattleSystem : MonoBehaviour
{
    #region Declarations References
    public BattleSystem_START START;
    public BattleSystem_READTURNLIST READTURNLIST;
    public BattleSystem_PARTYTURN PARTYTURN;
    public BattleSystem_DIALOGUE DIALOGUE;
    public BattleSystem_ENEMYTURN ENEMYTURN;
    public BattleSystem_APPLYEFFECTS APPLYEFFECTS;
    public BattleSystem_PMATTACK PMATTACK;
    public BattleSystem_WON WON;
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
    public int currentTurnIndex = 0;
    public static NPC SelectedPartyMember;   
    public static AttackSO SelectedAttack;
    public static int AttackTargetCount;
    static public List<EnemyComponent> AttackTargets = new List<EnemyComponent>();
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
                // Raise combat started event
                GameEvents.RaiseCombatStarted();
                START.InstantiateEnemyPrefab();                      // Instantiate the enemy prefab into the battle
                PartyManagerReference.PartyDescription();     // DebugLog party members & party size
                START.CreateTurnList();                           // Creates a list of NPCs and EnemyComponents based on their initiative
                combatUI.SetUpPartyMemberButtons(PartyMemberTurnList);  // Set up party member buttons dynamically
                START.CheckStatusEffect();
                break;  
            case BattleState.EDITTURNLIST:
                Debug.Log("BattleState.EDITTURNLIST");
                break;
            case BattleState.READTURNLIST:
                Debug.Log("BattleState.READTURNLIST");
                READTURNLIST.CheckIfAllPartyMembersDefeated();
                READTURNLIST.Not_SelectableEnemyComponents();
                READTURNLIST.ReadTurnList();                             // Reads the turn list and SetsState to PartyTurn or EnemyTurn
                break;
            case BattleState.PARTYTURN:
                Debug.Log("BattleState.PARTYTURN");
                PARTYTURN.SetPartyMemberUI();                             // If it is a party members turn their Portrait, Name Text and Health will come up.
                combatUI.ShowActions();                        // The other choice buttons will be activated for the party member.
                if (currentPartyMemebrsTurn != null)
                {
                    combatUI.DescriptionText.text = $"{currentPartyMemebrsTurn.Name}'s Turn";
                }
                break;
            case BattleState.APPLYEFFECTS:
                Debug.Log("BattleState.APPLYEFFECTS");
                StartCoroutine(APPLYEFFECTS.ApplyEffectsSequence(SelectedAttack, AttackTargets));
                break;
            case BattleState.ENEMYTURN:
                Debug.Log("BattleState.ENEMYTURN");
                combatUI.ShowPartyMembers();
                if (currentEnemyComponentTurn != null)
                {
                    combatUI.DescriptionText.text = $"{EnemyReference.Name} Turn";
                }
                StartCoroutine(DelayedEnemyAttack());
                break;
            case BattleState.PMATTACK:
                Debug.Log("BattleState.PMATTACK");
                break;
            case BattleState.DIALOGUE:
                Debug.Log("BattleState.DIALOGUE");
                DialogueManager.Instance.StartDialogue(_currentNPC.dialogueID, _currentNPC, true);
                break;
            case BattleState.WON:
                Debug.Log("VICTORY");
                // Check if the NPC joined the party
                if (_currentNPC != null && PartyManager.Instance.PartyMemberList.Contains(_currentNPC)) {
                    Debug.Log($"{_currentNPC.Name} has joined the party and is set to follow.");
                } else {
                    WON.SetDead(_currentNPC);
                    // Only mark the enemy as defeated through combat if it wasn't resolved through dialogue
                    if (_currentNPC != null && !GameFlags.Instance.IsNpcResolved(_currentNPC.Name)) {
                        GameFlags.Instance.MarkEnemyAsDefeated(_currentNPC.Name);
                    }
                }
                // Raise combat ended event
                GameEvents.RaiseCombatEnded();               
                // Unload the scene
                SceneManager.UnloadSceneAsync("CombatUI");
                break;
            case BattleState.LOST:
                Debug.Log("YOU LOOSE");
                combatUI.DescriptionText.text = "All party members defeated.";
                // set the player to dead
                var playerNPC = PlayerController.Instance.GetComponentInChildren<NPC>();
                playerNPC.GetComponent<OverworldBehavior>().SetOverworldState(OverworldState.DEAD);
                // Raise combat ended event
                GameEvents.RaiseCombatEnded();
                // Unload the scene
                SceneManager.UnloadSceneAsync("CombatUI");
                break;
        }
    }    

    private IEnumerator DelayedEnemyAttack()
    {
        yield return new WaitForSeconds(0.1f);
        ENEMYTURN.EnemyComponentAttack();
    }

    public void OnPartyMemberDefeated(NPC defeatedMember)
    {
        StartCoroutine(DisplayDefeatMessage(defeatedMember));
    }

    private IEnumerator DisplayDefeatMessage(NPC defeatedMember)
    {
        combatUI.DescriptionText.text = $"{defeatedMember.Name} has been defeated!";
        yield return new WaitForSeconds(3);
        combatUI.DescriptionText.text = ""; // Clear the message after 3 seconds
    }
}