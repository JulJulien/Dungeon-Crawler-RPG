using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using JetBrains.Annotations;
using EventSystem = UnityEngine.EventSystems.EventSystem;

public class CombatUI: MonoBehaviour{

    #region Declarations and References
    public BattleSystem BattleSystemReference;
    public CombatUI ComabtUIReference;
    public PartyManager PartyManagerReference;
    public GameManager GameManagerReference;
    public EnemyComponentManager EnemyComponentManagerReference;
    public PartyMemberButton PartyMemberButtonReference;
    [SerializeField] private Transform scrollViewContent;  // Scroll view content where buttons will be instantiated
    [SerializeField] private GameObject ButtonPrefab;  // Prefab of the button to instantiate for each party member

    // Initialize UI components
    // Buttons in the array are in specified in the Canvas Inspector
    public GameObject OverheadText; 
    public GameObject OverheadImage;
    public TextMeshProUGUI ComponentNameText;
    public Text DescriptionText;
    public List<Button> partyMemberButtons;
    public Button[] attackButtons;
    public Button[] abilityButtons;
    public Button ChooseAttack;
    public Button ChooseAbility;
    public Button ChooseOther;
    public GameObject SelectedPartyMember_Prefab;
    public TextMeshPro SelectedPartyMember_Name;
    public Image SelectedPartyMember_Image;
    public GameObject SelectedPartyMember_PartyMember;
    public Slider SelectedPartyMember_HealthSlider;
    public GameObject Panel_PartySelect;
    public GameObject Panel_PartyMemberChoices;
    public GameObject Panel_AttackSelect;
    public GameObject Panel_OtherSelect;
    public object SelectedPartyMemberButton { get; internal set; }
    private Button currentShakingButton;
    private Image currentShakingImage;
    private Vector3 originalButtonPosition;
    private Color originalButtonColor;
    #endregion

    void Start(){
        BattleSystemReference = FindObjectOfType<BattleSystem>();
        ComabtUIReference = FindObjectOfType<CombatUI>();
        GameManagerReference = FindObjectOfType<GameManager>();
        EnemyComponentManagerReference = FindObjectOfType<EnemyComponentManager>();
        ChooseAttack.onClick.AddListener(() => OnChooseAttackButtonClick());
        ChooseAbility.onClick.AddListener(() => OnChooseAbilityButtonClick());
        ChooseOther.onClick.AddListener(() => OnChooseOtherButtonClick());
    }
    public void Update(){OnSelectEnemyComponent();}
    public void OnSelectEnemyComponent()
    {
        if (EventSystem.current.currentSelectedGameObject != null)
        {
            // Retrieve the currently selected GameObject
            GameObject selected = EventSystem.current.currentSelectedGameObject;

            // Get the EnemyComponent attached to the selected object
            EnemyComponent enemyComponent = selected.GetComponent<EnemyComponent>();

            // Check if an EnemyComponent exists on the selected object
            if (enemyComponent != null)
            {
                // Log the name of the EnemyComponent
                //Debug.Log("Currently Selected Enemy Component: " + enemyComponent.Name);
                // Update the ComponentNameText UI with the enemy's name
                OverheadText.GetComponent<TextMeshProUGUI>().text = enemyComponent.Name;
            }
        }
    }
    // Create the party member buttons in the ScrollView
    public void SetUpPartyMemberButtons(List<NPC> PartyMemberTurnList)
    {
        PartyManagerReference = FindObjectOfType<PartyManager>();

        if (PartyManagerReference == null || ButtonPrefab == null)
        {
            Debug.LogError("PartyManager or ButtonPrefab is not assigned.");
            return;
        }


        // Loop through each party member in the party
        foreach (NPC partyMember in PartyMemberTurnList)
        {
            // Instantiate a new button for the party member: store PartyMember object in the button
            GameObject partyMemberButton = Instantiate(ButtonPrefab, scrollViewContent);
            partyMemberButton.transform.Find("Portrait").GetComponent<Image>().sprite = partyMember.currentSpritePortait;
            partyMemberButton.GetComponentInChildren<TextMeshPro>().text = partyMember.Name;

            // Set Healthbar values for the party member
            partyMemberButton.GetComponentInChildren<Slider>().maxValue = partyMember.MaxHealth;
            partyMemberButton.GetComponentInChildren<Slider>().value = partyMember.Health;

            //PartyMemberButtonReference.SetMaxHealth(partyMember.MaxHealth, partyMember.Health);
            //PartyMemberButtonReference.SetHealth(partyMember.Health);
            
            PartyMemberButton buttonPartyMember = partyMemberButton.GetComponent<PartyMemberButton>();

            // Assign the party member to this button's PartyMember property
            if (buttonPartyMember == null){Debug.LogError("Button Party Member is not null");}
            buttonPartyMember.NPC_PartyMemberStored = partyMember.gameObject;  // Assign the party member GameObject
            
            // Add the button to the partyMemberButtons list
            partyMemberButtons.Add(partyMemberButton.GetComponent<Button>());
        }
    }
    public void ShowPartyMembers(){
        Panel_PartySelect.SetActive(true);
        Panel_PartyMemberChoices.SetActive(false);
        Panel_AttackSelect.SetActive(false);
    }

