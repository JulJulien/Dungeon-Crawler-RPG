using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ConditionSO", menuName = "Scriptable Objects/ConditionSO", order = 4)]
public class ConditionSO : ScriptableObject
{
    public string conditionName;
    public string description;
    public int duration;
    public bool skipsTurn;
    public float damagePerTurn;
    public float healPerTurn;
    public Sprite statusIcon;
    
    // Visual effects
    public Color statusColor = Color.white;
    public bool causesFlashing;
    public float flashRate = 1f;
}
