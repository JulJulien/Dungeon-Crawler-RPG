using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cheats : MonoBehaviour
{
    // Start is called before the first frame update
        public NPC Girl;
        public NPC Hunter;
        public NPC Clown;
        public NPC Man;
    void Update()
    {
        PartyManager partyManager = FindObjectOfType<PartyManager>();
        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            partyManager.AddSpecificPartyMember(Girl);
            partyManager.AddSpecificPartyMember(Hunter);
            partyManager.AddSpecificPartyMember(Clown);
            partyManager.AddSpecificPartyMember(Man);
            Debug.Log("All party members added");
        }


        
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            partyManager.AddSpecificPartyMember(Girl);
            Debug.Log("Girl added to party");
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            partyManager.AddSpecificPartyMember(Hunter);     
            Debug.Log("Hunter added to party");  
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            partyManager.AddSpecificPartyMember(Man);     
            Debug.Log("Man added to party");  
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            partyManager.AddSpecificPartyMember(Clown);
            Debug.Log("Clown added to party");
        }

    }   
}


