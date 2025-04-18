using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IDLEHOSTILE : MonoBehaviour
{
    public OverworldBehavior OB;

    public void Awake()
    {
        OB = GetComponent<OverworldBehavior>();
    }
    
    public void IdleHostile(){
        OB.GetComponent<BoxCollider2D>().isTrigger = true;
        OB.isEnemy = true;
        gameObject.tag = "Enemy";
    }
}
