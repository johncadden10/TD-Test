using UnityEngine;

public class SlotBar : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private GameObject slotPrefab;

    private void Start()
    {
        int i = 0;
        foreach (LevelLoadout.Entry entry in LevelLoadout.entries)
        {
            GameObject obj = Instantiate(slotPrefab, container);

            BuildButton build = obj.GetComponentInChildren<BuildButton>();
            UpgradeButton upgrade = obj.GetComponentInChildren<UpgradeButton>();

            build.Setup(entry, i);
            upgrade.Setup(entry, i);

            // tutorial highlight ids, as before
            build.gameObject.AddComponent<TutorialTarget>().id = "build_slot_" + i;
            upgrade.gameObject.AddComponent<TutorialTarget>().id = "upgrade_slot_" + i;

            i++;
        }
    }
}