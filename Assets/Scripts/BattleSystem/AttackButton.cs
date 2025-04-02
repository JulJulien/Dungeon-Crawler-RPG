using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Runtime.InteropServices.WindowsRuntime;

public class AttackButton: MonoBehaviour{

    public AttackSO attack;
    public BattleSystem BattleSystemReference;

    void Awake()
    {
        BattleSystemReference = FindObjectOfType<BattleSystem>();
    }
    public void OnAttackButtonClick(){
        BattleSystem.SelectedAttack = attack;
        Debug.Log($"SelectedAttack = {attack}");

        BattleSystemReference.PMATTACK.SelectEnemyComponent();
    }

}