    public void DontShowPartyMemberButtons(){
        Panel_PartySelect.SetActive(false);
        Panel_PartyMemberChoices.SetActive(true);
        Panel_AttackSelect.SetActive(true);
    }
    // Player selected a party member in Character list
    public void ShowActions()
    {
        Panel_PartyMemberChoices.SetActive(true);
        Panel_PartySelect.SetActive(false);
        Panel_AttackSelect.SetActive(false);
    }

    // Character selects Attack and Attacks are presented
    void OnChooseAttackButtonClick()  
    {
        Panel_PartySelect.SetActive(false);
        Panel_PartyMemberChoices.SetActive(true);
        Panel_AttackSelect.SetActive(true);
        Panel_OtherSelect.SetActive(false);

    }
    // Character selects Abilities and Abilities are presented
    void OnChooseAbilityButtonClick()
    {
        Panel_PartySelect.SetActive(false);
        Panel_PartyMemberChoices.SetActive(true);
        Panel_AttackSelect.SetActive(false);
        Panel_OtherSelect.SetActive(false);
        CreateAbilityList();
    }
    // Character selects Other and Other options are presented
    public void OnChooseOtherButtonClick()
    {
        Panel_PartySelect.SetActive(false);
        Panel_PartyMemberChoices.SetActive(true);
        Panel_AttackSelect.SetActive(false);
        Panel_OtherSelect.SetActive(true);
    }

    void OnAbilityButtonClick(Button clickedButton)
    {
        // Implement your logic here
    }
    
    void CreateAbilityList(){
        
    }

    public IEnumerator ShakeAndFlickerPartyMemberButton(NPC targetPartyMember, float damageAmount)
    {
        currentShakingButton = partyMemberButtons[BattleSystemReference.PartyMemberTurnList.IndexOf(targetPartyMember)];
        currentShakingImage = currentShakingButton.transform.Find("Portrait").GetComponent<Image>();
        originalButtonPosition = currentShakingButton.transform.localPosition;
        originalButtonColor = currentShakingImage.color;

        float shakeDuration = 0.1f;
        float shakeAmount = Mathf.Min(damageAmount / 10f, 8f); // Scale shake with damage, max 8 pixels

        // Shake and flash sequence
        for (int i = 0; i < 3; i++)
        {
            // Shake right
            currentShakingImage.color = Color.red * 0.8f;
            currentShakingButton.transform.localPosition = originalButtonPosition + new Vector3(shakeAmount, 0f, 0f);
            yield return new WaitForSeconds(shakeDuration);

            // Shake left
            currentShakingImage.color = Color.white * 0.8f;
            currentShakingButton.transform.localPosition = originalButtonPosition + new Vector3(-shakeAmount, 0f, 0f);
            yield return new WaitForSeconds(shakeDuration);
        }

        // Reset position
        currentShakingButton.transform.localPosition = originalButtonPosition;
        
        // Final flash
        currentShakingImage.color = Color.red * 0.6f;
        yield return new WaitForSeconds(shakeDuration);
        
        // Reset color
        currentShakingImage.color = originalButtonColor;
    }

}