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
    // An NPC will only enter combat if there is an EnemyPrefab attatched in the Enemy.cs file. 
    // and if the NPC's isEnemy checkbox is set to true in the inspector.
    public GameObject PartyLeader;
    public int record;
    public int moveSpeed;
    [ReadOnly]public bool isEnemy;
    public OverworldState currentState;
    [ReadOnly] public static string LastSceneName;
    [SerializeField] Transform AI_Target;
    NavMeshAgent agent;
    public List<GameObject> patrolPoints = new List<GameObject>();
    public int PatrolIndex;
    int array_size = 80; // amount of positions to record
    public List<float> pos_x;
    public List<float> pos_y;
    private float previousX;
    private float previousY;
    float deltaX;
    float deltaY;

    void Awake(){
        pos_x = new List<float>(new float[array_size]);
        pos_y = new List<float>(new float[array_size]);
    }

    void Start(){
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        PatrolIndex = 0;
    }

    // When Player or PartyMember collides with an Enemy, the Enemy will enter combat.
    private void OnTriggerEnter2D(Collider2D collider){
        // Check if the Enemy collided with the Player or a PartyMember
        Debug.Log("OverworldBehavior OnTriggerEnter2D isInCombat: ");
        if (isEnemy)
        {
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

    // This switch statement will set the current state of the NPC. And the Update function will handle the movement.
    public void SetOverworldState(OverworldState currentState){
        switch (currentState)
        {   
            case OverworldState.CONTROLLED:
                Controlled();
                break;
            case OverworldState.FOLLOW:
                Follow();
                break;
            case OverworldState.PATROL:
                Patrol();
                break;
            case OverworldState.IDLE:
                isEnemy = false;
                break;
            case OverworldState.IDLEHOSTILE:
                IdleHostileUpdate();
                break;
            case OverworldState.HOSTILECHASE:
                isEnemy = true;
                break;
            case OverworldState.DEAD:
                Debug.Log("OverworldBehavior SetOverworldState DEAD");
                isEnemy = false;
                break;
        }  
    }
    // Movement will be updated every frame.
    private void Update()
    {
        // Update the camera position to follow the object while keeping Z at -10
        switch(currentState){
            case OverworldState.CONTROLLED:
                ControlledUpdate();
                break;
            case OverworldState.PATROL:
                PatrolUpdate();
                break;
            case OverworldState.IDLEHOSTILE:
                IdleHostileUpdate();
                break;
            case OverworldState.HOSTILECHASE:
                ChaseUpdate();
                break;
        }
    }
    public void ControlledUpdate()
    {
        agent.enabled = false;
        this.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;

        // Main Camera follows the NPC
        Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y, -10);

        deltaX = transform.position.x - previousX;
        deltaY = transform.position.y - previousY;

        // Then check if the object has moved
        if (deltaX != 0 || deltaY != 0) {
            // Shift the trail array
            for (var i = array_size - 1; i > 0; i--) {
                pos_x[i] = pos_x[i - 1];
                pos_y[i] = pos_y[i - 1];
            }
            pos_x[0] = transform.position.x;
            pos_y[0] = transform.position.y;

            // Update previous positions to the current ones
            previousX = transform.position.x;
            previousY = transform.position.y;
        }
        // Update the position of all followers
        foreach(NPC Follower in PartyManager.Instance.PartyMemberList){
            if(Follower == PartyManager.Instance.PartyMemberList[0])continue;
            else{
                   // Get the target position of the follower
                float xTarget = PartyLeader.GetComponent<OverworldBehavior>().pos_x[Follower.GetComponent<NPC>().PartyMemberIndex * 10];
                float yTarget = PartyLeader.GetComponent<OverworldBehavior>().pos_y[Follower.GetComponent<NPC>().PartyMemberIndex * 10];

                // Move the follower to the target position
                Follower.transform.position = new Vector3(xTarget, yTarget, transform.position.z);
            }
        }
    }

    public void Controlled(){
        isEnemy = false;
        gameObject.tag = "Player"; 
       
        // Set the Position Array values to the current position of the NPC.
        for (var i = array_size - 1; i > 0; i--){
            pos_x[i] = transform.position.x;
            pos_y[i] = transform.position.y;
        }
        PartyLeader = PartyManager.Instance.PartyMemberList[0].gameObject;
    }
    public void Follow(){
        isEnemy = false;
        this.GetComponent<Rigidbody2D>().simulated = false;
        GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Extrapolate;
        gameObject.tag = "PartyMember";
    }

    public void Idle(){
        isEnemy = false;
        // remove party member tag
        gameObject.tag = "";
    }
    public void IdleHostileUpdate(){
        this.GetComponent<BoxCollider2D>().isTrigger = true;
        isEnemy = true;
        gameObject.tag = "Enemy";
    }
    public void ChaseUpdate(){
        isEnemy = true;
        this.GetComponent<BoxCollider2D>().isTrigger = true;
        if (PlayerController.Instance.playerCharacter != null){
            AI_Target = PlayerController.Instance.playerCharacter.transform;
        };
        agent.SetDestination(AI_Target.position);
    }

    public void Patrol(){
        // go to the first position in the Patrol list
        AI_Target = patrolPoints[PatrolIndex].transform;
        agent.SetDestination(AI_Target.position);
    }

    public void PatrolUpdate(){
        if (AI_Target == null){
            Patrol();
        }
        if (Vector3.Distance(transform.position, AI_Target.position) < 0.5f){
            Debug.Log("Position == AI_Target.position");
            PatrolIndex++;
            if (PatrolIndex >= patrolPoints.Count){
                PatrolIndex = 0;
            }
            AI_Target = patrolPoints[PatrolIndex].transform;
            agent.SetDestination(AI_Target.position);
        }
    }

}
    