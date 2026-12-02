using System.Collections;
using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    [SerializeField] private TutorialSequence sequence;
    [SerializeField] private int minLevelsCompleted;   // 1 = only after the first level is cleared
    [SerializeField] private int minEssence;           // optional extra check
    [SerializeField] private float delay = 0.3f;

    private void OnEnable() { StartCoroutine(Fire()); }

    private IEnumerator Fire()
    {
        yield return new WaitForSecondsRealtime(delay);
        if (TutorialManager.main == null) yield break;

        SaveData save = SaveManager.main.CurrentSave;
        if (save.highestLevelUnlocked < minLevelsCompleted) yield break;
        if (save.essence < minEssence) yield break;

        TutorialManager.main.Play(sequence);
    }
}