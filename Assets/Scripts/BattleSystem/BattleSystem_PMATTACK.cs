using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
public class BattleSystem_PMATTACK: MonoBehaviour
{
    public BattleSystem BattleSystemReference;
    public void DamageEnemyComponent(AttackSO attack, EnemyComponent enemyComponent)
    {
        StartCoroutine(DamageEnemyComponentSequence(attack, enemyComponent));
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

    private IEnumerator DamageEnemyComponentSequence(AttackSO attack, EnemyComponent enemyComponent)
    {
        Not_SelectableEnemyComponents();
        
        // Apply damage
        enemyComponent.CurrentHealth -= attack.baseDamage;
        
        BattleSystemReference.combatUI.DescriptionText.text = $"{enemyComponent.Name} took {attack.baseDamage} damage from {attack.attackName}. {enemyComponent.Name} has {enemyComponent.CurrentHealth} left.";
        Debug.Log($"{enemyComponent.Name} took {attack.baseDamage} damage from {attack.name}. {enemyComponent.Name} has {enemyComponent.CurrentHealth} left.");
        
        // Play effects and wait for them
        if (enemyComponent.CurrentHealth <= 0)
        {
            enemyComponent.FadeOutEffect();
            yield return new WaitForSeconds(1.5f);
            DeactivateEnemyComponents(); // This will now only deactivate the defeated component
            
            // Check if this was a critical component (head) or if all components are defeated
            if (enemyComponent.isHead || BattleSystemReference.EnemyComponentManager.ActiveComponents.Count == 0)
            {
                Debug.Log(enemyComponent.isHead ? "Head is defeated" : "All components defeated");
                BattleSystemReference.SetState(BattleState.WON);
                yield break; // Exit early since battle is over
            }
        }
        else 
        {
            Not_SelectableEnemyComponents();
            enemyComponent.TakeDamageEffect();
            yield return new WaitForSeconds(1.0f);
        }

        // Continue to next turn
        BattleSystemReference.currentTurnIndex = (BattleSystemReference.currentTurnIndex + 1) % BattleSystemReference.TurnOrderList.Count;
        BattleSystemReference.SetState(BattleState.READTURNLIST);
    }

    public void SelectableEnemyComponents(){
        // for each bodypart in EnemyComponet make its button pressable.
        foreach (EnemyComponent bodypart in BattleSystemReference.EnemyComponentManager.AllComponents){
            bodypart.canHover = true;
            bodypart.GetComponent<Button>().interactable = true; // Make the button selectable
        };
    }

    public void Not_SelectableEnemyComponents(){
        // for each bodypart in EnemyComponet make its button not pressable.
        foreach (var enemyComponent in BattleSystemReference.EnemyComponentManager.AllComponents){
            enemyComponent.canHover = false;
            enemyComponent.GetComponent<Button>().interactable = false;
        };

    }

    public void SelectEnemyComponent(){
        BattleSystemReference.combatUI.ShowPartyMembers();
        foreach (var enemyComponent in BattleSystemReference.EnemyComponentManager.AllComponents){
            enemyComponent.canHover = true;
        };
        SelectableEnemyComponents();
    }

    public void ExecuteAction(AttackSO attack, List<EnemyComponent> targets)
    {
        StartCoroutine(ExecuteActionSequence(attack, targets));
        // Remove any state changes from here - they'll happen in the coroutine
    }

    private IEnumerator ExecuteActionSequence(AttackSO attack, List<EnemyComponent> targets)
    {
        Not_SelectableEnemyComponents(); // Disable input during sequence

        foreach (var target in targets)
        {
            // Apply damage
            yield return new WaitForSeconds(0.5f);
            ApplyDamage(target, attack);
            
            // Apply status effects
            yield return new WaitForSeconds(0.5f);
            ApplyStatusEffects(target, attack);
            
            // Show animations
            yield return new WaitForSeconds(1f);
            ShowEffectAnimations(target);

            yield return new WaitForSeconds(0.5f); // Wait for animations to complete
        }
        
        yield return new WaitForSeconds(1f);
        CheckVictoryConditions();

        // Only change state after everything is complete
        if (BattleSystemReference.currentState != BattleState.WON && BattleSystemReference.currentState != BattleState.LOST)
        {
            BattleSystemReference.currentTurnIndex = (BattleSystemReference.currentTurnIndex + 1) % BattleSystemReference.TurnOrderList.Count;
            BattleSystemReference.SetState(BattleState.READTURNLIST);
        }
    }

    private void ApplyDamage(EnemyComponent target, AttackSO attack)
    {
        if (target == null || attack == null) return;

        float totalDamage = CalculateDamage(attack);
        target.CurrentHealth -= totalDamage;

        // Update UI
        string damageText = $"{target.Name} took {totalDamage} damage from {attack.attackName}!";
        BattleSystemReference.combatUI.DescriptionText.text = damageText;
        Debug.Log(damageText);

        // Trigger damage effect
        if (target.CurrentHealth <= 0)
        {
            target.FadeOutEffect();
            Invoke("DeactivateEnemyComponents", 1.5f);
        }
        else
        {
            target.TakeDamageEffect();
        }
    }

    private void ApplyStatusEffects(EnemyComponent target, AttackSO attack)
    {
        if (target == null || attack == null || attack.statusEffects == null) return;

        foreach (var effect in attack.statusEffects)
        {
            if (Random.value <= attack.effectChance)
            {
                target.ApplyStatusEffect(effect);
                string effectText = $"{target.Name} was affected by {effect.name}!";
                BattleSystemReference.combatUI.DescriptionText.text = effectText;
                Debug.Log(effectText);
            }
        }
    }

    public void ShowEffectAnimations(EnemyComponent target)
    {
        target.TakeDamageEffect();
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
