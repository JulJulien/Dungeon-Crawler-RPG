using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

// IDLE will be the default state for all NPCs. As long as it is first in this list of Enums. 
public enum OverworldState { IDLE, CONTROLLED, FOLLOW, HOSTILECHASE, DEAD}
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
    int array_size = 40; // amount of positions to record
    public List<float> pos_x;
    public List<float> pos_y;
    private float previousX;
    private float previousY;
    float deltaX;
    float deltaY;

    void Awake()
    {
        pos_x = new List<float>(new float[array_size]);
        pos_y = new List<float>(new float[array_size]);
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

    }

    // Update is called once per frame
    // When Player or PartyMember collides with an Enemy, the Enemy will enter combat.
    private void OnTriggerEnter2D(Collider2D collider)
    {
        // Check if the Enemy collided with the Player or a PartyMember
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
                    SceneManager.LoadScene("CombatUI");
                }
                else
                {
                    Debug.LogWarning("Missing Enemy Prefab");
                }
            }
        }
    }



    // This switch statement will set the current state of the NPC. And the Update function will handle the movement.
    public void SetOverworldState(OverworldState currentState){
        switch (currentState)
        {
            case OverworldState.CONTROLLED:
                isEnemy = false;
                gameObject.tag = "Player";      // This will trigger the OnTriggerEnter2D method for combat.
                for (var i = array_size - 1; i > 0; i--){
                    Debug.Log("OverworldBehavior SetOverworldState pos_x[" + i + "] = " + transform.position.x);
                    pos_x[i] = transform.position.x;
                    pos_y[i] = transform.position.y;
                }
                PartyLeader = PartyManager.Instance.PartyMemberList[0].gameObject;
                break;
            case OverworldState.FOLLOW:
                isEnemy = false;
                this.GetComponent<Rigidbody2D>().simulated = false;
                record = PartyManager.Instance.PartyMemberList.IndexOf(GetComponent<NPC>())*10;
                gameObject.tag = "PartyMember";
                break;
            case OverworldState.IDLE:
                isEnemy = false;
                break;
            case OverworldState.HOSTILECHASE:
                isEnemy = true;
                break;
            case OverworldState.DEAD:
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
                Controlled();
                break;
            case OverworldState.FOLLOW:
                Follow();
                break;
            case OverworldState.IDLE:
                Idle();
                break;
            case OverworldState.HOSTILECHASE:
                Chase();
                break;
        }
    }

    public void Controlled()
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

    }


    public void Follow()
    {
        GameObject PartyLeader = PartyManager.Instance.PartyMemberList[0].gameObject;
        
        float xTarget = PartyLeader.GetComponent<OverworldBehavior>().pos_x[record];
        float yTarget = PartyLeader.GetComponent<OverworldBehavior>().pos_y[record];

        // if the target position is occupied by another NPC in the PartyList, then move to the next position in the trail array.   
        foreach(NPC i in PartyManager.Instance.PartyMemberList){
            if (i.gameObject.transform.position == new Vector3(xTarget, yTarget, transform.position.z)){
                xTarget = PartyLeader.GetComponent<OverworldBehavior>().pos_x[record+1];
                yTarget = PartyLeader.GetComponent<OverworldBehavior>().pos_y[record+1];
                transform.position = new Vector3(xTarget, yTarget, transform.position.z);
            }
            // if the target position is not occupied, then move to the target position
            else transform.position = new Vector3(xTarget, yTarget, transform.position.z);
        }
        
    }

    public void Idle(){
    }
    public void Chase(){
        isEnemy = true;
        if (PlayerController.Instance.playerCharacter != null){
            AI_Target = PlayerController.Instance.playerCharacter.transform;
        };
        agent.SetDestination(AI_Target.position);
    }

}
    