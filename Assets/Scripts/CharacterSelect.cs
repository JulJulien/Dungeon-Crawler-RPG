using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class CharacterSelect : MonoBehaviour
{
    PlayerController playerController;
    PartyManager partyManager;
    public NPC Girl;
    public NPC Hunter;
    public NPC Man;
    public NPC Clown;

    private void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        partyManager = FindObjectOfType<PartyManager>();

    }

    public void SelectCharacter(NPC playerNPC){
        playerController.TakeControlOfNPC(playerNPC);
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            SelectCharacter(Girl);
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            Debug.Log("Hunter selected");
            SelectCharacter(Hunter);
            Debug.Log("Hunter selected");
        }
        if (Input.GetKeyDown(KeyCode.J))
        {
            SelectCharacter(Man);     
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            SelectCharacter(Clown);
        }
    }   
}   

    
