using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

public enum OverworldState { IDLE, CONTROLLED, IDLEHOSTILE, FOLLOW, PATROL, HOSTILECHASE, DEAD}

public class OverworldBehavior : MonoBehaviour
{
    #region Declarations
    public FieldOfView FOV;
    public NPC NPC;
    public PlayerController PlayerController;

    [Header("State Variables")]
    public CONTROLLED CONTROLLED;
    public FOLLOW FOLLOW;
    public PATROL PATROL;
    public IDLE IDLE;
    public IDLEHOSTILE IDLEHOSTILE;
    public HOSTILECHASE HOSTILECHASE;
    public DEAD DEAD;

    [Header("Movement Settings")]
    public int moveSpeed;
    public float agentPatrolSpeed = 3.5f;
    public float agentChaseSpeed = 3.5f;
    public List<GameObject> patrolPoints = new List<GameObject>();
    public List<GameObject> FrozenNPCs = new List<GameObject>();
    public List<float> FrozenNPCs_Speeds = new List<float>();
    [ReadOnly] public int PatrolIndex;
    [ReadOnly] public GameObject PartyLeader;
    [ReadOnly] public int record;
    [ReadOnly] public bool isEnemy;
    public bool Frozen;
    public OverworldState currentState;
    [ReadOnly] public OverworldState previousState;
    [ReadOnly] public static string LastSceneName;
    [ReadOnly] public Transform AI_Target;
    public NavMeshAgent agent;
    public int array_size = 200; // amount of positions to record
    [ReadOnly] public List<float> pos_x;
    [ReadOnly] public List<float> pos_y;
    [ReadOnly] public float previousX;
    [ReadOnly] public float previousY;
    [ReadOnly] public float deltaX;
    [ReadOnly] public float deltaY;
    [ReadOnly] public bool FOV_Active;
    [ReadOnly] public float lastStateChangeTime = 0f;
    [ReadOnly] public float stateChangeCooldown = 1f;
    [ReadOnly] public float lastCombatTriggerTime = 0f;
    public float combatTriggerCooldown = 1f;  // Cooldown time in seconds
    #endregion

    private void OnEnable()
    {
        // Subscribe to GameEvents
        GameEvents.OnDialogueStarted += HandleDialogueStarted;
        GameEvents.OnDialogueEnded += HandleDialogueEnded;
        GameEvents.OnDescriptionStarted += HandleDescriptionStarted;
        GameEvents.OnDescriptionEnded += HandleDescriptionEnded;
        GameEvents.OnCombatStarted += HandleCombatStarted;
        GameEvents.OnCombatEnded += HandleCombatEnded;

        // Reinitialize the current state when the scene is loaded
        if (currentState != OverworldState.DEAD) // Don't reinitialize if dead
        {
            SetOverworldState(currentState);
            Debug.Log($"Reinitialized {currentState} state for {gameObject.name}");
        }
    }
    
    private void OnDisable()
    {
        // Unsubscribe from GameEvents
        GameEvents.OnDialogueStarted -= HandleDialogueStarted;
        GameEvents.OnDialogueEnded -= HandleDialogueEnded;
        GameEvents.OnDescriptionStarted -= HandleDescriptionStarted;
        GameEvents.OnDescriptionEnded -= HandleDescriptionEnded;
        GameEvents.OnCombatStarted -= HandleCombatStarted;
        GameEvents.OnCombatEnded -= HandleCombatEnded;
    }
    
    private void HandleDescriptionStarted(){
        PlayerController.canMove = false;
        // Clear any previous frozen NPCs
        FrozenNPCs.Clear();
        
        // Get all active NPCs
        OverworldBehavior[] overworldBehaviors = GameObject.FindObjectsOfType<OverworldBehavior>();
        foreach (OverworldBehavior overworldBehavior in overworldBehaviors)
        {
            if (overworldBehavior.agent.enabled)
            {
                // Remember the speed of the NPC
                overworldBehavior.FrozenNPCs_Speeds.Add(overworldBehavior.agent.speed);
                // Stop the NPC
                overworldBehavior.agent.velocity = Vector3.zero;
                // Add the NPC to the list of frozen NPCs
                FrozenNPCs.Add(overworldBehavior.gameObject);
                Debug.Log("OverworldBehavior HandleDialogueStarted: " + overworldBehavior.gameObject.name);
            }
        }
    }
  
