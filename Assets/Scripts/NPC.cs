using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;

public class NPC: MonoBehaviour
{
    public string Name;
    [ReadOnly] public int PartyMemberIndex;
    public int Health;
    public int MaxHealth;
    public int Initiative;
    public List<AttackSO> AvailableAttacks;
    public List<DamageTypeSO> Weaknesses_SO;
    public List<DamageTypeSO> Resistances_SO;
    public Sprite currentSpritePortait;
    public Sprite Portrait1;
    public Sprite PoisonedPortrait;
    public Sprite BurnedPortrait;
    public Sprite PortaitHurt2;
    public Sprite PortaitHurt3;
    public Sprite PortaitDead4;
   


    void Awake(){
        DontDestroyOnLoad(this);
    }

    
}
