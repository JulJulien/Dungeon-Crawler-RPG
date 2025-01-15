using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PartyMemberButton : MonoBehaviour
{
    [ReadOnly] public GameObject PartyMember;
    [SerializeField] public GameObject PartyMemberNameText;

    void Start(){
    //    PartyMemberNameText.GetComponent<TextMeshProUGUI>().text = PartyMember.name;
    }
}