    private void HandleDescriptionEnded()
    {
        PlayerController.canMove = true;
        // get every NPC in the FrozenNPCs list and make them able to move
        if (FrozenNPCs.Count > 0)
        {
            foreach (GameObject npc in FrozenNPCs)
            {
                // Restore the speed of the NPC
                npc.GetComponent<OverworldBehavior>().agent.speed = npc.GetComponent<OverworldBehavior>().FrozenNPCs_Speeds[npc.GetComponent<OverworldBehavior>().FrozenNPCs_Speeds.Count - 1];
            }
            // Clear the list of frozen NPCs
            FrozenNPCs.Clear();
        }
    }

    private void HandleDialogueStarted()
    {
        PlayerController.canMove = false;
        
        // Clear any previous frozen NPCs
        FrozenNPCs.Clear();
        
        // Get all active NPCs
        OverworldBehavior[] overworldBehaviors = GameObject.FindObjectsOfType<OverworldBehavior>();
        foreach (OverworldBehavior overworldBehavior in overworldBehaviors)
        {
            if (overworldBehavior.agent.enabled)
            {
                // Remember the speed of the NPC
                overworldBehavior.FrozenNPCs_Speeds.Add(overworldBehavior.agent.speed);
                // Stop the NPC
                overworldBehavior.agent.velocity = Vector3.zero;
                // Add the NPC to the list of frozen NPCs
                FrozenNPCs.Add(overworldBehavior.gameObject);
                Debug.Log("OverworldBehavior HandleDialogueStarted: " + overworldBehavior.gameObject.name);
            }
        }
    }

    private void HandleDialogueEnded()
    {
        PlayerController.canMove = true;
        // get every NPC in the FrozenNPCs list and make them able to move
        if (FrozenNPCs.Count > 0)
        {
            foreach (GameObject npc in FrozenNPCs)
            {
                // Restore the speed of the NPC
                npc.GetComponent<OverworldBehavior>().agent.speed = npc.GetComponent<OverworldBehavior>().FrozenNPCs_Speeds[npc.GetComponent<OverworldBehavior>().FrozenNPCs_Speeds.Count - 1];
            }
            // Clear the list of frozen NPCs
            FrozenNPCs.Clear();
        }
    }

