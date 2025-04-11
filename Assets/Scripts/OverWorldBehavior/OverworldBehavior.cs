using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

// IDLE will be the default state for all NPCs. As long as it is first in this list of Enums. 
public enum OverworldState { CONTROLLED, IDLE, IDLEHOSTILE, FOLLOW, PATROL, HOSTILECHASE, DEAD}

public class OverworldBehavior : MonoBehaviour
{
    public CONTROLLED CONTROLLED;
    public FOLLOW FOLLOW;
    public PATROL PATROL;
    public IDLE IDLE;
    public IDLEHOSTILE IDLEHOSTILE;
    public HOSTILECHASE HOSTILECHASE;
    public DEAD DEAD;

    public GameObject PartyLeader;
    public int record;
    public int moveSpeed;
    [ReadOnly]public bool isEnemy;
    [SerializeField] public OverworldState _currentState;
    [ReadOnly] public static string LastSceneName;
    [SerializeField] public Transform AI_Target;
    public NavMeshAgent agent;
    public List<GameObject> patrolPoints = new List<GameObject>();
    public int PatrolIndex;
    public int array_size = 80; // amount of positions to record
    public List<float> pos_x;
    public List<float> pos_y;
    public float previousX;
    public float previousY;
    public float deltaX;
    public float deltaY;
    public bool FOV_Active;
    public Dictionary<OverworldState, List<OverworldState>> validTransitions = new Dictionary<OverworldState, List<OverworldState>>();

    public OverworldState CurrentState 
    { 
        get => _currentState;
        private set
        {
            if (_currentState != value)
            {
                OverworldState previousState = _currentState;
                _currentState = value;
                SetOverworldState(value);
            }
        }
    }

    // List of valid state transitions.
    void InitializeValidTransitions(){
        // Define valid state transitions
        validTransitions[OverworldState.IDLE] = new List<OverworldState> { 
            OverworldState.CONTROLLED, 
            OverworldState.FOLLOW, 
            OverworldState.PATROL, 
            OverworldState.IDLEHOSTILE,
            OverworldState.HOSTILECHASE,
            OverworldState.DEAD
        };
        
        validTransitions[OverworldState.CONTROLLED] = new List<OverworldState> { };
            // There should be no transitions from CONTROLLED to any other state.
        
        validTransitions[OverworldState.FOLLOW] = new List<OverworldState> { 
            OverworldState.IDLE, 
            OverworldState.HOSTILECHASE,
            OverworldState.DEAD
        };
        
        validTransitions[OverworldState.PATROL] = new List<OverworldState> { 
            OverworldState.IDLE, 
            OverworldState.IDLEHOSTILE,
            OverworldState.HOSTILECHASE,
            OverworldState.DEAD
        };
        
        validTransitions[OverworldState.IDLEHOSTILE] = new List<OverworldState> { 
            OverworldState.HOSTILECHASE, 
            OverworldState.IDLE,
            OverworldState.PATROL,
            OverworldState.DEAD 
        };
        
        validTransitions[OverworldState.HOSTILECHASE] = new List<OverworldState> { 
            OverworldState.IDLEHOSTILE, 
            OverworldState.PATROL,
            OverworldState.DEAD 
        };
        
        validTransitions[OverworldState.DEAD] = new List<OverworldState> { };
    }

    void Awake(){
        pos_x = new List<float>(new float[array_size]);
        pos_y = new List<float>(new float[array_size]);
        InitializeValidTransitions();
    }

    void Start(){
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        PatrolIndex = 0;
    }

    // Safe state transition method
    public bool TrySetState(OverworldState newState)
    {
        if (validTransitions[CurrentState].Contains(newState))
        {
            CurrentState = newState;
            return true;
        }
        Debug.LogWarning($"Invalid state transition from {CurrentState} to {newState}");
        return false;
    }

    public void SetOverworldState(OverworldState newState)
    {
        if (TrySetState(newState)){
            // Cleanup previous state
            CleanupState(CurrentState);
            
            // Initialize new state
            switch (newState)
            {   
                case OverworldState.CONTROLLED:
                    CONTROLLED.Controlled();
                    break;
                case OverworldState.FOLLOW:
                    FOLLOW.Follow();
                    break;
                case OverworldState.PATROL:
                    PATROL.Patrol();
                    break;
                case OverworldState.IDLE:
                    IDLE.Idle();
                    break;
                case OverworldState.IDLEHOSTILE:
                    IDLEHOSTILE.IdleHostile();
                    break;
                case OverworldState.HOSTILECHASE:
                    HOSTILECHASE.HostileChase();
                    break;
                case OverworldState.DEAD:
                    Debug.Log("OverworldBehavior SetOverworldState DEAD");
                    isEnemy = false;
                    break;
            }
        }
        else{
            Debug.LogWarning($"Invalid state transition from {CurrentState} to {newState}");
        }
    }

    // Movement will be updated every frame.
    private void Update()
    {
        switch(CurrentState){
            case OverworldState.CONTROLLED:
                CONTROLLED.ControlledUpdate();
                break;
            case OverworldState.PATROL:
                PATROL.PatrolUpdate();
                break;
        }
    }

    private void CleanupState(OverworldState state)
    {
        switch (state)
        {
            case OverworldState.CONTROLLED:
                FOV_Active = false;
                agent.enabled = false;
                isEnemy = false;
                break;
            case OverworldState.FOLLOW:
                FOV_Active = false;
                agent.enabled = false;
                isEnemy = false;
                break;
            case OverworldState.IDLE:
                FOV_Active = false;
                agent.enabled = false;
                isEnemy = false;
                break;
            case OverworldState.IDLEHOSTILE:
                FOV_Active = false;
                agent.enabled = false;
                isEnemy = false;
                break;
            case OverworldState.PATROL:
                FOV_Active = false;
                agent.enabled = false;
                isEnemy = false;
                break;
            case OverworldState.HOSTILECHASE:
                FOV_Active = false;
                agent.enabled = false;
                isEnemy = false;
                break;
            case OverworldState.DEAD:
                FOV_Active = false;
                agent.enabled = false;
                isEnemy = false;
                break;
        }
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
            if (collider.CompareTag("Player") || collider.CompareTag("PartyMember"))
            {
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
    