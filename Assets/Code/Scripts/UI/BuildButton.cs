using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class BuildButton : MonoBehaviour, IPointerDownHandler
{
    [Header("Visuals")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private PriceTag priceTag;
    [SerializeField] private TextMeshProUGUI keyText;

    [Header("Cooldown")]
    [SerializeField] private Image cooldownOverlay;
    [SerializeField] private TextMeshProUGUI cooldownText;

    private LevelLoadout.Entry entry;
    private KeybindAction action;

    public void Setup(LevelLoadout.Entry e, int slotIndex)
    {
        entry = e;
        action = KeybindAction.BuildSlot1 + Mathf.Clamp(slotIndex, 0, 3);
        iconImage.sprite = e.tower.icon;
        priceTag.SetPrice(e.tower.cost);
        RefreshKeyLabel();
    }

    private void OnEnable()  { KeybindManager.OnBindingsChanged += RefreshKeyLabel; }
    private void OnDisable() { KeybindManager.OnBindingsChanged -= RefreshKeyLabel; }

    private void RefreshKeyLabel()
    {
        if (keyText != null && entry != null) keyText.text = KeybindManager.KeyLabel(action);
    }

    private void Update()
    {
        if (entry == null) return;

        float remaining = BuildManager.main.CooldownRemaining(entry);
        bool cooling = remaining > 0f;

        if (cooldownOverlay != null)
        {
            cooldownOverlay.enabled = cooling;
            cooldownOverlay.fillAmount = BuildManager.main.CooldownFraction(entry);
        }
        if (cooldownText != null)
            cooldownText.text = cooling ? Mathf.CeilToInt(remaining).ToString() : "";

        bool affordable = LevelManager.main.ecto >= entry.tower.cost;
        GrayUI.Apply(backgroundImage, !affordable);
        GrayUI.Apply(iconImage, !affordable);
        priceTag.SetAffordable(affordable);

        if (KeybindManager.Pressed(action)) Activate(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (GameSpeed.IsPaused) return;
        Activate(false);
    }

    private void Activate(bool fromKeyboard)
    {
        if (BuildManager.main.IsOnCooldown(entry)) return;

        if (entry.tower.cost > LevelManager.main.ecto)
        {
            Debug.Log("Insufficient Ecto!");
            return;
        }

        BuildManager.main.BeginSelect(entry, fromKeyboard);
    }
}