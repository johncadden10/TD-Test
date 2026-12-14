using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class BuildButton : MonoBehaviour, IPointerDownHandler
{
    [Header("Visuals")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private PriceTag priceTag;
    [SerializeField] private TextMeshProUGUI keyText;

    [Header("Cooldown")]
    [SerializeField] private Image cooldownOverlay;
    [SerializeField] private TextMeshProUGUI cooldownText;

    private LevelLoadout.Entry entry;
    private KeybindAction action;
    private bool wasCooling;

    public void Setup(LevelLoadout.Entry e, int slotIndex)
    {
        entry = e;
        action = KeybindAction.BuildSlot1 + Mathf.Clamp(slotIndex, 0, 3);
        backgroundImage.sprite = e.tower.levelSlotSprite;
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
        if (wasCooling && !cooling) AudioManager.Play("GhostReload");
            wasCooling = cooling;

        if (cooldownOverlay != null)
        {
            cooldownOverlay.enabled = cooling;
            cooldownOverlay.fillAmount = BuildManager.main.CooldownFraction(entry);
        }
        if (cooldownText != null)
            cooldownText.text = cooling ? Mathf.CeilToInt(remaining).ToString() : "";

        bool affordable = LevelManager.main.ecto >= entry.tower.cost;
        GrayUI.Apply(backgroundImage, !affordable);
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
        if (BuildManager.main.IsOnCooldown(entry)) 
        {
            AudioManager.Play("Unavailable");
            return;
        }

        if (entry.tower.cost > LevelManager.main.ecto)
        {
            Debug.Log("Insufficient Ecto!");
            AudioManager.Play("Unavailable");
            return;
        }

        BuildManager.main.BeginSelect(entry, fromKeyboard);
    }
}