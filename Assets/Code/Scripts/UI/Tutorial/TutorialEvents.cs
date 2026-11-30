using UnityEngine;

public static class TutorialEvents
{
    public static event System.Action<string> OnEvent;
    public static void Raise(string id) { OnEvent?.Invoke(id); }
}
