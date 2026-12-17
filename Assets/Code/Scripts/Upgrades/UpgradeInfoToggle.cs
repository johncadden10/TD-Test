using UnityEngine;
using UnityEngine.UI;

public class UpgradeInfoToggle : MonoBehaviour
{
    public static bool ShowInfo { get; private set; }
    public static event System.Action OnChanged;

    [SerializeField] private Button button;

    private void Awake()
    {
        ShowInfo = false;   // each level starts with the boxes closed
        if (button == null) button = GetComponent<Button>();
        button.onClick.AddListener(Toggle);
    }

    private void Update()
    {
        if (KeybindManager.Pressed(KeybindAction.UpgradeInfo)) Toggle();
    }

    private void OnDestroy()
    {
        ShowInfo = false;
    }

    public static void Toggle()
    {
        TutorialEvents.Raise("info_button_toggled");
        ShowInfo = !ShowInfo;
        OnChanged?.Invoke();
    }
}