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

    private void Start()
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
            Debug.LogError($"ComponentContainer not found in {gameObject.name}! Make sure your enemy prefab has a child GameObject named 'ComponentContainer'");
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
        }

        Debug.Log($"Found {components.Length} components in {gameObject.name}");

        foreach (EnemyComponent component in components)
        {
            if (component == null) continue;

            AllComponents.Add(component);
            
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
}
