using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class AttackButtonUI : MonoBehaviour
{
    public List<Sprite> DamageTypeIcons;
    public List<Sprite> Numerals;
    public Image DamageTypeIcon;
    public Image Numeral;

    AttackButton attackButton;

    void Awake()
    {
        attackButton = GetComponent<AttackButton>();
    }

    void OnEnable()
    {
        switch (attackButton.attack.damageType.typeName)
        {
            case "Physical":
                DamageTypeIcon.sprite = DamageTypeIcons[0];
                break;
            case "Arcane":
                DamageTypeIcon.sprite = DamageTypeIcons[1];
                break;
            case "AntiArcane":
                DamageTypeIcon.sprite = DamageTypeIcons[2];
                break;
            case "Magic":
                DamageTypeIcon.sprite = DamageTypeIcons[3];
                break;
            default:
                DamageTypeIcon.sprite = DamageTypeIcons[0];
                break;
        }
        Numeral.sprite = Numerals[attackButton.attack.nTargets];
    }
}
