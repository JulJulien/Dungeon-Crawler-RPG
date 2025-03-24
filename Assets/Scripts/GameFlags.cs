using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameFlags : MonoBehaviour
{
    public static GameFlags Instance;

    // Dictionary to store all game flags
    private Dictionary<string, bool> flags = new Dictionary<string, bool>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeFlags();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeFlags()
    {
        // Initialize all possible flags here
        flags["hunterJoined"] = false;
        flags["needlesResolved"] = false;
        // Add more flags as needed
    }

    public bool GetFlag(string flagName)
    {
        return flags.ContainsKey(flagName) && flags[flagName];
    }

    public void SetFlag(string flagName, bool value)
    {
        if (flags.ContainsKey(flagName))
            flags[flagName] = value;
        else
            Debug.LogWarning($"Attempting to set undefined flag: {flagName}");
    }

    // Helper method to evaluate complex conditions
    public bool EvaluateCondition(string condition)
    {
        if (string.IsNullOrEmpty(condition)) return true;
        
        // Special handling for player-character specific conditions
        if (condition.StartsWith("PLAYER_IS:"))
        {
            string requiredCharacter = condition.Substring("PLAYER_IS:".Length).Trim();
            if (PlayerController.Instance != null && PlayerController.Instance.playerCharacter != null)
            {
                return PlayerController.Instance.playerCharacter.Name == requiredCharacter;
            }
            return false;
        }
 
        if (condition.StartsWith("PLAYER_NOT:"))
        {
            string excludedCharacter = condition.Substring("PLAYER_NOT:".Length).Trim();
            if (PlayerController.Instance != null && PlayerController.Instance.playerCharacter != null)
            {
                return PlayerController.Instance.playerCharacter.Name != excludedCharacter;
            }
            return true; // If no player character, then it's not the excluded one
        }

        // Split complex conditions (to support AND/OR operations)
        string[] conditions = condition.Split('&');
        
        foreach (string singleCondition in conditions)
        {
            string trimmedCondition = singleCondition.Trim();
            bool isNegated = trimmedCondition.StartsWith("!");
            
            string flagName = isNegated ? trimmedCondition.Substring(1) : trimmedCondition;
            bool flagValue = GetFlag(flagName);
            
            if (isNegated ? flagValue : !flagValue)
                return false;
        }
        
        return true;
    }
}