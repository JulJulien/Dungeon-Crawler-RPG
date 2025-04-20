using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DescriptionBoxManager : MonoBehaviour
{
    public TextMeshProUGUI descriptionText;
    public GameObject continueText;
    public GameObject descriptionBox;
    private string[] descriptionSegments;
    private int currentSegment = 0;
    private bool isDisplayingDescription = false;
    private GameObject currentAsset;

    void Start()
    {
        // Ensure description box is hidden at start
        descriptionBox.SetActive(false);
        if (continueText != null)
            continueText.SetActive(false);
    }

    void Update()
    {
        // Check for space bar press to continue text
        if (isDisplayingDescription && Input.GetKeyDown(KeyCode.Space))
        {
            DisplayNextSegment();
        }
    }

    public void ShowDescription(string description, GameObject asset)
    {
        GameEvents.RaiseDescriptionStarted();
        // Split the description into segments by semicolon
        descriptionSegments = description.Split(';');
        currentSegment = 0;
        currentAsset = asset;
        isDisplayingDescription = true;

        // Show the description box
        descriptionBox.SetActive(true);
        
        // Display the first segment
        DisplayNextSegment();
    }

    private void DisplayNextSegment()
    {
        if (currentSegment < descriptionSegments.Length)
        {
            // Display current segment
            descriptionText.text = descriptionSegments[currentSegment].Trim();
            
            // Show/hide continue text based on whether there are more segments
            if (continueText != null)
                continueText.SetActive(currentSegment < descriptionSegments.Length - 1);
            
            currentSegment++;
        }
        else
        {
            // No more segments, close the description box
            CloseDescription();
        }
    }

    private void CloseDescription()
    {
        descriptionBox.SetActive(false);
        isDisplayingDescription = false;
        currentSegment = 0;
        currentAsset = null;
        descriptionText.text = "";
        GameEvents.RaiseDescriptionEnded();
    }
}
  