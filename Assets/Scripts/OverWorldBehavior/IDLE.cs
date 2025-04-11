using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IDLE : MonoBehaviour
{
    public OverworldBehavior OB;    

    public void Idle(){
        OB.isEnemy = false;
        // remove party member tag
        gameObject.tag = "";
    }
}
