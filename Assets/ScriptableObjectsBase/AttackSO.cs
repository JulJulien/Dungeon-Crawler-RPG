using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackSO", menuName = "Scriptable Objects/AttackSO", order = 3)]
public class AttackSO : ScriptableObject
{
    [Header("Attack Info")]
    public string attackName;
    public DamageTypeSO damageType;
    public int baseDamage;
    public int additionalDamage;
    public int nTargets = 1; // Default to single target
}
