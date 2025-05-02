using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Runtime.InteropServices.WindowsRuntime;

public class AttackButton: MonoBehaviour{

    public AttackSO attack;
    public Button button;
    public BattleSystem BattleSystemReference;
    AttackButtonUI attackButtonUI;
    void Awake()
    {
        BattleSystemReference = FindObjectOfType<BattleSystem>();
        button = GetComponent<Button>();
        attackButtonUI = GetComponent<AttackButtonUI>();
        
        if (attackButtonUI == null)
        {
            Debug.LogError("AttackButtonUI component is missing on " + gameObject.name);
        }
    }
    public void OnAttackButtonClick(){
        if (attack != null)
        {
            BattleSystem.SelectedAttack = attack;
            Debug.Log($"SelectedAttack = {attack}");

            BattleSystem.AttackTargetCount = attack.nTargets;
            Debug.Log("AttackButton: AttackTargetCount = " + BattleSystem.AttackTargetCount);

            BattleSystemReference.PMATTACK.SelectEnemyComponent();
        }
    }

    // OnClick Event calls the AttackButton
    public void SetAttackButtonUI(AttackSO attack)
    {
        if (attackButtonUI == null)
        {
            Debug.LogError("AttackButtonUI is null in SetAttackButtonUI!");
            return;
        }

        if (attack == null)
        {
            // Clear all UI elements when attack is null
            attackButtonUI.Numeral.sprite = null;
            attackButtonUI.AttackName.text = "";
            attackButtonUI.DamageTypeIcon.sprite = null;
            return;
        }

        Debug.Log("AttackSO: " + attack);
        Debug.Log("AttackButtonUI: OnEnable");

        string damageTypeString = attack.damageType.ToString();
        Debug.Log("DamageTypeString: " + damageTypeString);
            
        attackButtonUI.Numeral.sprite = attackButtonUI.Numerals[attack.nTargets-1];
        Debug.Log("AttackButtonUI: Numeral.sprite = " + attackButtonUI.Numeral.sprite);

        attackButtonUI.AttackName.text = attack.attackName;
        Debug.Log("AttackButtonUI: AttackName.text = " + attackButtonUI.AttackName.text);

        switch (damageTypeString)
        {
            case "Physical (DamageTypeSO)":
                attackButtonUI.DamageTypeIcon.sprite = attackButtonUI.DamageTypeIcons[0];
                Debug.Log("AttackButtonUI: DamageTypeIcon.sprite = " + attackButtonUI.DamageTypeIcon.sprite);
                break;
            case "Arcane (DamageTypeSO)":
                attackButtonUI.DamageTypeIcon.sprite = attackButtonUI.DamageTypeIcons[1];
                Debug.Log("AttackButtonUI: DamageTypeIcon.sprite = " + attackButtonUI.DamageTypeIcon.sprite);
                break;
            case "AntiArcane (DamageTypeSO)":
                attackButtonUI.DamageTypeIcon.sprite = attackButtonUI.DamageTypeIcons[2];
                Debug.Log("AttackButtonUI: DamageTypeIcon.sprite = " + attackButtonUI.DamageTypeIcon.sprite);
                break;
            case "Magic (DamageTypeSO)":
                attackButtonUI.DamageTypeIcon.sprite = attackButtonUI.DamageTypeIcons[3];
                break;
            default:
                attackButtonUI.DamageTypeIcon.sprite = attackButtonUI.DamageTypeIcons[0];
                Debug.Log("AttackButtonUI: DamageTypeIcon.sprite = " + attackButtonUI.DamageTypeIcon.sprite);
                break;
        }
    }
}
    
