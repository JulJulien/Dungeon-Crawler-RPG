using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    #region Singleton
    public static Inventory Instance { get; private set; }

    private void Awake()
    {
        // Implement singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    #endregion

    // Dictionary to store items with quantity
    private Dictionary<string, int> items = new Dictionary<string, int>();
    
    // List to track the order items were acquired
    private List<string> itemsOrder = new List<string>();
    
    // Dictionary to store item colors
    private Dictionary<string, Color> itemColors = new Dictionary<string, Color>();

    // Event to notify UI of inventory changes
    public delegate void OnInventoryChanged();
    public event OnInventoryChanged onInventoryChanged;

    /// <summary>
    /// Add an item to the inventory
    /// </summary>
    /// <param name="itemName">Name of the item to add</param>
    /// <param name="quantity">Quantity to add (default: 1)</param>
    /// <param name="itemColor">Color of the item (optional)</param>
    public void AddItem(string itemName, int quantity = 1, Color? itemColor = null)
    {
        if (string.IsNullOrEmpty(itemName))
            return;

        if (items.ContainsKey(itemName))
        {
            items[itemName] += quantity;
        }
        else
        {
            items.Add(itemName, quantity);
            itemsOrder.Add(itemName);
            
            // Set item color if provided
            if (itemColor.HasValue)
            {
                SetItemColor(itemName, itemColor.Value);
            }
        }
        
        Debug.Log($"Added {quantity} {itemName}(s) to inventory");
        
        // Notify UI of inventory change
        onInventoryChanged?.Invoke();
    }

    /// <summary>
    /// Remove an item from the inventory
    /// </summary>
    /// <param name="itemName">Name of the item to remove</param>
    /// <param name="quantity">Quantity to remove (default: 1)</param>
    /// <returns>True if removed successfully, false otherwise</returns>
    public bool RemoveItem(string itemName, int quantity = 1)
    {
        if (string.IsNullOrEmpty(itemName) || !items.ContainsKey(itemName))
            return false;

        items[itemName] -= quantity;
        
        if (items[itemName] <= 0)
        {
            items.Remove(itemName);
            itemsOrder.Remove(itemName);
            itemColors.Remove(itemName);
        }
        
        Debug.Log($"Removed {quantity} {itemName}(s) from inventory");
        
        // Notify UI of inventory change
        onInventoryChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Check if an item exists in the inventory
    /// </summary>
    /// <param name="itemName">Name of the item to check</param>
    /// <param name="minQuantity">Minimum quantity required (default: 1)</param>
    /// <returns>True if the item exists with at least the minimum quantity</returns>
    public bool HasItem(string itemName, int minQuantity = 1)
    {
        return items.ContainsKey(itemName) && items[itemName] >= minQuantity;
    }

    /// <summary>
    /// Get the quantity of an item in the inventory
    /// </summary>
    /// <param name="itemName">Name of the item to check</param>
    /// <returns>Quantity of the item (0 if not found)</returns>
    public int GetItemQuantity(string itemName)
    {
        return items.ContainsKey(itemName) ? items[itemName] : 0;
    }

    /// <summary>
    /// Get all items in the inventory
    /// </summary>
    /// <returns>Dictionary of all items and their quantities</returns>
    public Dictionary<string, int> GetAllItems()
    {
        return new Dictionary<string, int>(items);
    }
    
    /// <summary>
    /// Get the items in the order they were acquired
    /// </summary>
    /// <returns>List of item names in acquisition order</returns>
    public List<string> GetItemsInOrder()
    {
        return new List<string>(itemsOrder);
    }
    
    /// <summary>
    /// Set the color for an item
    /// </summary>
    /// <param name="itemName">Name of the item</param>
    /// <param name="color">Color to set</param>
    public void SetItemColor(string itemName, Color color)
    {
        if (itemColors.ContainsKey(itemName))
        {
            itemColors[itemName] = color;
        }
        else
        {
            itemColors.Add(itemName, color);
        }
    }
    
    /// <summary>
    /// Get the color for an item
    /// </summary>
    /// <param name="itemName">Name of the item</param>
    /// <returns>Color of the item (black if not set)</returns>
    public Color GetItemColor(string itemName)
    {
        return itemColors.ContainsKey(itemName) ? itemColors[itemName] : Color.black;
    }
}
