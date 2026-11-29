using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KeybindRow : MonoBehaviour
{
    [SerializeField] private KeybindAction action;
    [SerializeField] private string displayName = "Build slot 1";
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private Button button;

    private void Awake()
    {
        button.onClick.AddListener(BeginRebind);
    }

    private void OnEnable()
    {
        KeybindManager.OnBindingsChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        KeybindManager.OnBindingsChanged -= Refresh;
        KeybindManager.CancelRebind();
    }

    private void BeginRebind()
    {
        keyText.text = "Press a key...";
        KeybindManager.StartRebind(action, Refresh);
    }

    private void Refresh()
    {
        label.text = displayName;
        keyText.text = KeybindManager.KeyLabel(action);
    }
}