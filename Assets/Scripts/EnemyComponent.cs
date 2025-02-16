using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class EnemyComponent : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler
{
    CombatUI combatUI;
    private Image componentImage;
    private Button componentButton;
    private Color originalColor;
    private Coroutine blinkCoroutine;  // Store reference to coroutine
    
    void Awake(){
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
    public float CurrentHealth;
    public bool HasTurn;
    public int Initiative;
    public bool isHead;
    public bool isCore;
    public List<AttackSO> AttackList_SO;
    public List<DamageTypeSO> Weaknesses_SO;
    public List<DamageTypeSO> Resistances_SO;

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Pointer Enter");
        if (blinkCoroutine == null)
            blinkCoroutine = StartCoroutine(BlinkEffect());
        // combatUI.ComponentNameText.text = Name; // Show text when hovered
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        componentImage.color = originalColor;
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
        // combatUI.ComponentNameText.text = null; // Hide text when not hovered
    }
    private IEnumerator BlinkEffect()
    {
        
        while (true)
        {
            componentImage.color = Color.white*0.7f;
            yield return new WaitForSeconds(0.25f);
            componentImage.color = originalColor;
            yield return new WaitForSeconds(0.25f);
        }
    }

}  