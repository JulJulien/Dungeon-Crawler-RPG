using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using UnityEditor;


// This file is attatched to each enemy component as a Component.
public class ButtonEnemyComponent : MonoBehaviour
{
    public Image BodyPartImage;
    public Button BodyPartButton;
    private Color defaultColor;
    private BattleSystem BattleSystemReference;

    // Start is called before the first frame update
    void Start()
    {
        BattleSystemReference = GameObject.Find("BattleSystem").GetComponent<BattleSystem>();
        //BodyPartButton.onClick.AddListener(()=>OnComponentSelect());
        //BodyPartImage = GetComponent<Image>();
        //defaultColor = BodyPartImage.color;  // Store the default color
    }
 
    public void OnComponentSelect(){
        BattleSystem.SelectedEnemyComponent = GetComponentInParent<EnemyComponent>();
        Debug.Log($"SelectedEnemyComponent= {BattleSystem.SelectedEnemyComponent}");   
        
        BattleSystemReference.DamageEnemyComponent(BattleSystem.SelectedAttack, BattleSystem.SelectedEnemyComponent);   
        BattleSystem.SelectedAttack = null;
        BattleSystem.SelectedEnemyComponent = null;
    }
    
}
