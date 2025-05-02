using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Reflection;
using TMPro;
public class EnemyComponent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private BattleSystem battleSystem;  // Changed to private and camelCase
    [ReadOnly] public GameObject OverheadText;
    [ReadOnly] public GameObject OverheadImage;
    private Image componentImage;
    private Button componentButton;
    private Color VisibleColor;
    private Color InvisibleColor;
    private Coroutine blinkCoroutine;  // Store reference to coroutine
    private CombatUI combatUI;
    [ReadOnly] public Sprite Physical;
    [ReadOnly] public Sprite Magic;
    [ReadOnly] public Sprite Arcane;
    [ReadOnly] public Sprite AntiArcane;


    
    void Awake()
    {
        battleSystem = FindObjectOfType<BattleSystem>();  // Use the new variable name
        combatUI = FindObjectOfType<CombatUI>();
        CurrentHealth = MaxHealth;  
        componentImage = GetComponent<Image>();
        componentButton = GetComponent<Button>();
        VisibleColor = new Color(1, 1, 1, 1);
        InvisibleColor = new Color(1, 1, 1, 0);
        OverheadImage = combatUI.OverheadImage;

        OverheadImage.GetComponent<Image>().color = InvisibleColor;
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
    public DamageTypeSO Type;
    [ReadOnly] public bool canHover = false;
    public bool IsDefeated => CurrentHealth <= 0;

    public void OnPointerEnter(PointerEventData eventData)
    {
        // if the component is not selectable, don't show the name or blink.
        if (canHover == false){
            componentImage.color = VisibleColor;
            return;
        }
        // if the component is selectable, show the name and blink.
        else{
            combatUI.OverheadText.GetComponent<TextMeshProUGUI>().text = Name;
            OverheadImage.GetComponent<Image>().color = VisibleColor;
            string damageType = Type.ToString();
            Debug.Log("DamageType: " + damageType);
            if (damageType == "Arcane (DamageTypeSO)"){
                combatUI.OverheadImage.GetComponent<Image>().sprite = Arcane;
            }
            else if (damageType == "AntiArcane (DamageTypeSO)"){
                combatUI.OverheadImage.GetComponent<Image>().sprite = AntiArcane;
            }
            else if (damageType == "Physical (DamageTypeSO)"){
                combatUI.OverheadImage.GetComponent<Image>().sprite = Physical;
            }
            else if (damageType == "Magic (DamageTypeSO)"){
                combatUI.OverheadImage.GetComponent<Image>().sprite = Magic;
            }
            if (blinkCoroutine == null){
                blinkCoroutine = StartCoroutine(BlinkingEffect());
            }
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        componentImage.color = VisibleColor;
        if (blinkCoroutine != null){
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
        combatUI.OverheadText.GetComponent<TextMeshProUGUI>().text = ""; // Hide text when not hovered
        combatUI.OverheadImage.GetComponent<Image>().sprite = null;
        OverheadImage.GetComponent<Image>().color = InvisibleColor;
    }
    
    private IEnumerator BlinkingEffect()
    {
        while (canHover) // Ensure it stops when canHover is false
        {
            componentImage.color = Color.white * 0.7f;
            yield return new WaitForSeconds(0.25f);
            componentImage.color = VisibleColor;
            yield return new WaitForSeconds(0.25f);
             // Ensure color resets to original once the coroutine stops
            componentImage.color = VisibleColor;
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
        Debug.Log("FlashEffect");
        AttackSO attack = GetComponentAttack(this);
        combatUI.OverheadText.GetComponent<TextMeshProUGUI>().text = attack.attackName;
        OverheadImage.GetComponent<Image>().color = VisibleColor;
        string attackType = attack.damageType.ToString();
        Debug.Log("DamageType: " + attackType);
        if (attackType == "Arcane (DamageTypeSO)"){
            combatUI.OverheadImage.GetComponent<Image>().sprite = Arcane;
        }
        else if (attackType == "AntiArcane (DamageTypeSO)"){
            combatUI.OverheadImage.GetComponent<Image>().sprite = AntiArcane;
        }
        else if (attackType == "Physical (DamageTypeSO)"){
            combatUI.OverheadImage.GetComponent<Image>().sprite = Physical;
        }
        else if (attackType == "Magic (DamageTypeSO)"){
            combatUI.OverheadImage.GetComponent<Image>().sprite = Magic;
        }
        componentImage.color = Color.white*0.7f;
        yield return new WaitForSeconds(1f);
        componentImage.color = VisibleColor;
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
        componentImage.color = VisibleColor;
    }

    private void FinalReset()
    {
        componentImage.color = VisibleColor;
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

    public void ResetComponentNameText()
    {
        OverheadImage.GetComponent<Image>().color = InvisibleColor;
        combatUI.OverheadText.GetComponent<TextMeshProUGUI>().text = "";
    }

    public AttackSO GetComponentAttack(EnemyComponent component){
        // Select random attack from component's attack list
        int randomIndex = Random.Range(0, component.AttackList_SO.Count);
        return component.AttackList_SO[randomIndex];
    }   
}