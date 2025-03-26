using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text.RegularExpressions;
using System;

public class GameFlags : MonoBehaviour
{
    #region Singleton and Initialization
    public static GameFlags Instance;

    // Dictionary to store all game flags
    private Dictionary<string, bool> flags = new Dictionary<string, bool>();
    
    // Track enemies defeated in combat
    private HashSet<string> defeatedEnemies = new HashSet<string>();
    
    // Track enemies resolved through dialogue
    private HashSet<string> resolvedNpcs = new HashSet<string>();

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
        // Initialize all manually added flags here
        // flags["etc"] = false; 
        // Add more flags as needed
    }
    #endregion

    #region Basic Flag Operations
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
    #endregion
    
    #region Enemy and NPC Status Tracking
    // Methods to track defeated enemies (through combat)
    public void MarkEnemyAsDefeated(string enemyName)
    {
        if (!string.IsNullOrEmpty(enemyName))
        {
            defeatedEnemies.Add(enemyName);
            Debug.Log($"Marked enemy as defeated in combat: {enemyName}");
        }
    }
    
    public bool IsEnemyDefeated(string enemyName)
    {
        return !string.IsNullOrEmpty(enemyName) && defeatedEnemies.Contains(enemyName);
    }
    
    // Methods to track NPCs resolved through dialogue
    public void MarkNpcAsResolved(string npcName)
    {
        if (!string.IsNullOrEmpty(npcName))
        {
            resolvedNpcs.Add(npcName);
            Debug.Log($"Marked NPC as resolved through dialogue: {npcName}");
        }
    }
    
    public bool IsNpcResolved(string npcName)
    {
        return !string.IsNullOrEmpty(npcName) && resolvedNpcs.Contains(npcName);
    }
    
    // Check if an NPC is either defeated in combat or joined through dialogue
    public bool IsNpcResolvedEither(string npcName)
    {
        // Check if in either set or in the party
        bool inSets = IsEnemyDefeated(npcName) || IsNpcResolved(npcName);
        
        // Also check if joined party
        bool inParty = false;
        if (PartyManager.Instance != null)
        {
            inParty = PartyManager.Instance.PartyMemberList.Any(member => member.Name == npcName);
        }
        
        return inSets || inParty;
    }
    #endregion

    #region Condition Evaluation System
    // Helper method to evaluate complex conditions with support for && (AND), || (OR), ! (NOT), and parentheses
    public bool EvaluateCondition(string condition)
    {
        if (string.IsNullOrEmpty(condition)) return true;
        
        try
        {
            return EvaluateExpression(condition);
        }
        catch (Exception e)
        {
            Debug.LogError($"Error evaluating condition '{condition}': {e.Message}");
            return false;
        }
    }

    private bool EvaluateExpression(string expression)
    {
        expression = expression.Trim();
        
        if (string.IsNullOrEmpty(expression))
            return true;

        // Handle parentheses first by evaluating innermost expressions
        int openParenIndex = expression.LastIndexOf('(');
        if (openParenIndex >= 0)
        {
            int closeParenIndex = expression.IndexOf(')', openParenIndex);
            if (closeParenIndex < 0)
                throw new Exception("Mismatched parentheses");
            
            // Extract and evaluate the expression inside parentheses
            string innerExpression = expression.Substring(openParenIndex + 1, closeParenIndex - openParenIndex - 1);
            bool innerResult = EvaluateExpression(innerExpression);
            
            // Replace the parenthesized expression with its result
            string resultText = innerResult ? "true" : "false";
            string newExpression = expression.Substring(0, openParenIndex) + resultText + expression.Substring(closeParenIndex + 1);
            
            // Evaluate the new expression
            return EvaluateExpression(newExpression);
        }

        // Handle OR operations
        if (expression.Contains("||"))
        {
            string[] orParts = SplitExpressionByOperator(expression, "||");
            foreach (string part in orParts)
            {
                if (EvaluateExpression(part))
                    return true;
            }
            return false;
        }

        // Handle AND operations
        if (expression.Contains("&&"))
        {
            string[] andParts = SplitExpressionByOperator(expression, "&&");
            foreach (string part in andParts)
            {
                if (!EvaluateExpression(part))
                    return false;
            }
            return true;
        }

        // Also handle single & for backward compatibility
        if (expression.Contains("&") && !expression.Contains("&&"))
        {
            string[] andParts = SplitExpressionByOperator(expression, "&");
            foreach (string part in andParts)
            {
                if (!EvaluateExpression(part))
                    return false;
            }
            return true;
        }

        // Handle NOT operation
        if (expression.StartsWith("!") && expression.Length > 1)
        {
            return !EvaluateExpression(expression.Substring(1));
        }

        // Handle 'true' and 'false' literals (from parentheses substitution)
        if (expression == "true") return true;
        if (expression == "false") return false;
    #endregion

    #region Special Condition Handlers
        // Handle special conditions
        if (expression.StartsWith("PLAYER_IS:"))
        {
            string requiredCharacter = expression.Substring("PLAYER_IS:".Length).Trim();
            if (PlayerController.Instance != null && PlayerController.Instance.playerCharacter != null)
            {
                return PlayerController.Instance.playerCharacter.Name == requiredCharacter;
            }
            return false;
        }
        
        if (expression.StartsWith("PLAYER_NOT:"))
        {
            string excludedCharacter = expression.Substring("PLAYER_NOT:".Length).Trim();
            if (PlayerController.Instance != null && PlayerController.Instance.playerCharacter != null)
            {
                return PlayerController.Instance.playerCharacter.Name != excludedCharacter;
            }
            return true; // If no player character, then it's not the excluded one
        }

        // Check if a character has joined the party
        if (expression.StartsWith("JOINED:"))
        {
            string characterName = expression.Substring("JOINED:".Length).Trim();
            
            // First check if this character is the player
            if (PlayerController.Instance != null && 
                PlayerController.Instance.playerCharacter != null && 
                PlayerController.Instance.playerCharacter.Name == characterName)
            {
                return true; // The player is always considered "joined"
            }
            
            // Then check the party
            if (PartyManager.Instance != null)
            {
                return PartyManager.Instance.PartyMemberList.Any(member => member.Name == characterName);
            }
            return false;
        }
        
        // Check if an enemy has been defeated in combat
        if (expression.StartsWith("DEFEATED:"))
        {
            string enemyName = expression.Substring("DEFEATED:".Length).Trim();
            return IsEnemyDefeated(enemyName);
        }
        
        // Check if an NPC has been resolved (either joined party or defeated)
        if (expression.StartsWith("RESOLVED:"))
        {
            string npcName = expression.Substring("RESOLVED:".Length).Trim();
            return IsNpcResolvedEither(npcName);
        }

        // Check if player has a specific item in inventory
        if (expression.StartsWith("HAS:"))
        {
            string itemName = expression.Substring("HAS:".Length).Trim();
            if (Inventory.Instance != null)
            {
                return Inventory.Instance.HasItem(itemName);
            }
            return false;
        }

        // Fall back to simple flag checking
        return GetFlag(expression);
    }
    #endregion

    #region Helper Methods
    private string[] SplitExpressionByOperator(string expression, string op)
    {
        // This handles splitting by operators while respecting nested expressions
        List<string> parts = new List<string>();
        int startIndex = 0;
        int parenLevel = 0;
        
        for (int i = 0; i < expression.Length; i++)
        {
            if (expression[i] == '(')
            {
                parenLevel++;
            }
            else if (expression[i] == ')')
            {
                parenLevel--;
            }
            else if (parenLevel == 0 && i + op.Length <= expression.Length && expression.Substring(i, op.Length) == op)
            {
                parts.Add(expression.Substring(startIndex, i - startIndex).Trim());
                startIndex = i + op.Length;
                i = startIndex - 1; // Adjust i for the next iteration
            }
        }
        
        // Add the last part
        parts.Add(expression.Substring(startIndex).Trim());
        return parts.ToArray();
    }
    #endregion
}