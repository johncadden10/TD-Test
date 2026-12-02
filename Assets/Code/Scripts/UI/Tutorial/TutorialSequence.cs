using System.Collections.Generic;
using UnityEngine;

public enum TextPosition { Top, Center, Bottom }

[System.Serializable]
public class TutorialStep
{
    [TextArea(2, 5)] public string text;
    public string highlightId;                 // TutorialTarget id, empty = no highlight
    public string waitForEvent;                // empty = "click to continue"
    public float delayBefore;                  // seconds to wait before this step appears
    public bool freezeGame = true;             // use false in the hub
    public TextPosition position = TextPosition.Bottom;
}

[CreateAssetMenu(menuName = "Tower Defense/Tutorial Sequence")]
public class TutorialSequence : ScriptableObject
{
    public string sequenceId;                  // unique, saved when finished
    public bool repeatable;
    public List<TutorialStep> steps;
}