using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PriceTag : MonoBehaviour
{
    [SerializeField] private Image tagImage;
    [SerializeField] private TextMeshProUGUI text;

    [Header("Sizing (9-slice mode)")]
    [SerializeField] private float padding = 10f;       // each side
    [SerializeField] private float minWidth = 0f;

    [Header("Sprites by digit count (optional)")]
    [Tooltip("Index 0 = one digit, 1 = two digits, and so on. If filled, sprites are swapped instead of resized.")]
    [SerializeField] private Sprite[] spritesByDigits;

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color unaffordableColor = new Color(0.9f, 0.15f, 0.15f);

    private int lastPrice = -1;

    public void SetPrice(int price)
    {
        if (price == lastPrice) return;
        lastPrice = price;
        text.text = price.ToString() + "@";
        Resize();
    }

    public void SetAffordable(bool affordable)
    {
        text.color = affordable ? normalColor : unaffordableColor;
    }

    private void Resize()
    {
        if (spritesByDigits != null && spritesByDigits.Length > 0)
        {
            int digits = Mathf.Clamp(lastPrice.ToString().Length, 1, spritesByDigits.Length);
            tagImage.sprite = spritesByDigits[digits - 1];
            tagImage.SetNativeSize();
            return;
        }

        float width = text.GetPreferredValues(text.text).x + padding * 2f;
        width = Mathf.Ceil(Mathf.Max(width, minWidth));   // whole pixels keep pixel art crisp
        ((RectTransform)tagImage.transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
    }
}