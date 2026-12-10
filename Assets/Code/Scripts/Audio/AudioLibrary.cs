using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Defense/Audio Library")]
public class AudioLibrary : ScriptableObject
{
    [Serializable]
    public class SceneMusic
    {
        public string sceneName;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    public List<SceneMusic> sceneMusic;
    public List<SoundEffect> soundEffects;          // played by asset name: AudioManager.Play("soul_collect")
    public float musicFadeTime = 1f;
}