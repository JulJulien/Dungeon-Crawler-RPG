using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CSVLoader : MonoBehaviour
{
    public static CSVLoader Instance;

    public string csvFileName = "dialogues.csv";
    // Dictionary to map NPC names (first column) to Dialogue data.
    public Dictionary<string, Dialogue> dialoguesDictionary = new Dictionary<string, Dialogue>();

    private void Awake()
    {
        // Set up singleton instance.
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        LoadCSV();
    }

    void LoadCSV()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, csvFileName);
        Debug.Log("StreamingAssets Path: " + Application.streamingAssetsPath);
        if (File.Exists(filePath))
        {
            string[] data = File.ReadAllLines(filePath);
            // Assuming the first row contains headers.
            for (int i = 1; i < data.Length; i++)
            {
                // Expected CSV format: npcName,sentence1,sentence2,...
                string[] parts = data[i].Split(',');
                if (parts.Length < 2)
                    continue; // Skip if there aren’t enough columns.

                Dialogue dialogue = new Dialogue
                {
                    npcName = parts[0],
                    sentences = new string[parts.Length - 1]
                };

                for (int j = 1; j < parts.Length; j++)
                {
                    dialogue.sentences[j - 1] = parts[j];
                }

                // Add to dictionary using the npcName as key.
                if (!dialoguesDictionary.ContainsKey(dialogue.npcName))
                    dialoguesDictionary.Add(dialogue.npcName, dialogue);
                else
                    Debug.LogWarning($"Duplicate dialogue entry for {dialogue.npcName} found.");
            }
        }
        else
        {
            Debug.LogError("CSV file not found at: " + filePath);
        }
    }
}