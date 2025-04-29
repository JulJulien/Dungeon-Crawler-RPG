using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleSystem_PARTYTURN: MonoBehaviour
{
    /*
    All PARTYTURN does is set the UI for the party member whose turn it is.
    From there, the player will select an action and the buttons will set the next state.
    The Attack Button sets the PMATTACK state, and the Talk Button sets the TALK state.
    See AttackButton.cs for more details.
    */
    public BattleSystem BattleSystemReference;
    public void SetPartyMemberUI()  
    {
        Debug.Log("PartyTurn: " + BattleSystemReference.currentPartyMemebrsTurn);

        BattleSystemReference.combatUI.DontShowPartyMemberButtons();

        BattleSystemReference.SelectedPartyMember_Name.text = BattleSystemReference.currentPartyMemebrsTurn.Name;
        BattleSystemReference.SelectedPartyMember_Image.sprite = BattleSystemReference.currentPartyMemebrsTurn.currentSpritePortait;
        BattleSystemReference.SelectedPartyMebmber_HealthBarSlider.maxValue = BattleSystemReference.currentPartyMemebrsTurn.MaxHealth;
        BattleSystemReference.SelectedPartyMebmber_HealthBarSlider.value = BattleSystemReference.currentPartyMemebrsTurn.Health;
        
        int attackCount = Mathf.Min(BattleSystemReference.combatUI.attackButtons.Length, BattleSystemReference.currentPartyMemebrsTurn.AvailableAttacks.Count); 

        // Assign PartyMembers Attack SOs to the Attack Buttons
        for (int i = 0; i < attackCount; i++)
        {
            if (BattleSystemReference.currentPartyMemebrsTurn.AvailableAttacks[i] == null)
            {
                Debug.Log("Attack is null");
                BattleSystemReference.combatUI.attackButtons[i].GetComponentInChildren<Text>().text = "";
            }
            else
            {
                BattleSystemReference.combatUI.attackButtons[i].GetComponent<AttackButton>().attack = BattleSystemReference.currentPartyMemebrsTurn.AvailableAttacks[i];
                BattleSystemReference.combatUI.attackButtons[i].GetComponent<AttackButton>().SetAttackButtonUI(BattleSystemReference.currentPartyMemebrsTurn.AvailableAttacks[i]);
                Debug.Log("AttackButtonUI: attack = " + BattleSystemReference.combatUI.attackButtons[i].GetComponent<AttackButton>().attack);
            }
        }

        // Clear any remaining buttons that are not assigned an attack
        for (int i = attackCount; i < BattleSystemReference.combatUI.attackButtons.Length; i++)
        {
            BattleSystemReference.combatUI.attackButtons[i].GetComponent<AttackButton>().attack = null; // Optional: prevent outdated attacks
            BattleSystemReference.combatUI.attackButtons[i].GetComponent<AttackButton>().SetAttackButtonUI(null);
        }

        BattleSystemReference.combatUI.Panel_PartyMemberChoices.SetActive(true);
        BattleSystemReference.combatUI.Panel_PartySelect.SetActive(false);
        BattleSystemReference.combatUI.Panel_AttackSelect.SetActive(false);
        
        // Remove the turn index increment from here - it should only happen after an action is taken
    }
}
