using System.Collections;
using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    [SerializeField] private TutorialSequence sequence;
    [SerializeField] private int minEssence;      // skip unless the player can actually do the step
    [SerializeField] private float delay = 0.3f;

    private void OnEnable() { StartCoroutine(Fire()); }

    private IEnumerator Fire()
    {
        yield return new WaitForSecondsRealtime(delay);
        if (TutorialManager.main == null) yield break;
        if (minEssence > 0 && SaveManager.main.CurrentSave.essence < minEssence) yield break;
        TutorialManager.main.Play(sequence);
    }
}