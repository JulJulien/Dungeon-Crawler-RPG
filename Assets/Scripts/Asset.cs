using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asset : MonoBehaviour
{
    [TextArea(3, 10)] // Makes the description field bigger in the inspector
    public string description;
    private bool isInRange = false;
    private DescriptionBoxManager descriptionBox;

    void Start()
    {
        // Find the DescriptionBoxManager in the scene
        descriptionBox = FindObjectOfType<DescriptionBoxManager>();
    }

    // Capsule Collider 2D trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isInRange = true;
        }
    }

    // Capsule Collider 2D trigger
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isInRange = false;
        }
    }

    void Update()   
    {
        // Check for E key press when in range
        if (isInRange && Input.GetKeyDown(KeyCode.E) && !string.IsNullOrEmpty(description))
        {
            descriptionBox.ShowDescription(description, gameObject);
        }
    }
}
