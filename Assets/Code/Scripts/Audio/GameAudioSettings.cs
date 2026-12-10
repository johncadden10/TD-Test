using System;
using UnityEngine;

public static class GameAudioSettings
{
    public static event Action OnChanged;

    public static float Music
    {
        get => PlayerPrefs.GetFloat("vol_music", 0.7f);
        set { PlayerPrefs.SetFloat("vol_music", Mathf.Clamp01(value)); OnChanged?.Invoke(); }
    }

    public static float Sfx
    {
        get => PlayerPrefs.GetFloat("vol_sfx", 0.8f);
        set { PlayerPrefs.SetFloat("vol_sfx", Mathf.Clamp01(value)); OnChanged?.Invoke(); }
    }

    // slider position to loudness: squared, so the low end of the slider is usable
    public static float MusicAmp => Music * Music;
    public static float SfxAmp => Sfx * Sfx;

    public static void Save() { PlayerPrefs.Save(); }
}