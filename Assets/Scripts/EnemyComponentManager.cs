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


    // Honestly AI wrote all of this stuff in the Awake() function and None of it works and im probably not even gonna use any of it.
    // The goal is to automatically fill out the Lists but instead ive been filling them out in the inspector manually.
    // It doesnt really make sense to do it automatically now that I think about it. Theres no way of knowing which body parts should be active or inactive.
    // Only I could know.
    // Still I will leave this all here anyway because it looks important even tho none of it works or is used.
    // :P






   /*
    private void Awake()
    {
        // Get the Enemy component reference
        enemyReference = GetComponent<Enemy>();
        if (enemyReference == null)
        {
            Debug.LogError($"Enemy component not found on {gameObject.name}!");
            return;
        }

        // Get the ComponentContainer from the instantiated prefab
        Transform componentContainer = transform.Find("Component Container");
        if (componentContainer == null)
        {
            Debug.LogError($"Component Container not found in {gameObject.name}! Make sure your enemy prefab has a child GameObject named 'ComponentContainer'");
            return;
        }

        // Initialize lists to prevent null reference
        AllComponents = new List<EnemyComponent>();
        ActiveComponents = new List<EnemyComponent>();
        InactiveComponents = new List<EnemyComponent>();

        // Get ALL EnemyComponent components from the instantiated prefab
        EnemyComponent[] components = componentContainer.GetComponentsInChildren<EnemyComponent>(true);
        if (components.Length == 0)
        {
            Debug.LogWarning($"No EnemyComponents found in {gameObject.name}'s ComponentContainer!");
            return;
        }

        Debug.Log($"Found {components.Length} components in {gameObject.name}");

        // Add all components to their respective lists
        foreach (EnemyComponent component in components)
        {
            if (component == null) continue;

            // Add to AllComponents list
            AllComponents.Add(component);
            
            // Add to either Active or Inactive list based on hierarchy state
            if (component.gameObject.activeInHierarchy)
            {
                ActiveComponents.Add(component);
                Debug.Log($"Added active component: {component.Name}");
            }
            else
            {
                InactiveComponents.Add(component);
                Debug.Log($"Added inactive component: {component.Name} (disabled in scene)");
            }
        }

        Debug.Log($"Initialized with: {AllComponents.Count} total components");
        Debug.Log($"Active Components: {ActiveComponents.Count}");
        Debug.Log($"Inactive Components: {InactiveComponents.Count}");
    }

    // Call this when you want to activate a new component (like growing a new arm)
    public void ActivateComponent(string componentName)
    {
        if (string.IsNullOrEmpty(componentName))
        {
            Debug.LogError("Component name is null or empty!");
            return;
        }

        EnemyComponent componentToActivate = InactiveComponents.Find(c => c != null && c.Name == componentName);
        if (componentToActivate != null)
        {
            componentToActivate.gameObject.SetActive(true);
            InactiveComponents.Remove(componentToActivate);
            ActiveComponents.Add(componentToActivate);
            Debug.Log($"Activated component: {componentName}");
        }
        else
        {
            Debug.LogWarning($"Could not find inactive component named {componentName}");
        }
    }

    // Call this when a component is destroyed or disabled
    public void DeactivateComponent(string componentName)
    {
        EnemyComponent componentToDeactivate = ActiveComponents.Find(c => c.Name == componentName);
        if (componentToDeactivate != null)
        {
            componentToDeactivate.gameObject.SetActive(false);
            ActiveComponents.Remove(componentToDeactivate);
            InactiveComponents.Add(componentToDeactivate);
            Debug.Log($"Deactivated component: {componentName}");
        }
    }

    // Method to get all currently active components
    public List<EnemyComponent> GetActiveComponents()
    {
        return ActiveComponents;
    }

    */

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