    private void HandleCombatStarted()
    {
        // Freeze all NPCs
        OverworldBehavior[] overworldBehaviors = GameObject.FindObjectsOfType<OverworldBehavior>();
        foreach (OverworldBehavior overworldBehavior in overworldBehaviors)
        {
            if (overworldBehavior.agent.enabled)
            {
                overworldBehavior.agent.isStopped = true;
                overworldBehavior.Frozen = true;
                Debug.Log("NPC frozen: " + overworldBehavior.gameObject.name);
            }
        }
        // Freeze player
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.canMove = false;
            Debug.Log("Player frozen");
        }
    }

    private void HandleCombatEnded()
    {
        // Unfreeze all NPCs
        OverworldBehavior[] overworldBehaviors = GameObject.FindObjectsOfType<OverworldBehavior>();
        foreach (OverworldBehavior overworldBehavior in overworldBehaviors)
        {
            if (overworldBehavior.agent.enabled)
            {
                overworldBehavior.agent.isStopped = false;
                overworldBehavior.Frozen = false;
                Debug.Log("NPC unfrozen: " + overworldBehavior.gameObject.name);
            }
        }
        // Unfreeze player
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.canMove = true;
            Debug.Log("Player unfrozen");
        }
    }

    void Awake(){
        // Positions for Controlled State
        NPC = GetComponent<NPC>();
        PlayerController = GameObject.Find("PlayerObject").GetComponent<PlayerController>();
        pos_x = new List<float>(new float[array_size]);
        pos_y = new List<float>(new float[array_size]);

        SetOverworldState(currentState);
    }

    void Start(){
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        PatrolIndex = 0;
    }


    // Set the State of the NPC
    // The functios in the State will be called First.
    public void SetOverworldState(OverworldState newState)
    {
        // Cleanup previous state
        // Disables everything in the previous state.
        CleanupState();

        // Initialize new state once.
        switch (newState)
        {   
            case OverworldState.CONTROLLED:
                CONTROLLED.Controlled();
                break;
            case OverworldState.FOLLOW:
                FOLLOW.Follow();
                break;      
            case OverworldState.PATROL:
                FOV.Patrol_SetFOVValues(FOV.viewAngleEnum, FOV.viewLengthEnum);
                PATROL.Patrol();
                FOV.UpdateFOVColor(newState);
                break;
            case OverworldState.IDLE:
                IDLE.Idle();
                break;
            case OverworldState.IDLEHOSTILE:
                IDLEHOSTILE.IdleHostile();
                break;
            case OverworldState.HOSTILECHASE:
                FOV.Chase_SetFOVValues(FOV.chaseViewAngleEnum, FOV.chaseViewLengthEnum);
                HOSTILECHASE.HostileChase();
                FOV.UpdateFOVColor(newState);
                break;
            case OverworldState.DEAD:
                DEAD.Dead();
                break;
        }
        previousState = currentState;
        currentState = newState;
        Debug.Log("OverworldBehavior SetOverworldState: " + newState);
    
    }

    // Movement will be updated every frame.
    private void Update()
    {
        switch(currentState){
            case OverworldState.CONTROLLED:
                // Controlled State will be updated every frame. Party Member positions will be recorded.
                CONTROLLED.ControlledUpdate();
                break;
            case OverworldState.PATROL:
                PATROL.PatrolUpdate();
                if (FOV.SeesPlayer() && Time.time - lastStateChangeTime > stateChangeCooldown)
                {
                    lastStateChangeTime = Time.time;
                    SetOverworldState(OverworldState.HOSTILECHASE);
                }
                break;
            case OverworldState.HOSTILECHASE:
                HOSTILECHASE.HostileChaseUpdate();
                if (!FOV.SeesPlayer() && Time.time - lastStateChangeTime > stateChangeCooldown && patrolPoints.Count > 0)
                {
                    lastStateChangeTime = Time.time;
                    SetOverworldState(OverworldState.PATROL);
                }
                break;
            default:
                break;
        }
    }

    private void CleanupState()
    {
        AI_Target = null;
        FOV_Active = false;
        if (agent != null)
        {
            agent.enabled = false;
        }
        isEnemy = false;
        NPC.canTalk = false;
    }


    // When Player or PartyMember collides with an Enemy, the Enemy will enter combat.
    private void OnTriggerEnter2D(Collider2D collider){
        // Check if the Enemy collided with the Player or a PartyMember
        Debug.Log("OverworldBehavior OnTriggerEnter2D isInCombat: ");
        if (isEnemy)
        {
             // An NPC will only enter combat if there is an EnemyPrefab attatched in the Enemy.cs file. 
            // and if the NPC's isEnemy checkbox is set to true in the inspector.
            Debug.Log("OverworldBehavior OnTriggerEnter2D");
            if ((collider.CompareTag("Player") || collider.CompareTag("PartyMember")) && collider is BoxCollider2D)
            {
                // Check if we're still in cooldown
                if (Time.time - lastCombatTriggerTime < combatTriggerCooldown)
                {
                    Debug.Log("Combat trigger is in cooldown");
                    return;
                }

                Debug.Log("OverworldBehavior OnTriggerEnter2D Player");
                Enemy enemy = GetComponent<Enemy>();
                if (enemy.EnemyCombatPrefab != null)
                {
                    Debug.Log("OverworldBehavior OnTriggerEnter2D Enemy");
                    GameManager.GameManagerReference.SetPartyMemberList(PartyManager.Instance.PartyMemberList);
                    GameManager.GameManagerReference.SetEnemyObject(enemy.gameObject);
                    GameObject enemyPrefab = enemy.EnemyCombatPrefab;
                    GameManager.GameManagerReference.SetEnemyPrefab(enemyPrefab);
                    GameManager.GameManagerReference.SetEnemyNPC(enemy.GetComponentInParent<NPC>());
                    Debug.Log("OverwolrdBehavior  SetEnemyNPC");

                    Debug.Log("Player has entered " + enemyPrefab.name + " trigger... Loading CombatUI");

                    LastSceneName = SceneManager.GetActiveScene().name;
                    lastCombatTriggerTime = Time.time;  // Update the last trigger time
                    StartCoroutine(LoadCombatScene());
                }
                else{Debug.LogWarning("Missing Enemy Prefab");}
            }
        }
    }

    private IEnumerator LoadCombatScene()
    {
        // Check if combat scene is already loaded
        if (SceneManager.GetSceneByName("CombatUI").isLoaded)
        {
            Debug.LogWarning("Combat scene is already loaded!");
            yield break;
        }

        // Load the combat scene additively
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("CombatUI", LoadSceneMode.Additive);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Set the combat scene as active
        Scene combatScene = SceneManager.GetSceneByName("CombatUI");
        SceneManager.SetActiveScene(combatScene);
    }
}
    