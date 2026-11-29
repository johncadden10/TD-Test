using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelResult
{
    public string levelName;
    public int essence;
    public List<TowerDefinition> unlockedTowers = new List<TowerDefinition>();
}

public class LevelRewardManager : MonoBehaviour
{
    public static LevelRewardManager main;

    [SerializeField] private LevelRegistry levelRegistry;
    [SerializeField] private TowerRegistry towerRegistry;
    [SerializeField] private string hubSceneName = "HubScene";

    private void Awake() { main = this; }

    // grants rewards, unlocks and saves. Does not change scene.
    public LevelResult ApplyRewards(string levelId)
    {
        LevelResult result = new LevelResult();

        LevelDefinition level = levelRegistry.GetLevelById(levelId);
        if (level == null) return result; // testing from the Level scene: empty result

        SaveData save = SaveManager.main.CurrentSave;
        int levelIndex = levelRegistry.GetGlobalLevelIndex(levelId);

        result.levelName = level.displayName;

        if (levelIndex + 1 > save.highestLevelUnlocked)
            save.highestLevelUnlocked = levelIndex + 1;

        save.essence += level.essenceReward;
        result.essence = level.essenceReward;

        foreach (TowerDefinition t in towerRegistry.towers)
        {
            if (t.unlockedByDefault) continue;
            if (t.unlockedAfterLevel > levelIndex) continue;
            if (save.unlockedTowers.Contains(t.towerId)) continue;

            save.unlockedTowers.Add(t.towerId);
            result.unlockedTowers.Add(t);
        }

        SaveManager.main.SaveCurrentSlot();
        return result;
    }

    public void ReturnToHub()
    {
        GameSpeed.ClearPauses();
        SceneManager.LoadScene(hubSceneName);
    }
}