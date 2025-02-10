using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PartyMemberButton : MonoBehaviour
{
    public GameObject NPC_PartyMemberStored;
    [SerializeField] public GameObject PartyMemberNameText;

    void Start(){
    //    PartyMemberNameText.GetComponent<TextMeshProUGUI>().text = PartyMember.name;
    }
}
