using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleSystem_WON: MonoBehaviour
{
    public void SetDead(NPC enemy)
    {
        Debug.Log("Enemy: " + enemy);
        // Get the original enemy from the overworld scene
        Scene overworldScene = SceneManager.GetSceneByName(OverworldBehavior.LastSceneName);
        SceneManager.SetActiveScene(overworldScene);
        
        // Find the original enemy in the overworld scene
        var originalEnemy = GameManager.GameManagerReference.EnemyObject;
        if (originalEnemy != null)
        {
            var overworldBehavior = originalEnemy.GetComponent<OverworldBehavior>();
            if (overworldBehavior != null)
            {
                overworldBehavior._currentState = OverworldState.DEAD;
                overworldBehavior.SetOverworldState(OverworldState.DEAD);
                Debug.Log($"Set {enemy.Name} state to DEAD in overworld");
            }
        }
    }
}
