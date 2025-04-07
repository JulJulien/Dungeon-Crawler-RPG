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
            float totalDamage = CalculateDamage(attack, target);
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
        }

        // Clear the AttackTargets list
        BattleSystem.AttackTargets.Clear();
        BattleSystem.AttackTargetCount = 0;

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
                Debug.Log("Component Name: " + component.Name + " Component Health: " + component.CurrentHealth);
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
    private float CalculateDamage(AttackSO attack, EnemyComponent target)
    {
        // Base damage calculation with random variation
        float bonusDamage = Random.Range(-attack.additionalDamage, attack.additionalDamage);
        Debug.Log($"Attack Type: {attack.damageType?.typeName}, Target Type: {target.Type?.typeName}");
        float typeDamageBonus = DamageTypeMultiplier(attack.damageType, target.Type);
        float damage = (attack.baseDamage + bonusDamage) * typeDamageBonus;
        Debug.Log($"damage: {damage} bonusDamage: {bonusDamage} attack.baseDamage: {attack.baseDamage} attack.additionalDamage: {attack.additionalDamage} typeDamageBonus: {typeDamageBonus}");
        return damage;
    }
    private float DamageTypeMultiplier(DamageTypeSO damageType, DamageTypeSO targetType){
        switch(damageType.typeName) {
            case "Physical":
                if(targetType.typeName == "AntiArcane") {
                    Debug.Log("Physical damage deals 25% additional damage to AntiArcane types");
                    return 1.25f;
                }
                break;
            case "Arcane":
                if(targetType.typeName == "Physical") {
                    Debug.Log("Arcane damage deals 25% additional damage to Physical types");
                    return 1.25f;
                }
                break;
            case "AntiArcane":
                if(targetType.typeName == "Arcane") {
                    Debug.Log("AntiArcane damage deals 25% additional damage to Arcane types");
                    return 1.25f;
                }
                break;
            case "Magic":
                Debug.Log("Magic damage deals 50% additional damage to all types");
                return 1.5f;
            default:
                return 1f;
        }
        Debug.Log("Default return for cases that fall through");
        return 1f; // Default return for cases that fall through
    }
}
