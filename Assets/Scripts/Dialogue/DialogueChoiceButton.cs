using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class DialogueChoiceButton : MonoBehaviour
{
    private DialogueChoice _choice;
    private DialogueManager _manager;
    private Button _button;

    public void Initialize(DialogueChoice choice, DialogueManager manager)
    {
        _choice = choice;
        _manager = manager;
        _button = GetComponent<Button>();
        _button.onClick.AddListener(HandleClick);
    }

    private void HandleClick()
    {
        _button.interactable = false; // Prevent double-clicks
        _manager.HandleChoiceSelection(_choice);
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveAllListeners();
    }
}