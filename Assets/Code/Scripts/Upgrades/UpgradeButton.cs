using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI keyText; // optional

    [Header("Info")]
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private TextMeshProUGUI infoNameText;
    [SerializeField] private TextMeshProUGUI infoDescriptionText;

    private KeybindAction action;
    private LevelLoadout.Entry entry;

    public void Setup(LevelLoadout.Entry e, int slotIndex)
    {
        entry = e;
        action = KeybindAction.UpgradeSlot1 + Mathf.Clamp(slotIndex, 0, 3);
        iconImage.sprite = e.tower.icon;
        button.onClick.AddListener(() => LevelUpgradeManager.main.TryBuyNext(entry));
        LevelUpgradeManager.main.onUpgradesChanged.AddListener(Refresh);
        if (infoPanel != null) infoPanel.SetActive(false);
        UpgradeInfoToggle.OnChanged += ApplyInfoState;
        ApplyInfoState();
        KeybindManager.OnBindingsChanged += RefreshKey;
        RefreshKey();
        Refresh();
    }

    private void Update()
    {
        Refresh(); // keeps affordability current as Ecto changes
        // same as a click: only works while the button is interactable
        if (button.interactable && KeybindManager.Pressed(action))
            LevelUpgradeManager.main.TryBuyNext(entry);
    }

    private void Refresh()
    {
        UpgradeTier next = LevelUpgradeManager.main.GetNextTier(entry);

        if (next == null)
        {
            nameText.text = "Maxed";
            costText.text = "";
            button.interactable = false;
        }
        else if (!LevelUpgradeManager.main.IsUnlockedInHub(next))
        {
            nameText.text = next.displayName;
            costText.text = "Locked";
            button.interactable = false;
        }
        else
        {
            nameText.text = next.displayName;
            costText.text = next.ectoCost.ToString();
            button.interactable = LevelManager.main.ecto >= next.ectoCost;
        }
    }

    private void OnDestroy()
    {
        KeybindManager.OnBindingsChanged -= RefreshKey;
        UpgradeInfoToggle.OnChanged -= ApplyInfoState;
    }

    private void RefreshKey()
    {
        if (keyText != null) keyText.text = KeybindManager.KeyLabel(action);
    }

    private void RefreshInfo()
    {
        if (!UpgradeInfoToggle.ShowInfo || infoPanel == null) return;

        UpgradeTier next = LevelUpgradeManager.main.GetNextTier(entry);

        if (next == null)
        {
            infoNameText.text = "Maxed";
            infoDescriptionText.text = "This ghost has every upgrade on its path.";
            return;
        }

        infoNameText.text = next.displayName;
        infoDescriptionText.text = next.description;
    }

    private void ApplyInfoState()
    {
        if (infoPanel != null) infoPanel.SetActive(UpgradeInfoToggle.ShowInfo);
        RefreshInfo();
    }
}