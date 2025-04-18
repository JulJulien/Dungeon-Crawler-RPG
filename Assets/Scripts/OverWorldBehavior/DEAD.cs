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
    }

}
