using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeButton : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private Button button;
    [SerializeField] private Image backgroundImage;      // optional: leave empty if the sprites include their own background
    [SerializeField] private Image tierImage;            // shows the tier or maxed sprite
    [SerializeField] private Sprite[] tierSprites;       // 3 entries: upgrading to tier 1, 2, 3
    [SerializeField] private Sprite maxedSprite;
    [SerializeField] private PriceTag priceTag;
    [SerializeField] private TextMeshProUGUI keyText;

    [Header("Info")]
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private TextMeshProUGUI infoNameText;
    [SerializeField] private TextMeshProUGUI infoDescriptionText;

    private LevelLoadout.Entry entry;
    private KeybindAction action;

    public void Setup(LevelLoadout.Entry e, int slotIndex)
    {
        entry = e;
        action = KeybindAction.UpgradeSlot1 + Mathf.Clamp(slotIndex, 0, 3);

        button.onClick.AddListener(() => LevelUpgradeManager.main.TryBuyNext(entry));
        LevelUpgradeManager.main.onUpgradesChanged.AddListener(Refresh);
        KeybindManager.OnBindingsChanged += RefreshKey;
        UpgradeInfoToggle.OnChanged += ApplyInfoState;

        RefreshKey();
        Refresh();
        ApplyInfoState();
    }

    private void OnDestroy()
    {
        KeybindManager.OnBindingsChanged -= RefreshKey;
        UpgradeInfoToggle.OnChanged -= ApplyInfoState;
        if (LevelUpgradeManager.main != null)
            LevelUpgradeManager.main.onUpgradesChanged.RemoveListener(Refresh);
    }

    private void RefreshKey()
    {
        if (keyText != null) keyText.text = KeybindManager.KeyLabel(action);
    }

    private void Update()
    {
        if (entry == null) return;

        Refresh();   // keeps affordability current as Ecto changes

        if (button.interactable && KeybindManager.Pressed(action))
            LevelUpgradeManager.main.TryBuyNext(entry);
    }

    private void Refresh()
    {
        if (entry == null) return;

        UpgradeTier next = LevelUpgradeManager.main.GetNextTier(entry);

        if (next == null)
        {
            // maxed: normal colors, no price, not clickable
            tierImage.sprite = maxedSprite;
            GrayUI.Apply(backgroundImage, false);
            GrayUI.Apply(tierImage, false);
            priceTag.gameObject.SetActive(false);
            button.interactable = false;
        }
        else
        {
            int tier = LevelUpgradeManager.main.GetTier(entry.tower.towerId);   // index of the next tier
            bool unlocked = LevelUpgradeManager.main.IsUnlockedInHub(next);
            bool canPay = LevelManager.main.ecto >= next.ectoCost;
            bool usable = unlocked && canPay;

            tierImage.sprite = tierSprites[Mathf.Clamp(tier, 0, tierSprites.Length - 1)];
            GrayUI.Apply(backgroundImage, !usable);
            GrayUI.Apply(tierImage, !usable);

            priceTag.gameObject.SetActive(unlocked);   // a tier that isn't unlocked shows no price
            priceTag.SetPrice(next.ectoCost);
            priceTag.SetAffordable(canPay);

            button.interactable = usable;
        }

        RefreshInfo();
    }

    private void ApplyInfoState()
    {
        if (infoPanel != null) infoPanel.SetActive(UpgradeInfoToggle.ShowInfo);
        RefreshInfo();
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
}