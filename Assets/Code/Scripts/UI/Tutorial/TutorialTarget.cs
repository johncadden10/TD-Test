using System.Collections.Generic;
using UnityEngine;

public class TutorialTarget : MonoBehaviour
{
    private static readonly List<TutorialTarget> all = new List<TutorialTarget>();

    public string id;
    [Tooltip("For empty marker objects with no sprite: highlight this world-space area.")]
    public Vector2 worldSize;

    private void OnEnable()  { all.Add(this); }
    private void OnDisable() { all.Remove(this); }

    // ids are compared at lookup time, so runtime-spawned UI can set its id after AddComponent
    public static Transform Find(string id)
    {
        foreach (TutorialTarget t in all)
            if (t.id == id) return t.transform;
        return null;
    }
}