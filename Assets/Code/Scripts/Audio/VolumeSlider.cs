using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class VolumeSlider : MonoBehaviour, IPointerUpHandler
{
    private enum Channel { Music, Sfx }

    [SerializeField] private Channel channel;
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI valueText;   // optional, e.g. "70%"
    [SerializeField] private SoundEffect previewSound;    // played on release for the SFX slider

    private void Awake()
    {
        if (slider == null) slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.onValueChanged.AddListener(OnChanged);
    }

    private void OnEnable()
    {
        slider.SetValueWithoutNotify(channel == Channel.Music ? GameAudioSettings.Music : GameAudioSettings.Sfx);
        UpdateText(slider.value);
    }

    private void OnDisable() { GameAudioSettings.Save(); }

    private void OnChanged(float value)
    {
        if (channel == Channel.Music) GameAudioSettings.Music = value;
        else GameAudioSettings.Sfx = value;
        UpdateText(value);
    }

    private void UpdateText(float value)
    {
        if (valueText != null) valueText.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (channel == Channel.Sfx && previewSound != null) AudioManager.Play(previewSound);
    }
}