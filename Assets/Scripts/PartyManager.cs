using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PartyManager : MonoBehaviour
{
    public static PartyManager PartyManagerReference;
    public List<NPC> PartyMemberList;
    [SerializeField]public int PartySize;

    void Awake(){DontDestroyOnLoad(this.gameObject);}

    public void UpdatePartyCount()
    {
        PartySize = PartyMemberList.Count;
    }

    public void AddSpecificPartyMember(NPC PartyMemberParameter){
        if (!PartyMemberList.Contains(PartyMemberParameter))
        {
            // Add the party member first to the list, and then use its index in the list
            PartyMemberList.Add(PartyMemberParameter);
            
            // Assign the index based on the actual position in the list (use Count - 1)
            PartyMemberParameter.PartyMemberIndex = PartyMemberList.Count - 1;
            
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
            Debug.Log("Party Member: " + PartyMemberList[i].name + " Index: " + PartyMemberList[i].PartyMemberIndex);       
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

