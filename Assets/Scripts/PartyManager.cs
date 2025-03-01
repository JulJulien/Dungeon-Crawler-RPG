using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PartyManager : MonoBehaviour
{
    public static PartyManager Instance;
    public List<NPC> PartyMemberList;
    [SerializeField]public int PartySize;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        DontDestroyOnLoad(this.gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Clean up any duplicate party members
        HashSet<string> processedNames = new HashSet<string>();
        List<NPC> uniqueMembers = new List<NPC>();

        for (int i = 0; i < PartyMemberList.Count; i++)
        {
            NPC member = PartyMemberList[i];
            if (!processedNames.Contains(member.Name))
            {
                processedNames.Add(member.Name);
                uniqueMembers.Add(member);
                DontDestroyOnLoad(member.gameObject); // Keep the party member across scenes
            }
            else
            {
                // If we find a duplicate, destroy it
                Destroy(member.gameObject);
            }
        }

        PartyMemberList = uniqueMembers;
        UpdatePartyCount();
    }

    public void UpdatePartyCount()
    {
        PartySize = PartyMemberList.Count;
    }

    public void AddSpecificPartyMember(NPC partyMemberParameter)
    {
        if (!PartyMemberList.Contains(partyMemberParameter))
        {
            // Add the party member first to the list, and then use its index in the list
            PartyMemberList.Add(partyMemberParameter);
            
            // Make sure the party member persists between scenes
            DontDestroyOnLoad(partyMemberParameter.gameObject);
            
            // Assign the index based on the actual position in the list
            partyMemberParameter.PartyMemberIndex = PartyMemberList.Count - 1;
            
            UpdatePartyCount();
            UpdateGameFlagsForNewMember(partyMemberParameter.Name);

            Debug.Log($"{partyMemberParameter.Name} joined the party!");

            // Start following behavior
            OverworldBehavior followBehavior = partyMemberParameter.GetComponent<OverworldBehavior>();
            if (followBehavior != null)
            {
                followBehavior.currentState = OverworldState.FOLLOW;
                followBehavior.SetOverworldState(OverworldState.FOLLOW);
                Debug.Log($"{partyMemberParameter.Name} is now following the leader.");
            }
        }
        else
        {
            Debug.LogWarning(partyMemberParameter.name + " is already in the party.");
        }
    }

    private void UpdateGameFlagsForNewMember(string memberName)
    {
        switch (memberName)
        {
            case "Hunter":
            GameFlags.Instance.SetFlag("hunterJoined", true);
            break;
            case "Needles":
            GameFlags.Instance.SetFlag("needlesResolved", true);
            break;
            // Add more cases as needed
        }
    }

    public void PartyDescription()
    {
        Debug.Log("Party Size: " + PartySize);
        for (int i = 0; i < PartySize; i++)
        {
             // Display the party member's name and its assigned index
            Debug.Log("Party Member: " + PartyMemberList[i].name 
                        + " Index: " + PartyMemberList[i].PartyMemberIndex);       
        }
    }

    /* public void DeactivePartyMemberObjects(){
        foreach (NPC NPC in PartyMemberList)
        {
            NPC.gameObject.SetActive(false);
        }
    }
    */
}

