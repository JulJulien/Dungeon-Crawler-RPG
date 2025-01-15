using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;

public class PartyMember: MonoBehaviour
{
    public string Name;
    [ReadOnly] public int PartyMemberIndex;
    public int Health;
    public int MaxHealth;
    List<AttackSO> AvailableAttacks;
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
