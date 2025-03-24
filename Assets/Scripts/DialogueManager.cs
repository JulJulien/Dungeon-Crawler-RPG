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

    private Dictionary<int, DialogueEntry> _entries => _isCombatDialogue 
        ? CSVLoader.Instance.combatDialogues.entries 
        : CSVLoader.Instance.mainDialogues.entries;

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
    /// Picks the appropriate dialogue line for a given speaker, 
    /// based on which row's condition is currently satisfied.
    /// If multiple lines are valid, picks the first it finds.
    /// </summary>
    public void StartDialogueBySpeaker(string speakerName, NPC npc, bool isCombatDialogue = false)
    {
        _isCombatDialogue = isCombatDialogue;
        DialogueEntry validEntry = null;
        int highestPriority = -1;

        var collection = isCombatDialogue ? CSVLoader.Instance.combatDialogues : CSVLoader.Instance.mainDialogues;

        // Store reference to player-controlled NPC
         _playerNPC = PlayerController.Instance?.playerCharacter;

        // Search all entries for ones that match this speaker
        foreach (var kvp in collection.entries)
        {
            DialogueEntry entry = kvp.Value;
            if (entry.speaker == speakerName)
            {
                // Check if condition is met
                if (GameFlags.Instance.EvaluateCondition(entry.condition))
                {
                    // Prioritize entries with conditions over those without
                    int currentPriority = !string.IsNullOrEmpty(entry.condition) ? 1 : 0;
                    if (currentPriority > highestPriority)
                    {
                        validEntry = entry;
                        highestPriority = currentPriority;
                    }
                }
            }
        }

        if (validEntry != null)
        {
            StartDialogue(validEntry.index, npc);
        }
        else
        {
            Debug.LogWarning($"No valid dialogue found for speaker '{speakerName}' under current conditions.");
            StartDialogue(npc.dialogueID, npc); // Fallback to default dialogue
        }
    }

    /// <summary>
    /// Start the dialogue by ID, for a given NPC.
    /// </summary>
    public void StartDialogue(int dialogueID, NPC npc)
    {
        var entry = CSVLoader.Instance.GetDialogueEntry(dialogueID, _isCombatDialogue);
        if (entry == null)
        {
            Debug.LogWarning($"Dialogue ID {dialogueID} not found!");
            return;
        }

        // Store references
        _currentEntry = entry;
        _currentNPC = npc;
        _sentenceIndex = 0;

        // Check if the condition is satisfied.
        if (!GameFlags.Instance.EvaluateCondition(_currentEntry.condition))
        {
            Debug.LogWarning($"Condition not met for Dialogue ID {dialogueID}: {_currentEntry.condition}");
            EndDialogue();
            return;
        }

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
                StartDialogue(nextID, _currentNPC);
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