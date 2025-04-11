using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PATROL : MonoBehaviour
{
    public OverworldBehavior OB;

    public void Patrol(){
        // go to the first position in the Patrol list
        OB.FOV_Active = true; 
        OB.AI_Target = OB.patrolPoints[OB.PatrolIndex].transform;
        OB.agent.SetDestination(OB.AI_Target.position);
    }

    public void PatrolUpdate(){
        if (OB.AI_Target == null){
            Patrol();
        }
        if (Vector3.Distance(transform.position, OB.AI_Target.position) < 0.5f){
            Debug.Log("Position == AI_Target.position");
            OB.PatrolIndex++;
            if (OB.PatrolIndex >= OB.patrolPoints.Count){
                OB.PatrolIndex = 0;
            }
            OB.AI_Target = OB.patrolPoints[OB.PatrolIndex].transform;
            OB.agent.SetDestination(OB.AI_Target.position);
        }
    }
}
