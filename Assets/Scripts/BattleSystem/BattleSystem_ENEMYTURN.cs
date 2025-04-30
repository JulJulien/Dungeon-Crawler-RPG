using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
public class BattleSystem_ENEMYTURN: MonoBehaviour
{
    public BattleSystem BattleSystemReference;
    /*
    ENEMYTURN selects a random PartyMember as the target and a random attack from the current enemy component.
    It then applies damage to the target and checks if all party members are defeated.
    */
    private NPC SelectPartyMemberTarget()
    {
        // Filter party members with health > 0
        var validTargets = BattleSystemReference.PartyMemberList.FindAll(member => member.Health > 0);
        
        if (validTargets.Count == 0)
        {
            Debug.LogError("No valid targets found - all party members are defeated!");
            return null;
        }

        // Select random valid target
        int randomIndex = Random.Range(0, validTargets.Count);
        return validTargets[randomIndex];
    }
    public AttackSO GetComponentAttack(EnemyComponent component){
        // Select random attack from component's attack list
        int randomIndex = Random.Range(0, component.AttackList_SO.Count);
        return component.AttackList_SO[randomIndex];
    }   
    private IEnumerator DamagePartyMember(NPC target, AttackSO attack)
    {
        target.Health -= attack.baseDamage;

        // get the party member button that corresponds to the target and decrease thier healthbar
        foreach (var button in BattleSystemReference.combatUI.partyMemberButtons)
        {
            if (button.GetComponent<PartyMemberButton>().NPC_PartyMemberStored == target.gameObject)
            {
                button.GetComponentInChildren<Slider>().value = target.Health;
                break;
            }
        }
        
        // Wait for both animations to complete
        yield return StartCoroutine(BattleSystemReference.combatUI.ShakeAndFlickerPartyMemberButton(target, attack.baseDamage));

        // If the party member's health reaches 0, set them to DEAD state
        if (target.Health <= 0)
        {
            var overworldBehavior = target.GetComponent<OverworldBehavior>();
            if (overworldBehavior != null)
            {
                overworldBehavior.currentState = OverworldState.DEAD;
                overworldBehavior.SetOverworldState(OverworldState.DEAD);
                Debug.Log($"Set {target.Name} state to DEAD due to battle defeat");
            }
        }

        // Only increment turn index after the entire sequence is complete
        BattleSystemReference.currentTurnIndex = (BattleSystemReference.currentTurnIndex + 1) % BattleSystemReference.TurnOrderList.Count;
        BattleSystemReference.SetState(BattleState.READTURNLIST);
    }
    public void EnemyComponentAttack()
    {
        Debug.Log("EnemyComponentAttack");
        Debug.Log($"EnemyComponentAttack - Current Index: {BattleSystemReference.currentTurnIndex}");
        
        var currentEntity = BattleSystemReference.TurnOrderList[BattleSystemReference.currentTurnIndex];
        if (currentEntity is EnemyComponent enemyComponent) {
            EnemyComponent currentEnemyComponentTurn = enemyComponent;
            Debug.Log($"Set current enemy component to {currentEnemyComponentTurn.Name}");
            
            // Verify the enemy is still alive
            if (currentEnemyComponentTurn.CurrentHealth <= 0)
            {
                Debug.Log($"Enemy {currentEnemyComponentTurn.Name} is defeated, skipping turn");
                BattleSystemReference.currentTurnIndex = (BattleSystemReference.currentTurnIndex + 1) % BattleSystemReference.TurnOrderList.Count;
                BattleSystemReference.SetState(BattleState.READTURNLIST);
                return;
            }

            // Start the attack sequence
            StartCoroutine(EnemyAttackSequence());
        }
    }

    private IEnumerator EnemyAttackSequence()
    {
        // Wait 2 seconds before flashing
        yield return new WaitForSeconds(2f);

        // Flash the component for 1 second
        BattleSystemReference.currentEnemyComponentTurn.StartFlashEffect();
        yield return new WaitForSeconds(1f);

        // Now execute the attack
        NPC target = SelectPartyMemberTarget();
        AttackSO attack = GetComponentAttack(BattleSystemReference.currentEnemyComponentTurn);
        Debug.Log($"Enemy {BattleSystemReference.currentEnemyComponentTurn.Name} attacking. Selected target: {target?.name}, selected attack: {attack?.attackName}");

        // Wait 1 more seconds before attacking
        yield return new WaitForSeconds(1f);

        StartCoroutine(DamagePartyMember(target, attack));
        Not_SelectableEnemyComponents();
        
        // Check if all party members are defeated
        if (BattleSystemReference.PartyMemberList.All(member => member.Health <= 0))
        {
            BattleSystemReference.combatUI.DescriptionText.text = "All party members defeated.";
            Debug.Log("All party members defeated.");
            BattleSystemReference.SetState(BattleState.LOST);
            yield break;
        }
        BattleSystemReference.currentEnemyComponentTurn.ResetComponentNameText();
    }

    public void Not_SelectableEnemyComponents(){
        // for each bodypart in EnemyComponet make its button not pressable.
        foreach (var enemyComponent in BattleSystemReference.EnemyComponentManager.AllComponents){
            enemyComponent.canHover = false;
            enemyComponent.GetComponent<Button>().interactable = false;
        };

    }
}
