using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using UnityEditor;


// This file is attatched to each enemy component as a Component.
public class ButtonEnemyComponent : MonoBehaviour
{
    // public Image BodyPartImage;
    // public Button BodyPartButton;
    private Color defaultColor;
    private BattleSystem BattleSystemReference;

    // Start is called before the first frame update
    void Start()
    {
        BattleSystemReference = GameObject.Find("BattleSystem").GetComponent<BattleSystem>();
    }
 
    public void OnComponentSelect(){

        BattleSystem.AttackTargetCount--;             // Decrement the AttackTargetCount
        BattleSystem.AttackTargets.Add(GetComponentInParent<EnemyComponent>());
        
        if (BattleSystem.AttackTargetCount == 0){
            GetComponentInParent<EnemyComponent>().canHover = false;
            BattleSystemReference.PMATTACK.Not_SelectableEnemyComponents();
            BattleSystem.SelectedEnemyComponent = GetComponentInParent<EnemyComponent>();
            Debug.Log($"SelectedEnemyComponent= {BattleSystem.SelectedEnemyComponent}");   
            BattleSystemReference.SetState(BattleState.APPLYEFFECTS);
        }
    }
}
