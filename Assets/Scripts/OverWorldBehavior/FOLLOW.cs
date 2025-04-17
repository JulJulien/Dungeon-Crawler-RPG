using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FOLLOW : MonoBehaviour
{
    public OverworldBehavior OB;
    
    public void Awake()
    {
        OB = GetComponent<OverworldBehavior>();
    }

    public void Follow(){
        OB.isEnemy = false;
        this.GetComponent<Rigidbody2D>().simulated = false;
        GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Extrapolate;
        gameObject.tag = "PartyMember";
    }
}
