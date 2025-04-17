using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleSystem_DIALOGUE: MonoBehaviour
{
    public BattleSystem BattleSystemReference;

    public void Talk()
    {
        Debug.Log("Talk called");
        // Debug.Log("Dialogue Button pressed");
        BattleSystemReference.combatUI.Panel_PartyMemberChoices.SetActive(false);
        BattleSystemReference.combatUI.Panel_OtherSelect.SetActive(false);

        // Make sure we have a reference to the enemy's NPC component
        //_currentNPC = EnemyReference.GetComponent<NPC>();
        if (BattleSystemReference._currentNPC == null)
        {
            Debug.LogError("No NPC component found on enemy!");
            return;
        }
        Debug.Log("Talk called 2");
        BattleSystemReference.SetState(BattleState.DIALOGUE);
    }
}
