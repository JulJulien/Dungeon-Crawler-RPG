using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PATROL : MonoBehaviour
{
    public OverworldBehavior OB;

    public void Patrol(){
        // go to the first position in the Patrol list
        OB.agent.enabled = true;
        OB.FOV_Active = true; 
        if (OB.patrolPoints.Count > 0)
        {
            OB.AI_Target = OB.patrolPoints[OB.PatrolIndex].transform;
            OB.agent.SetDestination(OB.AI_Target.position);
        }
        else{
            Debug.LogWarning("PATROL: List of PatrolPoints is empty. Please assign patrol points in the inspector.");
            OB.FOV_Active = false;
            OB.agent.enabled = false;
            // Instead of changing state, we'll just disable patrol functionality
            return;
        }
    }

    public void PatrolUpdate(){
        if (OB.AI_Target != null && OB.patrolPoints.Count > 0)
        {
            if (Vector3.Distance(transform.position, OB.AI_Target.position) < 0.5f)
            {
                Debug.Log("PATROL: Reached AI_Target. Moving to point " + (OB.PatrolIndex + 1));
                OB.PatrolIndex++;
                if (OB.PatrolIndex >= OB.patrolPoints.Count)
                {
                    OB.PatrolIndex = 0;
                }
                OB.AI_Target = OB.patrolPoints[OB.PatrolIndex].transform;
                OB.agent.SetDestination(OB.AI_Target.position);
            }
        }
        else
        {
            Debug.LogWarning("PATROL: AI_Target is null or patrol points list is empty.");
        }
    }
}
