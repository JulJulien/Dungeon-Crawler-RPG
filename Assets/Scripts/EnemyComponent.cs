using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Reflection;

public class EnemyComponent : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler
{
    BattleSystem BattleSystemReference;
    private GameObject componentNameText;
    private Image componentImage;
    private Button componentButton;
    private Color originalColor;
    private Coroutine blinkCoroutine;  // Store reference to coroutine
    
    void Awake(){
        BattleSystemReference = GameObject.Find("BattleSystem").GetComponent<BattleSystem>();
        componentNameText = GameObject.Find("Text Component Name");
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

    public bool canHover = false;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (canHover == false){
            componentImage.color = originalColor;
            return;
        }
        componentNameText.GetComponent<Text>().text = Name;
        if (blinkCoroutine == null){
            blinkCoroutine = StartCoroutine(BlinkingEffect());
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (canHover == false){
            componentImage.color = originalColor;
            return;
        }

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
        }
        
        // Ensure color resets to original once the coroutine stops
        componentImage.color = originalColor;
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
        componentImage.color = Color.white*0.7f;
        yield return new WaitForSeconds(1f);
        componentImage.color = originalColor;
    }

    public void TakeDamageEffect(){
        canHover = false;
        StartCoroutine(DamageEffect());
    }

    private IEnumerator DamageEffect(){
        // transparent flashes
        canHover = false;
        componentImage.color = Color.white*0.5f;
        yield return new WaitForSeconds(0.2f);
        componentImage.color = originalColor;
        componentImage.color = Color.white*0.5f;
        yield return new WaitForSeconds(0.2f);
        componentImage.color = originalColor;
        componentImage.color = Color.white*0.5f;
        yield return new WaitForSeconds(0.2f);
        componentImage.color = originalColor;
    }

    public void FadeOutEffect(){
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {   
        canHover = false;
        componentImage.color = Color.grey*0.5f;
        yield return new WaitForSeconds(0.2f);
        componentImage.color = originalColor;
        componentImage.color = Color.grey*0.5f;
        yield return new WaitForSeconds(0.2f);
        componentImage.color = new Color(2f, 1f, 1f); // Light red tint during flicker
        componentImage.color = Color.grey*0.5f;
        yield return new WaitForSeconds(0.2f);
        componentImage.color = new Color(2f, 1f, 1f); // Light red tint during flicker
        float fadeOutTime = 3f;
        float elapsedTime = 0f;

        // Apply a slight red tint before fading out
        //componentImage.color = new Color(1f, 0f, 0f, 0.30f); // Light red tint (RGBA)

        while (elapsedTime < fadeOutTime)
        {
            
            componentImage.color = Color.Lerp(componentImage.color, Color.clear, elapsedTime / fadeOutTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        componentImage.color = Color.clear; // Ensure it's fully transparent at the end
        BattleSystemReference.DeactivateEnemyComponents(); // Deactivate the enemy component
    }
}  