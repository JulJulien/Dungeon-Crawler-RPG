using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueDot : MonoBehaviour
{
    // Dialouge Dot will be accessible during Combat and all other scenes.
    void Awake(){DontDestroyOnLoad(this.gameObject);}
    public GameObject dialoguePanel;

    public Text dialogueText;

    // The text that will appear in dialogue box
    [TextArea]
    public string dialogueContent = "Hello! This is my test dialogue.";

    private bool isDialogueActive = false;

    // Start is called before the first frame update
    void Start()
    {
        // Ensure the dialogue panel is hidden at the start
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // This is just an example approach � you can do it via collisions or triggers
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleDialogue();
            Debug.Log("ToggleDialouge()");        }
    }
    void ToggleDialogue()
    {
        if (dialoguePanel != null && dialogueText != null)
        {
            isDialogueActive = !isDialogueActive;
            dialoguePanel.SetActive(isDialogueActive);

            if (isDialogueActive)
            {
                dialogueText.text = dialogueContent;
            }
        }
    }
}
