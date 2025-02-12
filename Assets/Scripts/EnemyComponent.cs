using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.VisualScripting;

public class EnemyComponent : MonoBehaviour
{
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



}  