using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Tooltip("Panel containing the inventory UI")]
    public GameObject inventoryPanel;
    
    [Tooltip("Reference to the Text displaying player name")]
    public TextMeshProUGUI playerText;
    
    [Tooltip("Reference to the Text displaying inventory items")]
    public TextMeshProUGUI inventoryText;
    
    [Tooltip("Key to toggle inventory visibility")]
    public KeyCode toggleKey = KeyCode.I;
    
    // Track game state
    private bool isOverworld = true;
    private bool isDialogueActive = false;
    private bool isBattleActive = false;
    
    private void Start()
    {
        // Hide inventory panel at start
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
        
        // Subscribe to inventory changes
        if (Inventory.Instance != null)
        {
            Inventory.Instance.onInventoryChanged += UpdateInventoryUI;
        }
        else
        {
            Debug.LogError("Inventory instance not found!");
        }
    }
    
    private void OnEnable()
    {
        // Subscribe to events for dialogue and battle systems if they exist
        // Example: DialogueManager.OnDialogueStarted += SetDialogueActive;
        // Example: BattleManager.OnBattleStarted += SetBattleActive;
    }
    
    private void OnDisable()
    {
        // Unsubscribe from events
        if (Inventory.Instance != null)
        {
            Inventory.Instance.onInventoryChanged -= UpdateInventoryUI;
        }
        
        // Example: DialogueManager.OnDialogueStarted -= SetDialogueActive;
        // Example: BattleManager.OnBattleStarted -= SetBattleActive;
    }
    
    private void Update()
    {
        // Check for toggle key press
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleInventory();
        }
    }
    
    public void SetDialogueActive(bool active)
    {
        isDialogueActive = active;
        
        // Hide inventory if dialogue becomes active
        if (active && inventoryPanel != null && inventoryPanel.activeSelf)
        {
            inventoryPanel.SetActive(false);
        }
    }
    
    public void SetBattleActive(bool active)
    {
        isBattleActive = active;
        
        // Hide inventory if battle becomes active
        if (active && inventoryPanel != null && inventoryPanel.activeSelf)
        {
            inventoryPanel.SetActive(false);
        }
    }
    
    public void ToggleInventory()
    {
        // Only toggle inventory in overworld (not during dialogue or battle)
        if (isOverworld && !isDialogueActive && !isBattleActive)
        {
            if (inventoryPanel != null)
            {
                bool newState = !inventoryPanel.activeSelf;
                inventoryPanel.SetActive(newState);
                
                if (newState)
                {
                    UpdateInventoryUI();
                }
            }
        }
    }
    
    public void UpdateInventoryUI()
    {
        // Update player name
        UpdatePlayerNameText();
        
        // Update inventory items
        UpdateInventoryItemsText();
    }
    
    private void UpdatePlayerNameText()
    {
        if (playerText != null && PlayerController.Instance != null && PlayerController.Instance.playerCharacter != null)
        {
            string playerName = PlayerController.Instance.playerCharacter.Name;
            playerText.text = $"{playerName}'s Backpack";
        }
        else if (playerText != null)
        {
            playerText.text = "Inventory";
        }
    }
    
    private void UpdateInventoryItemsText()
    {
        if (inventoryText == null || Inventory.Instance == null)
            return;
        
        string inventoryString = "";
        List<string> itemsOrder = Inventory.Instance.GetItemsInOrder();
        Dictionary<string, int> items = Inventory.Instance.GetAllItems();
        
        // Check if inventory is empty
        if (itemsOrder.Count == 0)
        {
            inventoryText.text = "Empty";
            return;
        }
        
        // Build inventory string in order of acquisition
        for (int i = 0; i < itemsOrder.Count; i++)
        {
            string itemName = itemsOrder[i];
            
            // Skip if item is no longer in inventory
            if (!items.ContainsKey(itemName))
                continue;
            
            int quantity = items[itemName];
            
            // Get item color
            Color itemColor = Inventory.Instance.GetItemColor(itemName);
            
            // Format item entry with color
            string colorHex = ColorUtility.ToHtmlStringRGB(itemColor);
            inventoryString += $"<color=#{colorHex}>{itemName} x {quantity}</color>\n";
        }
        
        inventoryText.text = inventoryString;
    }
}
