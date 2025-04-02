using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class BattleSystem_APPLYEFFECTS: MonoBehaviour
{
    public BattleSystem BattleSystemReference;

    public IEnumerator ApplyEffectsSequence(AttackSO attack, List<EnemyComponent> targets)
    {
        Debug.Log("Entering ApplyEffectsSequence");
        foreach (var target in targets)
        {
            // Apply damage
            float totalDamage = CalculateDamage(attack);
            target.CurrentHealth -= totalDamage;
            Debug.Log($"Applied {totalDamage} damage to {target.Name}");

            // Show damage animation
            yield return new WaitForSeconds(0.5f);
            if (target.CurrentHealth <= 0)
            {
                target.FadeOutEffect();
                yield return new WaitForSeconds(1.0f);
                DeactivateEnemyComponents();
            }
            else
            {
                target.TakeDamageEffect();
                yield return new WaitForSeconds(1.0f);
            }

            // Apply status effects if any
            if (attack.statusEffects != null && attack.statusEffects.Count > 0)
            {
                foreach (var effect in attack.statusEffects)
                {
                    if (Random.value <= attack.effectChance)
                    {
                        target.ApplyStatusEffect(effect);
                        BattleSystemReference.combatUI.DescriptionText.text = $"{target.Name} was affected by {effect.name}!";
                        yield return new WaitForSeconds(0.5f);
                    }
                }
            }
        }

        // Check victory conditions
        if (CheckVictoryConditions())
        {
            yield break; // Exit if battle is over
        }


        // Move to next turn
        BattleSystemReference.currentTurnIndex = (BattleSystemReference.currentTurnIndex + 1) % BattleSystemReference.TurnOrderList.Count;
        BattleSystemReference.SetState(BattleState.READTURNLIST);
    }

    public void DeactivateEnemyComponents()
    {
        bool anyDeactivated = false;
        foreach (var component in BattleSystemReference.EnemyComponentManager.AllComponents.ToList()) // Create a copy to avoid modification during iteration
        {
            if (component.CurrentHealth <= 0 && component.gameObject.activeSelf)
            {
                Debug.Log($"Deactivating defeated component: {component.Name}");
                component.gameObject.SetActive(false);
                anyDeactivated = true;
            }
        }

        // Only update active components if we actually deactivated something
        if (anyDeactivated)
        {
            BattleSystemReference.EnemyComponentManager.UpdateActiveComponents();
            Debug.Log($"Remaining active components: {BattleSystemReference.EnemyComponentManager.ActiveComponents.Count}");
        }
    }

     public bool IsEnemyCriticalComponentDefeated()
    {
        foreach (var component in BattleSystemReference.EnemyComponentManager.AllComponents)
        {
            if ((component.isHead || component.isCore) && component.CurrentHealth <= 0)
            {
                return true;
            }
        }
        return false;
    }
    public bool CheckVictoryConditions()
    {
        // Check if all enemies are defeated
        bool allEnemiesDefeated = BattleSystemReference.EnemyComponentManager.ActiveComponents.Count == 0 || 
                                 BattleSystemReference.EnemyComponentManager.ActiveComponents.All(e => e.CurrentHealth <= 0);

        // Check if all party members are defeated
        bool allPartyDefeated = BattleSystemReference.PartyMemberList.All(p => p.Health <= 0);

        if(IsEnemyCriticalComponentDefeated()){
            BattleSystemReference.SetState(BattleState.WON);
        }
        if (allEnemiesDefeated)
        {
            BattleSystemReference.SetState(BattleState.WON);
            return true;
        }
        else if (allPartyDefeated)
        {
            BattleSystemReference.SetState(BattleState.LOST);
            return true;
        }

        return false;
    }

    private float CalculateDamage(AttackSO attack)
    {
        // Base damage calculation with random variation
        float damageVariation = Random.Range(-attack.additionalDamage, attack.additionalDamage);
        return attack.baseDamage + damageVariation;
    }
}
