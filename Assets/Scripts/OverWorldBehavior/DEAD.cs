using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DEAD : MonoBehaviour
{
    public OverworldBehavior OB;

    public void Awake()
    {
        OB = GetComponent<OverworldBehavior>();
    }

    public void Dead(){
        OB.agent.enabled = false;
        OB.FOV_Active = false;
        OB.AI_Target = null;

        // If this NPC is a party member, remove them from the party
        if (OB.NPC != null && PartyManager.Instance.PartyMemberList.Contains(OB.NPC))
        {
            PartyManager.Instance.RemovePartyMember(OB.NPC);
            Debug.Log($"Removed {OB.NPC.Name} from party due to death");
        }
    }
}
