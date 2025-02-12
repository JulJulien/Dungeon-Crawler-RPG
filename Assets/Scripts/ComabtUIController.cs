using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using JetBrains.Annotations;
using EventSystem = UnityEngine.EventSystems.EventSystem;

public class CombatUI: MonoBehaviour{

    public BattleSystem BattleSystemReference;
    public PartyManager PartyManagerReference;
    public PartyMemberButton PartyMemberButtonReference;
    [SerializeField] private Transform scrollViewContent;  // Scroll view content where buttons will be instantiated

    [SerializeField] private GameObject ButtonPrefab;  // Prefab of the button to instantiate for each party member

    public GameObject BattleSystem;
    // Initialize UI components
    // Buttons in the array are in specified in the Canvas Inspector
    #region Declare UI Components

    public Text ComponentNameText;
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

    #endregion


    void Start(){
        BattleSystem = GameObject.Find("BattleSystem");
        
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
                ComponentNameText.text = enemyComponent.Name;
            }
        }
    }


    // Create the party member buttons in the ScrollView
    public void SetUpPartyMemberButtons()
    {
        PartyManagerReference = FindObjectOfType<PartyManager>();

        if (PartyManagerReference == null || ButtonPrefab == null)
        {
            Debug.LogError("PartyManager or ButtonPrefab is not assigned.");
            return;
        }

        // Loop through each party member in the party
        foreach (NPC partyMember in PartyManagerReference.PartyMemberList)
        {
            // Instantiate a new button for the party member: store PartyMember object in the button
            GameObject partyMemberButton = Instantiate(ButtonPrefab, scrollViewContent);
            partyMemberButton.transform.Find("Portrait").GetComponent<Image>().sprite = partyMember.currentSpritePortait;
            partyMemberButton.GetComponentInChildren<TextMeshPro>().text = partyMember.Name;
            partyMemberButton.GetComponentInChildren<Slider>().maxValue = partyMember.MaxHealth;
            PartyMemberButton buttonPartyMember = partyMemberButton.GetComponent<PartyMemberButton>();

            // Assign the party member to this button's PartyMember property
            if (buttonPartyMember == null){Debug.LogError("Button Party Member is not null");}
            buttonPartyMember.NPC_PartyMemberStored = partyMember.gameObject;  // Assign the party member GameObject

            partyMemberButton.GetComponent<Button>().onClick.AddListener(() => OnPartyMemberButtonClick(partyMemberButton.GetComponent<Button>()));
            //SelectedPartyMemberButton.onClick.AddListener(() => OnSelectedPartyMemberButtonClick());

            // Add the button to the partyMemberButtons list
            partyMemberButtons.Add(partyMemberButton.GetComponent<Button>());
        }
    }

    public void ShowPartyMemberButtons(){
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
    void OnPartyMemberButtonClick(Button PartyMemberButton)
    {
        SelectedPartyMember_PartyMember = PartyMemberButton.GetComponent<PartyMemberButton>().NPC_PartyMemberStored;
        SelectedPartyMember_Image = PartyMemberButton.GetComponent<Image>();
        SelectedPartyMember_HealthSlider = PartyMemberButton.GetComponentInChildren<Slider>();
        // Show and hide the relevant UI panels
        Panel_PartyMemberChoices.SetActive(true);
        Panel_PartySelect.SetActive(false);
        Panel_AttackSelect.SetActive(false);
    }

    // Character selects Attack and Attacks are presented
    void OnChooseAttackButtonClick()
    {
        Debug.Log("Choose Attack: ");
        Panel_PartySelect.SetActive(false);
        Panel_PartyMemberChoices.SetActive(true);
        Panel_AttackSelect.SetActive(true);
        Panel_OtherSelect.SetActive(false);

    }
    // Character selects Abilities and Abilities are presented
    void OnChooseAbilityButtonClick()
    {
        Debug.Log("Ability Button Clicked: ");
        Panel_PartySelect.SetActive(false);
        Panel_PartyMemberChoices.SetActive(true);
        Panel_AttackSelect.SetActive(false);
        Panel_OtherSelect.SetActive(false);
        CreateAbilityList();
    }
    // Character selects Other and Other options are presented
    public void OnChooseOtherButtonClick()
    {
        Debug.Log("Other Button Clicked: ");
        Panel_PartySelect.SetActive(false);
        Panel_PartyMemberChoices.SetActive(true);
        Panel_AttackSelect.SetActive(false);
        Panel_OtherSelect.SetActive(true);
    }

    void OnAbilityButtonClick(Button clickedButton)
    {
        Debug.Log("Ability Button Clicked: " + clickedButton.name);
        // Implement your logic here
    }
    
    void CreateAbilityList(){
        
    }

}