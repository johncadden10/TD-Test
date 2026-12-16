using UnityEngine;
using UnityEngine.UI;

public class GameSpeedUI : MonoBehaviour
{
    [Header("Speeds")]
    [SerializeField] private float normalSpeed = 1f;
    [SerializeField] private float fastSpeed = 2f;

    [Header("Visuals")]
    [SerializeField] private Image buttonImage;
    [SerializeField] private Sprite normalSprite;   // shown at normal speed
    [SerializeField] private Sprite fastSprite;     // shown at double speed

    [Header("Testing")]
    [SerializeField] private bool enableHotkeys = true;   // +, - and 0, for development only

    private void Start()
    {
        // every level starts at normal speed
        GameSpeed.SetSpeed(normalSpeed);
        Refresh();
    }

    private void OnEnable()
    {
        GameSpeed.OnSpeedChanged += Refresh;
    }

    private void OnDisable()
    {
        GameSpeed.OnSpeedChanged -= Refresh;
    }

    // wire to the button's OnClick
    public void Toggle()
    {
        if (GameSpeed.IsPaused) return;
        GameSpeed.SetSpeed(IsFast ? normalSpeed : fastSpeed);
    }

    private bool IsFast => GameSpeed.Speed > normalSpeed + 0.01f;

    private void Update()
    {
        if (KeybindManager.Pressed(KeybindAction.GameSpeed)) Toggle();

        if (!enableHotkeys) return;
        if (Input.GetKeyDown(KeyCode.Equals)) GameSpeed.SetSpeed(Mathf.Min(GameSpeed.Speed * 2f, 8f));
        if (Input.GetKeyDown(KeyCode.Minus))  GameSpeed.SetSpeed(Mathf.Max(GameSpeed.Speed * 0.5f, 0.25f));
        if (Input.GetKeyDown(KeyCode.Alpha0)) GameSpeed.SetSpeed(normalSpeed);
    }

    private void Refresh()
    {
        if (buttonImage == null) return;
        buttonImage.sprite = IsFast ? fastSprite : normalSprite;
    }
}