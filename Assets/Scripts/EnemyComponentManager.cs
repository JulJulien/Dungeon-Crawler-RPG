using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyComponentManager : MonoBehaviour
{
    public int MaxTurns;
    public int MinTurns;
    public List<EnemyComponent> AllComponents = new List<EnemyComponent>();
    public List<EnemyComponent> ActiveComponents = new List<EnemyComponent>();
    public List<EnemyComponent> InactiveComponents = new List<EnemyComponent>();
    
    private Enemy enemyReference;


    public void UpdateActiveComponents()
    {
        ActiveComponents.Clear();
        foreach (var component in AllComponents)
        {
            if (component.gameObject.activeSelf && component.CurrentHealth > 0)
            {
                ActiveComponents.Add(component);
            }
        }
    }
}
