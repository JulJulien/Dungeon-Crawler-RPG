using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Reflection;

public class EnemyComponent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private BattleSystem battleSystem;  // Changed to private and camelCase
    private GameObject componentNameText;
    private Image componentImage;
    private Button componentButton;
    private Color originalColor;
    private Coroutine blinkCoroutine;  // Store reference to coroutine
    private CombatUI combatUI;
    
    void Awake()
    {
        battleSystem = FindObjectOfType<BattleSystem>();  // Use the new variable name
        componentNameText = GameObject.Find("Text Component Name");
        combatUI = FindObjectOfType<CombatUI>();
        CurrentHealth = MaxHealth;  
        componentImage = GetComponent<Image>();
        componentButton = GetComponent<Button>();
        originalColor = componentImage.color;
    }
    
    void Start()
    {
        componentImage = GetComponent<Image>();
    }

    public string Name;
    public float MaxHealth;
    [ReadOnly] public float CurrentHealth;
    [ReadOnly] public int TurnIndex;
    public bool HasTurn;
    public int Initiative;
    public bool isHead;
    public bool isCore;
    public List<AttackSO> AttackList_SO;
    public List<DamageTypeSO> Weaknesses_SO;
    public List<DamageTypeSO> Resistances_SO;

    public bool canHover = false;

    public bool IsDefeated => CurrentHealth <= 0;

    public void OnPointerEnter(PointerEventData eventData)
    {
        // if the component is not selectable, don't show the name or blink.
        if (canHover == false){
            componentImage.color = originalColor;
            return;
        }
        // if the component is selectable, show the name and blink.
        else{
            componentNameText.GetComponent<Text>().text = Name;
            if (blinkCoroutine == null){
                blinkCoroutine = StartCoroutine(BlinkingEffect());
            }
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        componentImage.color = originalColor;
        if (blinkCoroutine != null){
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
         componentNameText.GetComponent<Text>().text = null;; // Hide text when not hovered
    }
    
    private IEnumerator BlinkingEffect()
    {
        while (canHover) // Ensure it stops when canHover is false
        {
            componentImage.color = Color.white * 0.7f;
            yield return new WaitForSeconds(0.25f);
            componentImage.color = originalColor;
            yield return new WaitForSeconds(0.25f);
             // Ensure color resets to original once the coroutine stops
            componentImage.color = originalColor;
        }
    
        blinkCoroutine = null; // Reset coroutine reference
    }
    public void StartFlashEffect()
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
        StartCoroutine(FlashEffect());
    }
    private IEnumerator FlashEffect(){
        // Get the attack that will be used
        AttackSO attack = GetComponentAttack(this);
        componentNameText.GetComponent<Text>().text = attack.attackName;
        
        componentImage.color = Color.white*0.7f;
        yield return new WaitForSeconds(1f);
        componentImage.color = originalColor;
    }
    

    public void TakeDamageEffect()    
    {
        canHover = false;
        componentImage.color = Color.white * 0.5f;
        Invoke("ResetColor", 0.1f);
        Invoke("FlashWhite", 0.2f);
        Invoke("ResetColor", 0.3f);
        Invoke("FlashWhite", 0.4f);
        Invoke("FinalReset", 0.5f);   
    }

    private void FlashWhite()
    {
        componentImage.color = Color.black;
        Debug.Log("FlashWhite");
    }

    private void ResetColor()
    {
        componentImage.color = originalColor;
    }

    private void FinalReset()
    {
        componentImage.color = originalColor;
        canHover = true;
    }

    public void FadeOutEffect()
    {
        canHover = false;
        componentImage.color = Color.grey * 0.5f;
        Invoke("FlashGrey", 0.2f);
        Invoke("FlashRed", 0.4f);
        Invoke("FlashGrey", 0.6f);
        Invoke("FlashRed", 0.8f);
        Invoke("StartFade", 1.0f);
    }

    private void FlashGrey()
    {
        componentImage.color = Color.grey * 0.5f;
    }

    private void FlashRed()
    {
        componentImage.color = new Color(2f, 1f, 1f);
    }

    private void StartFade()
    {
        componentImage.color = Color.clear;
        battleSystem.PMATTACK.DeactivateEnemyComponents();
    }

    public void ApplyStatusEffect(ConditionSO effect)
    {
        // Add the status effect to a list of active effects
        if (!activeStatusEffects.Contains(effect))
        {
            activeStatusEffects.Add(effect);
            StartCoroutine(HandleStatusEffect(effect));
        }
    }

    private List<ConditionSO> activeStatusEffects = new List<ConditionSO>();

    private IEnumerator HandleStatusEffect(ConditionSO effect)
    {
        int remainingTurns = effect.duration;

        while (remainingTurns > 0)
        {
            // Apply effect damage/healing
            if (effect.damagePerTurn != 0)
            {
                CurrentHealth -= effect.damagePerTurn;
                TakeDamageEffect();
            }

            // Wait for next turn
            yield return new WaitForSeconds(1f);
            remainingTurns--;
        }

        // Remove the effect when duration is over
        activeStatusEffects.Remove(effect);
    }

    public void ResetComponentNameText()
    {
        componentNameText.GetComponent<Text>().text = "";
    }

    public AttackSO GetComponentAttack(EnemyComponent component){
        // Select random attack from component's attack list
        int randomIndex = Random.Range(0, component.AttackList_SO.Count);
        return component.AttackList_SO[randomIndex];
    }   
}