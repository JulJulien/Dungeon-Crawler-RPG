using UnityEngine;

[CreateAssetMenu(fileName = "DamageType", menuName = "Scriptable Objects/DamageType", order = 1)]
public class DamageTypeSO : ScriptableObject
{    
    public string typeName;
    public Color damageColor;
    public Sprite icon;
} 