using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IDLE : MonoBehaviour
{
    public OverworldBehavior OB;    

    public void Awake()
    {
        OB = GetComponent<OverworldBehavior>();
    }

    public void Idle(){
        OB.isEnemy = false;
        OB.NPC.canTalk = true;
    }
}
