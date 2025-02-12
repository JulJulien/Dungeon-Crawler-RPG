using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Runtime.InteropServices.WindowsRuntime;

public class AttackButton: MonoBehaviour{

    public AttackSO attack;

    public void OnAttackButtonClick(){
        Debug.Log($"Attack Button Clicked");
        BattleSystem.SelectedAttack = attack;
        Debug.Log($"SelectedAttack = {attack}");
    }

}