using System.Collections.Generic;
using UnityEngine;

public static class TutorialProgress
{
    // a settings toggle can flip this
    public static bool Enabled
    {
        get => PlayerPrefs.GetInt("tutorials_enabled", 1) == 1;
        set { PlayerPrefs.SetInt("tutorials_enabled", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    private static SaveData Save => SaveManager.main.CurrentSave;

    private static bool Has(ref List<string> list, string id)
    {
        if (list == null) list = new List<string>();   // old saves don't have the lists
        return list.Contains(id);
    }

    private static void Add(ref List<string> list, string id)
    {
        if (!Has(ref list, id)) list.Add(id);
        SaveManager.main.SaveCurrentSlot();
    }

    public static bool SeenSequence(string id) => Has(ref Save.tutorialsSeen, id);
    public static void MarkSequence(string id) => Add(ref Save.tutorialsSeen, id);
    public static bool SeenStar(string id)     => Has(ref Save.starsSeen, id);
    public static void MarkStar(string id)     => Add(ref Save.starsSeen, id);
}