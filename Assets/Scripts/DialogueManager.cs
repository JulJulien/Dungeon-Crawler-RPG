using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    // Make this a singleton for easy access.
    public static DialogueManager Instance;

    [Header("UI References")]
    public GameObject dialoguePanel; // The panel that holds the dialogue UI.
    public Text dialogueText;        // The text component to show dialogue lines.
    public Button joinButton;        // The button for joining party.
    public Button leaveButton;       // The button for leaving the dialogue.
    public GameObject ChoicesPanel;
    public Button[] choices;

    // Internal dialogue data
    private Queue<string> sentences; // Queue to store dialogue sentences.
    private NPC currentNPC;          // The NPC currently speaking.

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        // Singleton pattern.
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
    void Start()
    {
        sentences = new Queue<string>();
        dialoguePanel.SetActive(false);

        // Hook up button events.
        joinButton.onClick.AddListener(OnJoinClicked);
        leaveButton.onClick.AddListener(OnLeaveClicked);
    }

    /// <summary>
    /// Begin the dialogue sequence.
    /// </summary>
    /// <param name="dialogue">The dialogue data.</param>
    /// <param name="npc">The NPC speaking.</param>
    public void StartDialogue(Dialogue dialogue, NPC npc)
    {
        dialoguePanel.SetActive(true);
        sentences.Clear();
        currentNPC = npc;

        // Enqueue all dialogue sentences.
        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }

        // Show the first sentence.
        DisplayNextSentence();
        // (Optional) Disable player controls here.
    }

    /// <summary>
    /// Display the next sentence in the dialogue queue.
    /// </summary>
    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        string sentence = sentences.Dequeue();
        dialogueText.text = sentence;
    }

    /// <summary>
    /// Ends the dialogue and re-enables normal gameplay.
    /// </summary>
    public void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        // (Optional) Re-enable player controls here.
    }

    // Called when the player clicks "Join Party".
    private void OnJoinClicked()
    {
        PartyManager PartyManagerReference = FindObjectOfType<PartyManager>();
        // Call the party manager to add the NPC.
        PartyManagerReference.AddSpecificPartyMember(currentNPC);
        EndDialogue();
    }

    // Called when the player clicks "Leave".
    private void OnLeaveClicked()
    {
        EndDialogue();
    }

    public void ShowChoices()
    {
        ChoicesPanel.SetActive(true);
    }
    public void HideChoices()
    {
        ChoicesPanel.SetActive(false);
    }
}
