using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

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
            
            // Assign the index based on the actual position in the list (use Count - 1)
            partyMemberParameter.PartyMemberIndex = PartyMemberList.Count - 1;
            
            // Update the party count
            UpdatePartyCount();

            // Update relevant flags based on who joined
            UpdateGameFlagsForNewMember(partyMemberParameter.Name);

            Debug.Log($"{partyMemberParameter.Name} joined the party!");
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

