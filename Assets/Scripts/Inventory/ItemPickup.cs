using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [Tooltip("Name of the item to add to inventory")]
    public string itemName = "DefaultItem";
    
    [Tooltip("Quantity of the item to add")]
    public int quantity = 1;
    
    [Tooltip("Pickup range")]
    public float pickupRadius = 0.5f;

    [Tooltip("Description of the item to add to inventory")]
    public string pickupDescription = "Description";

    [Tooltip("Optional visual effect when item is highlighted")]
    public GameObject highlightEffect;
    
    [Tooltip("Override color for inventory display (if left black, will use sprite color)")]
    public Color itemColor = Color.black;
    
    private bool playerInRange = false;
    private bool canPickup = true;
    private SpriteRenderer spriteRenderer;
    public DescriptionBoxManager descriptionManager;


    private void Start()
    {
        descriptionManager = FindObjectOfType<DescriptionBoxManager>();

        // Ensure we have a circle collider with appropriate size
        CircleCollider2D collider = GetComponent<CircleCollider2D>();
        if (collider == null)
        {
            collider = gameObject.AddComponent<CircleCollider2D>();
        }
        
        collider.radius = pickupRadius;
        collider.isTrigger = true;
        
        // Initialize highlight effect (if any)
        if (highlightEffect != null)
        {
            highlightEffect.SetActive(false);
        }
        
        // Get sprite renderer for color
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Check for E key press to pick up item
        if (playerInRange && canPickup && Input.GetKeyDown(KeyCode.E))
        {
            PickupItem();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player entered the trigger zone
        if (IsPlayer(other.gameObject))
        {
            playerInRange = true;
            
            // Show highlight effect if available
            if (highlightEffect != null)
            {
                highlightEffect.SetActive(true);
            }
            
            // Optional: Display pickup prompt UI here
            Debug.Log($"Press E to pick up {itemName}");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Check if the player exited the trigger zone
        if (IsPlayer(other.gameObject))
        {
            playerInRange = false;
            
            // Hide highlight effect
            if (highlightEffect != null)
            {
                highlightEffect.SetActive(false);
            }
            
            // Optional: Hide pickup prompt UI here
        }
    }

    private bool IsPlayer(GameObject obj)
    {
        // Check if this is the player-controlled character
        return obj.GetComponent<PlayerController>() != null || 
               (PlayerController.Instance != null && 
                PlayerController.Instance.playerCharacter != null && 
                obj == PlayerController.Instance.playerCharacter.gameObject);
    }

    public void PickupItem()
    {
        if (!canPickup) return;
        
        // Add the item to inventory
        if (Inventory.Instance != null)
        {
            // Determine the item color
            Color color = itemColor;
            
            // If color is black (default) and we have a sprite renderer, use sprite color
            if (color == Color.black && spriteRenderer != null)
            {
                color = spriteRenderer.color;
            }
            
            // Add item with color
            Inventory.Instance.AddItem(itemName, quantity, color);

            if (pickupDescription != "")      
            {
                // Show description
                descriptionManager.ShowDescription(pickupDescription, gameObject);
            }
            else
            {
                // Show default description
                descriptionManager.ShowDescription("You found " + quantity + " " + itemName + ".", gameObject);
            }

            
            // Optional: Play pickup sound or animation here
            
            // Disable pickup functionality and destroy after a short delay
            canPickup = false;
            StartCoroutine(DestroyAfterDelay(0.1f));
        }
        else
        {
            Debug.LogError("Inventory instance not found! Make sure Inventory singleton is initialized.");
        }
    }

    private IEnumerator DestroyAfterDelay(float delay)
    {
        // Wait for specified delay
        yield return new WaitForSeconds(delay);
        
        // Destroy the item game object
        Destroy(gameObject);
    }
}
