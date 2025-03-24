using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    // Make this a singleton for easy access.
    public static DialogueManager Instance;

    [Header("UI References")]
    public GameObject dialoguePanel;       // The panel that holds the dialogue UI
    public Text speakerNameText;           // To show who is speaking
    public Text dialogueText;              // The text component for sentences
    public Image npcPortraitImage;         // Image component to display the NPC's portrait
    public GameObject clickToContinueText; // A small UI "Press Space to Continue"
    public GameObject choiceButtonPrefab;  // Prefab for a choice button
    public Transform choicesContainer;     // Parent transform for dynamically generated buttons

    private NPC _currentNPC;                   // the NPC who triggered the dialogue
    private NPC _playerNPC;                    // reference to player-controlled NPC during dialogue
    private DialogueEntry _currentEntry;       // the current CSV line data
    private int _sentenceIndex;
    private bool _isCombatDialogue;

    private void Awake()
    {
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            Debug.LogError("No EventSystem found in the scene! UI interactions won't work!");
        }

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    private void Start()
    {
        if (choiceButtonPrefab == null)
        {
            Debug.LogError("Choice Button Prefab is not assigned in the inspector!");
        }
        if (choicesContainer == null)
        {
            Debug.LogError("Choices Container is not assigned in the inspector!");
        }

        dialoguePanel.SetActive(false);
        clickToContinueText.SetActive(false);
    }

    private void Update()
    {
        // If dialogue is active and we're not showing choices, check for inputs to advance
        if (dialoguePanel.activeSelf && choicesContainer.childCount == 0)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape))
            {
                OnClickOrPressToContinue();
            }
        }
    }

    /// <summary>
    /// Start the dialogue by ID, for a given NPC.
    /// If multiple entries have the same ID, checks conditions and picks the most appropriate one.
    /// </summary>
    public void StartDialogue(int dialogueID, NPC npc, bool isCombatDialogue = false)
    {
        _isCombatDialogue = isCombatDialogue;
        
        // Store reference to player-controlled NPC for condition evaluation
        _playerNPC = PlayerController.Instance?.playerCharacter;
        
        // Get all entries with matching ID from the correct dialogue collection
        List<DialogueEntry> matchingEntries = CSVLoader.Instance.GetDialogueEntries(dialogueID, isCombatDialogue);
        
        // If no matching entries, log a warning and return
        if (matchingEntries.Count == 0)
        {
            Debug.LogWarning($"Dialogue ID {dialogueID} not found!");
            return;
        }
        
        // Find the entry with valid conditions and highest count of conditions
        DialogueEntry validEntry = null;
        int highestConditionCount = -1;
        DialogueEntry defaultEntry = null;
        
        foreach (DialogueEntry entry in matchingEntries)
        {
            // If entry has no condition, it's a potential default case
            if (string.IsNullOrEmpty(entry.condition))
            {
                defaultEntry = entry;
                continue;
            }
            
            // Check if this entry's conditions are met
            if (GameFlags.Instance.EvaluateCondition(entry.condition))
            {
                // Count how many individual conditions are in this entry
                // We'll use '&' as delimiter to count individual conditions
                int conditionCount = 1;
                if (!string.IsNullOrEmpty(entry.condition))
                {
                    conditionCount = entry.condition.Split('&').Length;
                }
                
                // If this entry has more conditions than current best, or we have no valid entry yet
                if (conditionCount > highestConditionCount || validEntry == null)
                {
                    validEntry = entry;
                    highestConditionCount = conditionCount;
                }
            }
        }
        
        // If no entry with valid conditions was found, use default (if available)
        if (validEntry == null)
        {
            validEntry = defaultEntry;
        }
        
        // If we have a valid entry, start the dialogue
        if (validEntry != null)
        {
            // Store references
            _currentEntry = validEntry;
            _currentNPC = npc;
            _sentenceIndex = 0;
            
            dialoguePanel.SetActive(true);
            clickToContinueText.SetActive(false);
            
            // Show speaker name from CSV
            if (speakerNameText != null)
                speakerNameText.text = _currentEntry.speaker;
                
            // Set the NPC portrait if available
            if (npcPortraitImage != null && npc != null && npc.currentSpritePortait != null)
            {
                npcPortraitImage.sprite = npc.currentSpritePortait;
                npcPortraitImage.gameObject.SetActive(true);
            }
            else if (npcPortraitImage != null)
            {
                npcPortraitImage.gameObject.SetActive(false);
            }
            
            DisplayCurrentSentence();
        }
        else
        {
            Debug.LogWarning($"No valid dialogue entry found for ID {dialogueID} under current conditions.");
        }
    }

    private void DisplayCurrentSentence()
    {
        ClearChoices();

        if (_currentEntry == null)
        {
            EndDialogue();
            return;
        }

        if (_sentenceIndex < _currentEntry.sentences.Length)
        {
            dialogueText.text = _currentEntry.sentences[_sentenceIndex].Trim();
            _sentenceIndex++;

            // Show continue text only if there are more sentences
            clickToContinueText.SetActive(true);
            
            // Check if this is the last sentence and there are no choices
            bool isLastSentence = _sentenceIndex >= _currentEntry.sentences.Length;
            bool hasNoChoices = _currentEntry.choices == null || _currentEntry.choices.Count == 0;
            
            if (isLastSentence && hasNoChoices)
            {
                // End dialogue automatically after displaying the last sentence
                EndDialogue();
                return;
            }
        }
        else
        {
            // No more sentences in this entry, check for choices
            if (_currentEntry.choices != null && _currentEntry.choices.Count > 0)
            {
                // Clear the dialogue text before showing choices
                dialogueText.text = "";
                GenerateChoiceButtons(_currentEntry.choices);
                clickToContinueText.SetActive(false);
            }
            else
            {
                // No choices => end dialogue immediately
                EndDialogue();
            }
        }
    }

    private void GenerateChoiceButtons(List<DialogueChoice> choices)
    {
        if (choicesContainer == null)
        {
            Debug.LogError("Choices container is null!");
            return;
        }

        RectTransform containerRect = choicesContainer.GetComponent<RectTransform>();
        if (containerRect == null)
        {
            Debug.LogError("Choices container doesn't have a RectTransform component!");
            return;
        }

        if (choices == null || choices.Count == 0)
        {
            Debug.LogWarning("No choices provided to GenerateChoiceButtons");
            return;
        }

        Debug.Log($"Generating {choices.Count} choice buttons");

        foreach (var choice in choices)
        {
            if (string.IsNullOrEmpty(choice.choiceText) || string.IsNullOrEmpty(choice.action))
            {
                Debug.LogWarning("Invalid choice data detected");
                continue;
            }

            GameObject btnObj = Instantiate(choiceButtonPrefab, choicesContainer);
            Button btn = btnObj.GetComponent<Button>();
            Text btnText = btnObj.GetComponentInChildren<Text>();
            RectTransform btnRect = btnObj.GetComponent<RectTransform>();

            if (btn == null)
            {
                Debug.LogError("Button component not found on instantiated choice button!");
                continue;
            }

            if (btnText == null)
            {
                Debug.LogError("Text component not found in choice button children!");
                continue;
            }

            // Set the button height to 75
            if (btnRect != null)
            {
                // Set a fixed height of 75
                btnRect.sizeDelta = new Vector2(btnRect.sizeDelta.x, 75);
                
                // Note: Width expansion should be controlled by the Vertical Layout Group
                // with "Control Child Size Width" and "Child Force Expand Width" both checked
            }

            btnText.text = choice.choiceText;
            Debug.Log($"Created button with text: {choice.choiceText} and action: {choice.action}");

            // Store choice in button's component for direct access
            var buttonHandler = btnObj.AddComponent<DialogueChoiceButton>();
            buttonHandler.Initialize(choice, this);
        }
    }

    private void OnClickOrPressToContinue()
    {
        // _endingSoon is no longer needed since we end dialogue automatically
        // at the last sentence

        // If we have choices displayed, don't advance
        if (choicesContainer.childCount > 0)
        {
            return;
        }

        // Otherwise display next sentence
        DisplayCurrentSentence();
    }

    public void HandleChoiceSelection(DialogueChoice choice)
    {
        Debug.Log("HandleChoiceSelection called for choice: " + choice.choiceText);

        if (string.IsNullOrEmpty(choice.action))
        {
            EndDialogue();
            return;
        }

        if (choice.action.StartsWith("CALL:"))
        {
            string functionName = choice.action.Substring("CALL:".Length);
            HandleFunctionCall(functionName);
            EndDialogue();
        }
        else if (choice.action == "END")
        {
            EndDialogue();
        }
        else
        {
            // Try to parse as an integer for next dialogue ID
            if (int.TryParse(choice.action, out int nextID))
            {
                StartDialogue(nextID, _currentNPC, _isCombatDialogue);
            }
            else
            {
                Debug.LogWarning("Unknown choice action: " + choice.action);
                EndDialogue();
            }
        }
    }

    private void HandleFunctionCall(string functionName)
    {
        if (functionName == "JoinParty")
        {
            // We'll add the NPC that started this conversation
            PartyManager pm = PartyManager.Instance;
            if (pm != null && _currentNPC != null)
            {
                // Add to party, but don't create duplicate
                if (!pm.PartyMemberList.Contains(_currentNPC))
                {
                    pm.AddSpecificPartyMember(_currentNPC);
                }
                // If in battle, sets the state to WON
                FindObjectOfType<BattleSystem>()?.SetState(BattleState.WON);
            }
            else
            {
                Debug.LogWarning("PartyManager or _currentNPC is null!");
            }
        }
        else if (functionName == "PacifyEnemy")
        {
            // This triggers the victory logic
            BattleSystem BattleSystemReference = FindObjectOfType<BattleSystem>();
            BattleSystemReference.SetState(BattleState.WON);
        }
        else
        {
            Debug.Log($"Function call not recognized: {functionName}");
        }
    }

    private void ClearChoices()
    {
        for (int i = choicesContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(choicesContainer.GetChild(i).gameObject);
        }
    }
    
    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        _currentEntry = null;
        _currentNPC = null;
        _sentenceIndex = 0;
        ClearChoices();

        // Only resume battle flow if we're in a battle scene
        FindObjectOfType<BattleSystem>()?.SetState(BattleState.READTURNLIST);
    }
}

    /* Called when the player clicks "Join Party".
    private void OnJoinClicked()
    {
        PartyManager PartyManagerReference = FindObjectOfType<PartyManager>();
        // Call the party manager to add the NPC.
        PartyManagerReference.AddSpecificPartyMember(currentNPC);
        EndDialogue();
    }*/