using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HOSTILECHASE : MonoBehaviour
{
    public OverworldBehavior OB;

    public void HostileChase(){
        OB.agent.enabled = true;
        OB.isEnemy = true;
        OB.GetComponent<BoxCollider2D>().isTrigger = true;
        
        if (PlayerController.Instance.playerCharacter != null)
        {
            OB.AI_Target = PlayerController.Instance.playerCharacter.transform;
            OB.agent.SetDestination(OB.AI_Target.position);
            Debug.Log("NPC:" + this.gameObject.name + " is Hostile and chasing the player");
        }
        else
        {
            Debug.LogWarning("NPC:" + this.gameObject.name + " is Hostile but has no player character to chase");
        }
    }
}
