using UnityEngine;
using TMPro;

public class KeybindLabel : MonoBehaviour
{
    [SerializeField] private KeybindAction action;
    [SerializeField] private TextMeshProUGUI text;

    private void Awake()
    {
        if (text == null) text = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        KeybindManager.OnBindingsChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        KeybindManager.OnBindingsChanged -= Refresh;
    }

    private void Refresh()
    {
        if (text != null) text.text = KeybindManager.KeyLabel(action);
    }
}