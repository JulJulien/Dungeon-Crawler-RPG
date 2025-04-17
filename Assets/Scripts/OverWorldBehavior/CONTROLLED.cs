using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CONTROLLED : MonoBehaviour
{
    public OverworldBehavior OB;

    public void Awake()
    {
        OB = GetComponent<OverworldBehavior>();
    }

    public void ControlledUpdate()
    {
        OB.agent.enabled = false;
        OB.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;

        // Main Camera follows the NPC
        Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y, -10);

        OB.deltaX = transform.position.x - OB.previousX;
        OB.deltaY = transform.position.y - OB.previousY;

        // Then check if the object has moved
        if (OB.deltaX != 0 || OB.deltaY != 0) {
            // Shift the trail array
            for (var i = OB.array_size - 1; i > 0; i--) {
                OB.pos_x[i] = OB.pos_x[i - 1];
                OB.pos_y[i] = OB.pos_y[i - 1];
            }
            OB.pos_x[0] = transform.position.x;
            OB.pos_y[0] = transform.position.y;

            // Update previous positions to the current ones
            OB.previousX = transform.position.x;
            OB.previousY = transform.position.y;
        }
        // Update the position of all followers
        foreach(NPC Follower in PartyManager.Instance.PartyMemberList){
            if(Follower == PartyManager.Instance.PartyMemberList[0])continue;
            else{
                   // Get the target position of the follower
                float xTarget = OB.PartyLeader.GetComponent<OverworldBehavior>().pos_x[Follower.GetComponent<NPC>().PartyMemberIndex * 20];
                float yTarget = OB.PartyLeader.GetComponent<OverworldBehavior>().pos_y[Follower.GetComponent<NPC>().PartyMemberIndex * 20];

                // Move the follower to the target position
                Follower.transform.position = new Vector3(xTarget, yTarget, transform.position.z);
            }
        }
    }

    public void Controlled(){
        OB.isEnemy = false;
        gameObject.tag = "Player"; 
       
        // Set the Position Array values to the current position of the NPC.
        for (var i = OB.array_size - 1; i > 0; i--){
            OB.pos_x[i] = transform.position.x;
            OB.pos_y[i] = transform.position.y;
        }
        OB.PartyLeader = PartyManager.Instance.PartyMemberList[0].gameObject;
    }
}
