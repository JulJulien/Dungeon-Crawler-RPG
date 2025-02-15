using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PartyMemberButton : MonoBehaviour
{
    public GameObject NPC_PartyMemberStored;
    [SerializeField] public Slider Healthbar;
    [SerializeField] public GameObject PartyMemberNameText;

    public void SetMaxHealth(){
        Healthbar.maxValue = 100;
        Healthbar.value = 100;
    }

    public void SetHealth(int health){
        Healthbar.value = health;
    }

    public void SetCurrentHealth(int currentHealth) {
        // Logic to set current health
    }
}
