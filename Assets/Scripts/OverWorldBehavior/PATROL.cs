using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PATROL : MonoBehaviour
{
    public OverworldBehavior OB;

    public void Awake()
    {
        OB = GetComponent<OverworldBehavior>();
    }
    
    public void Patrol(){
        // go to the first position in the Patrol list
        OB.isEnemy = false;
        OB.agent.enabled = true;
        OB.agent.speed = OB.agentPatrolSpeed;
        OB.FOV_Active = true; 
        if (OB.patrolPoints.Count > 0)
        {
            OB.AI_Target = OB.patrolPoints[OB.PatrolIndex].transform;
            OB.agent.SetDestination(OB.AI_Target.position);
        }
        else{
            Debug.LogWarning("PATROL:" + OB.gameObject.name + " list of PatrolPoints is empty. Please assign patrol points in the inspector.");
            OB.FOV_Active = false;
            OB.agent.enabled = false;
            // Instead of changing state, we'll just disable patrol functionality
            return;
        }
    }

    public void PatrolUpdate(){
        if (OB.AI_Target != null && OB.patrolPoints.Count > 0 && OB.patrolPoints[OB.PatrolIndex] != null)
        {
            // Move to the next point in the patrol list
            if (Vector3.Distance(transform.position, OB.AI_Target.position) < 0.5f)
            {
                Debug.Log("PATROL:" + OB.gameObject.name + " Reached AI_Target");
                
                // Increment patrol index
                OB.PatrolIndex++;
                
                // If we've reached the end of the list, reset to the beginning
                if (OB.PatrolIndex >= OB.patrolPoints.Count)
                {
                    OB.PatrolIndex = 0;
                    Debug.Log("PATROL:" + OB.gameObject.name + " Reset to first point in patrol list.");
                }
                else
                {
                    Debug.Log("PATROL:" + OB.gameObject.name + " Moving to point " + (OB.PatrolIndex + 1));
                }

                // Set next patrol point
                OB.AI_Target = OB.patrolPoints[OB.PatrolIndex].transform;
                OB.agent.SetDestination(OB.AI_Target.position);
            }
        }
        else
        {
            Debug.LogWarning("PATROL:" + OB.gameObject.name + " AI_Target is null or patrol points list is empty.");
        }
    }
}
