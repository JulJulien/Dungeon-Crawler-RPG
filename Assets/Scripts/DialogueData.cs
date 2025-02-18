using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueEntry
{
    public int index;               // Unique row ID
    public string speaker;          // Who is speaking
    public string condition;        // e.g. "NeedHunterInParty"
    public string[] sentences;      // Each piece of text, splitted by ';'
    public List<DialogueChoice> choices;  // The branching choices
}

[System.Serializable]
public class DialogueChoice
{
    public string choiceText;       // What the button says
    public string action;           // Could be "END", "CALL:JoinParty", or an integer "5" to jump to next dialogue entry
}