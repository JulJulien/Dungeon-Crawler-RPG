using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.VisualScripting;

public class EnemyComponent : MonoBehaviour
{
    private Image buttonImage;
    public Color highlightColor = Color.yellow;
    private Color originalColor;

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

    void Awake()
    {
        CurrentHealth = MaxHealth;   
    }



}  