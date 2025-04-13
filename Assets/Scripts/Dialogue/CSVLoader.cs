#region Imports
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
#endregion

public class CSVLoader : MonoBehaviour
{
    #region Singleton
    public static CSVLoader Instance;
    #endregion

    #region Data Structures
    [System.Serializable]
    public class DialogueCollection
    {
        public string csvFileName;
        public Dictionary<int, List<DialogueEntry>> entries = new Dictionary<int, List<DialogueEntry>>();
    }

    public DialogueCollection mainDialogues = new DialogueCollection();
    public DialogueCollection combatDialogues = new DialogueCollection();
    #endregion

    #region Unity Lifecycle Methods
    private void Awake()
    {
        // Set up singleton instance.
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Initialize file names
        mainDialogues.csvFileName = "dialogues.csv";
        combatDialogues.csvFileName = "combat_dialogues.csv";

        // Load both CSV files
        LoadDialogueCollection(mainDialogues);
        LoadDialogueCollection(combatDialogues);
    }
    #endregion

    #region Public Methods
    // Get dialogue entries with matching index from specific collection
    public List<DialogueEntry> GetDialogueEntries(int index, bool isCombatDialogue = false)
    {
        var collection = isCombatDialogue ? combatDialogues : mainDialogues;
        return collection.entries.TryGetValue(index, out List<DialogueEntry> entries) ? entries : new List<DialogueEntry>();
    }

    // For backwards compatibility - gets first dialogue entry with matching index
    public DialogueEntry GetDialogueEntry(int index, bool isCombatDialogue = false)
    {
        var entries = GetDialogueEntries(index, isCombatDialogue);
        return entries.Count > 0 ? entries[0] : null;
    }
    #endregion

    #region Private Methods
    private void LoadDialogueCollection(DialogueCollection collection)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, collection.csvFileName);
        if (!File.Exists(filePath))
        {
            Debug.LogError($"CSV file not found at: {filePath}");
            return;
        }

        string[] lines = File.ReadAllLines(filePath);

        // Assuming the first row is headers: Index,Speaker,Condition,Dialogue,Choices
        // So we start parsing at i = 1
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line)) continue;

            // Split by comma - may to revisit parsing if data has commas in quotes
            string[] parts = line.Split(',');

            // Safety check - might want exactly 5 columns, or handle variable columns
            if (parts.Length < 4)
            {
                Debug.LogWarning("Skipping invalid row: " + line);
                continue;
            }

            // 1) Index
            int index;
            if (!int.TryParse(parts[0], out index))
            {
                Debug.LogWarning("Invalid Index in row: " + line);
                continue;
            }

            // 2) Speaker
            string speaker = parts[1].Trim();

            // 3) Condition
            string condition = parts[2].Trim();

            // 4) Dialogue
            string dialogueRaw = parts[3].Trim();
            // For safety, if there's no dialogue column, skip
            // if (string.IsNullOrEmpty(dialogueRaw)) continue;

            string[] sentenceArray = dialogueRaw.Split(';');

            // 5) Choices - might not exist if parts.Length < 5
            List<DialogueChoice> choices = new List<DialogueChoice>();
            if (parts.Length >= 5 && !string.IsNullOrWhiteSpace(parts[4]))
            {
                string choicesRaw = parts[4].Trim();
                // Each choice is separated by ';'
                string[] choicesArray = choicesRaw.Split(';');
                foreach (var c in choicesArray)
                {
                    // each choice is "ChoiceText$Action"
                    string[] choiceParts = c.Split('$');
                    if (choiceParts.Length == 2)
                    {
                        DialogueChoice dc = new DialogueChoice();
                        dc.choiceText = choiceParts[0].Trim();
                        dc.action = choiceParts[1].Trim();
                        choices.Add(dc);
                    }
                }
            }

            DialogueEntry entry = new DialogueEntry
            {
                index = index,
                speaker = speaker,
                condition = condition,
                sentences = sentenceArray,
                choices = choices
            };

            // Add entry to the collection
            if (!collection.entries.ContainsKey(index))
            {
                collection.entries.Add(index, new List<DialogueEntry> { entry });
            }
            else
            {
                collection.entries[index].Add(entry);
                // Debug.Log($"Added an additional dialogue entry for index {index} in {collection.csvFileName}.");
            }
        }
    }
    #endregion
}