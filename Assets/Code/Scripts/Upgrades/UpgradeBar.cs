using UnityEngine;

public class UpgradeBar : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private GameObject upgradeButtonPrefab;

    private void Start()
    {
        int i = 0;
        foreach (LevelLoadout.Entry entry in LevelLoadout.entries)
        {
            GameObject obj = Instantiate(upgradeButtonPrefab, container);
            obj.GetComponent<UpgradeButton>().Setup(entry, i++);
            obj.AddComponent<TutorialTarget>().id = "upgrade_slot_" + (i - 1);
        }
    }
}