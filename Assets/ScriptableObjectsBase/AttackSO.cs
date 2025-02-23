using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackSO", menuName = "Scriptable Objects/AttackSO", order = 3)]
public class AttackSO : ScriptableObject
{
    [Header("Basic Attack Info")]
    public string attackName;
    public string damageType;
    public int baseDamage;
    public float additionalDamage;
    public string attackDescription;

    [Header("Targeting")]
    public int nTargets = 1; // Default to single target
    public bool canTargetSelf;
    public bool canTargetAllies;
    public bool canTargetEnemies;

    [Header("Status Effects")]
    public List<ConditionSO> statusEffects = new List<ConditionSO>();
    [Range(0f, 1f)]
    public float effectChance = 1f;
}
