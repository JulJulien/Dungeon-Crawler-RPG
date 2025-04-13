using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DEAD : MonoBehaviour
{
    public OverworldBehavior overworldBehavior;

    public void Dead(){
        overworldBehavior.agent.enabled = false;
        overworldBehavior.FOV_Active = false;
        overworldBehavior.AI_Target = null;
    }

}
