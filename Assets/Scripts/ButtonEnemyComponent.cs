using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using Unity.VisualScripting;

public class ButtonEnemyComponent : MonoBehaviour
{
    public Image ComponentImage;
    public Button ComponentButton;
    private Color defaultColor;

    // Start is called before the first frame update
    void Start()
    {
        ComponentImage = GetComponent<Image>();
        defaultColor = ComponentImage.color;  // Store the default color
    }

    void Update()
    {
        // Check if the button is currently highlighted/selected
        if (EventSystem.current.currentSelectedGameObject == gameObject)
        {
            // Apply highlight effects here (e.g., darken the button sprite)
            ComponentImage.color = new Color(0.5f, 0.5f, 0.5f, 1);
        }
        else{
            // Reset the button sprite color
            ComponentImage.color = defaultColor;
        }
    }
}
