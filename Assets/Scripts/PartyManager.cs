using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PartyManager : MonoBehaviour
{
    public static PartyManager PartyManagerReference;
    public List<PartyMember> InPartyMembers;
    [SerializeField]public int PartySize;
    public List<PartyMember> AllPartyMembers;
    [ReadOnly] public int AvailablePartyIndex;
    void Awake(){DontDestroyOnLoad(this.gameObject);}

    public void UpdatePartyCount()
    {
        PartySize = InPartyMembers.Count;
    }

    public void AddSpecificPartyMember(PartyMember PartyMemberParameter){
        if (!InPartyMembers.Contains(PartyMemberParameter))
        {
            // Add the party member first to the list, and then use its index in the list
            InPartyMembers.Add(PartyMemberParameter);
            
            // Assign the index based on the actual position in the list (use Count - 1)
            PartyMemberParameter.PartyMemberIndex = InPartyMembers.Count - 1;
            
            // Update the party count
            UpdatePartyCount();
        }
        else
        {
            Debug.LogWarning(PartyMemberParameter.name + " is already in the party.");
        }
    }

    public void PartyDescription(){
        Debug.Log("Party Size: " + PartySize);

        for (int i = 0; i < PartySize; i++)
        {
             // Display the party member's name and its assigned index
            Debug.Log("Party Member: " + InPartyMembers[i].name + " Index: " + InPartyMembers[i].PartyMemberIndex);       
        }
    }

    public void DeactivePartyMemberObjects(){
        foreach (PartyMember PartyMember in InPartyMembers)
        {
            PartyMember.gameObject.SetActive(false);
        }
    }
}

