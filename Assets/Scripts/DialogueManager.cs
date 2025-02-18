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
    public GameObject clickToContinueText; // A small UI "Press Space to Continue"
    public GameObject choiceButtonPrefab;  // Prefab for a choice button
    public Transform choicesContainer;     // Parent transform for dynamically generated buttons

    private Dictionary<int, DialogueEntry> _entries; // from CSVLoader

    private NPC _currentNPC;                   // the NPC who triggered the dialogue
    private DialogueEntry _currentEntry;       // the current CSV line data
    private int _sentenceIndex;
    private bool _endingSoon;

    private void Awake()
    {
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
        // Grab the loaded dictionary from CSVLoader
        _entries = CSVLoader.Instance.dialogueEntries;

        dialoguePanel.SetActive(false);
        clickToContinueText.SetActive(false);
    }

    private void Update()
    {
        // If dialogue is active, check for inputs to advance
        if (dialoguePanel.activeSelf)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape))
            {
                OnClickOrPressToContinue();
            }
        }
    }

    /*/// <summary>
    /// Picks the appropriate dialogue line for a given speaker, 
    /// based on which row's condition is currently satisfied.
    /// If multiple lines are valid, picks the first it finds.
    /// </summary>
    public void StartDialogueBySpeaker(string speakerName, NPC npc)
    {
        DialogueEntry validEntry = null;

        // Search all entries for ones that match this speaker
        foreach (var kvp in _entries)
        {
            DialogueEntry entry = kvp.Value;

            // Must match the speaker (case sensitive or insensitive as you prefer)
            if (entry.speaker == speakerName)
            {
                // Check if condition is met
                if (IsConditionMet(entry.condition))
                {
                    validEntry = entry;
                    break; 
                    // or you might keep searching to find a "best match"
                }
            }
        }

        if (validEntry != null)
        {
            // We found an entry that meets its condition
            StartDialogue(validEntry.index, npc);
        }
        else
        {
            Debug.LogWarning($"No valid dialogue found for speaker '{speakerName}' under current conditions.");
        }
    }*/

    // Condition check (unchanged)
    private bool IsConditionMet(string condition)
    {
        // e.g. "hunterJoined" or "!hunterJoined"
        // parse it 
        if (string.IsNullOrEmpty(condition)) return true; // no condition means always valid
    
        if (condition.StartsWith("!"))
        {
            // remove '!' and check false
            string boolName = condition.Substring(1);
            if (boolName == "hunterJoined")
                return !GameFlags.Instance.hunterJoined;
            // else if (boolName == "someOtherFlag") ...
        }
        else 
        {
            // condition is "hunterJoined"
            if (condition == "hunterJoined")
                return GameFlags.Instance.hunterJoined;
            // etc...
        }
    
        return false; // if we can't parse, treat as false
    }

    /// <summary>
    /// Start the dialogue by ID, for a given NPC.
    /// </summary>
    public void StartDialogue(int dialogueID, NPC npc)
    {
        if (!_entries.ContainsKey(dialogueID))
        {
            Debug.LogWarning($"Dialogue ID {dialogueID} not found!");
            return;
        }

        // Store references
        _currentEntry = _entries[dialogueID];
        _currentNPC = npc;
        _sentenceIndex = 0;
        _endingSoon = false;

        // Check if the condition is satisfied. (Empty condition => always true.)
        if (!IsConditionMet(_currentEntry.condition))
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

        DisplayCurrentSentence();
    }

    private void DisplayCurrentSentence()
    {
        ClearChoices();

        if (_sentenceIndex < _currentEntry.sentences.Length)
        {
            // Show the next sentence
            dialogueText.text = _currentEntry.sentences[_sentenceIndex].Trim();
            _sentenceIndex++;
        }
        else
        {
            // No more sentences in this entry, check for choices
            if (_currentEntry.choices != null && _currentEntry.choices.Count > 0)
            {
                GenerateChoiceButtons(_currentEntry.choices);
            }
            else
            {
                // No choices => next click ends dialogue
                clickToContinueText.SetActive(true);
                _endingSoon = true;
            }
        }
    }

    private void OnClickOrPressToContinue()
    {
        // If we're already waiting to end, then end
        if (_endingSoon)
        {
            EndDialogue();
            return;
        }

        // Otherwise display next sentence
        DisplayCurrentSentence();
    }

    private void GenerateChoiceButtons(List<DialogueChoice> choices)
    {
        foreach (var choice in choices)
        {
            GameObject btnObj = Instantiate(choiceButtonPrefab, choicesContainer);
            Button btn = btnObj.GetComponent<Button>();
            Text btnText = btnObj.GetComponentInChildren<Text>();
            if (btnText != null)
            {
                btnText.text = choice.choiceText;
            }

            btn.onClick.AddListener(() => OnChoiceSelected(choice));
        }
    }

    private void ClearChoices()
    {
        for (int i = choicesContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(choicesContainer.GetChild(i).gameObject);
        }
    }

    private void OnChoiceSelected(DialogueChoice choice)
    {
        Debug.Log("OnChoiceSelected called for choice: " + choice.choiceText);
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
            int nextID;
            if (int.TryParse(choice.action, out nextID))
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
                pm.AddSpecificPartyMember(_currentNPC);
            }
            else
            {
                Debug.LogWarning("PartyManager or _currentNPC is null!");
            }
        }
        else
        {
            Debug.Log($"Function call not recognized: {functionName}");
        }
    }

    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        _currentEntry = null;
        _currentNPC = null;
        _sentenceIndex = 0;
        _endingSoon = false;
        ClearChoices();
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