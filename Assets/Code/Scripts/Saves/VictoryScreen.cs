using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VictoryScreen : MonoBehaviour
{
    public static VictoryScreen main;

    [Header("References")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI levelNameText;
    [SerializeField] private TextMeshProUGUI essenceText;
    [SerializeField] private GameObject unlockedSection;     // header plus container, hidden when nothing unlocked
    [SerializeField] private Transform unlockedContainer;
    [SerializeField] private GameObject unlockedCardPrefab;  // needs UnlockedGhostCard
    [SerializeField] private float countUpTime = 0.8f;

    private bool shown;

    private void Awake()
    {
        main = this;
        panel.SetActive(false);
    }

    public void Show()
    {
        if (shown) return;
        shown = true;

        string id = LevelSession.current != null ? LevelSession.current.levelId : "";
        LevelResult result = LevelRewardManager.main.ApplyRewards(id);

        levelNameText.text = string.IsNullOrEmpty(result.levelName) ? "Victory!" : result.levelName + " Complete!";

        foreach (Transform child in unlockedContainer) Destroy(child.gameObject);
        unlockedSection.SetActive(result.unlockedTowers.Count > 0);

        foreach (TowerDefinition t in result.unlockedTowers)
        {
            GameObject card = Instantiate(unlockedCardPrefab, unlockedContainer);
            card.GetComponent<UnlockedGhostCard>().Setup(t);
        }

        GameSpeed.SetSpeed(1f);
        GameSpeed.Pause();
        panel.SetActive(true);
        StartCoroutine(CountUp(result.essence));
    }

    private IEnumerator CountUp(int amount)
    {
        float t = 0f;
        while (t < countUpTime)
        {
            t += Time.unscaledDeltaTime;
            int shownValue = Mathf.RoundToInt(Mathf.Lerp(0, amount, t / countUpTime));
            essenceText.text = $"+{shownValue} Essence";
            yield return null;
        }
        essenceText.text = $"+{amount} Essence";
    }

    // wire to the Continue button
    public void OnContinuePressed()
    {
        LevelRewardManager.main.ReturnToHub();
    }
}