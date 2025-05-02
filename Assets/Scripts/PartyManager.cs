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

    public void RemovePartyMember(NPC partyMemberToRemove)
    {
        if (!PartyMemberList.Contains(partyMemberToRemove))
        {
            Debug.LogWarning($"{partyMemberToRemove.Name} is not in the party!");
            return;
        }

        // Get the index of the member to remove
        int removedIndex = partyMemberToRemove.PartyMemberIndex;
        
        // Remove the party member from the list
        PartyMemberList.Remove(partyMemberToRemove);
        
        // Update indices for remaining members
        for (int i = removedIndex; i < PartyMemberList.Count; i++)
        {
            PartyMemberList[i].PartyMemberIndex = i;
            Debug.Log($"Updated {PartyMemberList[i].Name}'s index to {i}");
        }

        // Update party size
        UpdatePartyCount();
        
        Debug.Log($"Removed {partyMemberToRemove.Name} from the party. New party size: {PartySize}");
    }

}

