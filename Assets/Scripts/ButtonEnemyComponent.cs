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
        StartCoroutine(FlashWhite(BodyPartImage));
        BattleSystemReference.DamageEnemyComponent(BattleSystem.SelectedAttack, BattleSystem.SelectedEnemyComponent);   
        BattleSystem.SelectedAttack = null;
        BattleSystem.SelectedEnemyComponent = null;
    }

    public IEnumerator FlashWhite(Image buttonImage, float flashDuration = 1f)
    {
        if (buttonImage == null)
            yield break;

        Color originalColor = buttonImage.color;
        float halfDuration = flashDuration / 2f;
        float timer = 0f;

        // Fade from the original color to white.
        while (timer < halfDuration)
        {
            buttonImage.color = Color.Lerp(originalColor, Color.white, timer / halfDuration);
            timer += Time.deltaTime;
            yield return null;
        }
        // Ensure it's fully white.
        buttonImage.color = Color.white;

        // Reset timer for fade-out.
        timer = 0f;

        // Fade from white back to the original color.
        while (timer < halfDuration)
        {
            buttonImage.color = Color.Lerp(Color.white, originalColor, timer / halfDuration);
            timer += Time.deltaTime;
            yield return null;
        }
        // Ensure it's back to the original color.
        buttonImage.color = originalColor;
    }
    
}
