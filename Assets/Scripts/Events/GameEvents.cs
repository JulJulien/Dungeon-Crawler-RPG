using System;

/// <summary>
/// Static event system for broadcasting global gameplay state changes across systems.
/// </summary>
public static class GameEvents
{
    #region Events
    /// <summary>
    /// Event triggered when dialogue interaction begins.
    /// </summary>
    public static event Action OnDialogueStarted;
    
    /// <summary>
    /// Event triggered when dialogue interaction ends.
    /// </summary>
    public static event Action OnDialogueEnded;
    
    /// <summary>
    /// Event triggered when combat begins.
    /// </summary>
    public static event Action OnCombatStarted;
    
    /// <summary>
    /// Event triggered when combat ends.
    /// </summary>
    public static event Action OnCombatEnded;

    public static event Action OnDescriptionStarted;

    public static event Action OnDescriptionEnded;

    /// <summary>
    /// Event triggered when the inventory contents change.
    /// </summary>
    public static event Action OnInventoryChanged;
    #endregion

    #region State Properties
    /// <summary>
    /// Indicates whether the game is currently in a dialogue state.
    /// </summary>
    public static bool IsInDialogue { get; private set; }

    /// <summary>
    /// Indicates whether the game is currently in a combat state.
    /// </summary>
    public static bool IsInCombat { get; private set; }

    public static bool IsInDescription { get; private set; }
    #endregion

    #region Event Raising Methods
    /// <summary>
    /// Raises the OnDialogueStarted event and updates dialogue state.
    /// </summary>
    public static void RaiseDialogueStarted()
    {
        IsInDialogue = true;
        OnDialogueStarted?.Invoke();
    }

    /// <summary>
    /// Raises the OnDialogueEnded event and updates dialogue state.
    /// </summary>
    public static void RaiseDialogueEnded()
    {
        IsInDialogue = false; 
        OnDialogueEnded?.Invoke();
    }

    /// <summary>
    /// Raises the OnCombatStarted event and updates combat state.
    /// </summary>
    public static void RaiseCombatStarted()
    {
        IsInCombat = true;
        OnCombatStarted?.Invoke();
    }

    /// <summary>
    /// Raises the OnCombatEnded event and updates combat state.
    /// </summary>
    public static void RaiseCombatEnded()
    {
        IsInCombat = false;
        OnCombatEnded?.Invoke();
    }

    public static void RaiseDescriptionStarted()
    {
        IsInDescription = true;
        OnDescriptionStarted?.Invoke();
    }

    public static void RaiseDescriptionEnded()
    {
        IsInDescription = false;
        OnDescriptionEnded?.Invoke();
    }
    
    /// <summary>
    /// Raises the OnInventoryChanged event.
    /// </summary>
    public static void RaiseInventoryChanged()
    {
        OnInventoryChanged?.Invoke();
    }
    #endregion
}
