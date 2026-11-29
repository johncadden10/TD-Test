using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UnlockedGhostCard : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameText;

    public void Setup(TowerDefinition tower)
    {
        icon.sprite = tower.icon;
        nameText.text = tower.displayName;
    }
}