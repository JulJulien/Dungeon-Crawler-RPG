using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.EventSystems;

public class EnemyComponent : MonoBehaviour
{
    CombatUI combatUI;
    private Image buttonImage;
    public Color highlightColor = Color.yellow;
    private Color originalColor;
    
    void Awake(){
        CurrentHealth = MaxHealth;  
    }
    
    void Start()
    {
        buttonImage = GetComponent<Image>();
        originalColor = buttonImage.color;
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
            Debug.Log("Hovered over " + Name);
            combatUI.ComponentNameText.text = Name; // Show text when hovered
        }
        public void OnPointerExit(PointerEventData eventData)
        {
            combatUI.ComponentNameText.text = null; // Hide text when not hovered
        }

    void Update()
    {
          OnPointerEnter(null);
        OnPointerExit(null);
    }





}  