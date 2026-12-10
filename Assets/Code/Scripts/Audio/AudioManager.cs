using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;

    private AudioLibrary library;
    private readonly Dictionary<string, SoundEffect> byId = new Dictionary<string, SoundEffect>();
    private readonly Dictionary<SoundEffect, float> lastPlayed = new Dictionary<SoundEffect, float>();

    // music: two sources so tracks can crossfade
    private AudioSource musicA, musicB, active, old;
    private float activeWeight, oldWeight, activeClipVolume, oldClipVolume;

    // sound effects: a small pool of sources
    private AudioSource[] pool;
    private int nextSource;
    private const int PoolSize = 16;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null) return;
        GameObject go = new GameObject("AudioManager");
        instance = go.AddComponent<AudioManager>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        library = Resources.Load<AudioLibrary>("AudioLibrary");
        if (library == null)
            Debug.LogWarning("AudioManager: no AudioLibrary found. Save one as Assets/Resources/AudioLibrary.asset.");
        else
            foreach (SoundEffect s in library.soundEffects)
                if (s != null) byId[s.name] = s;

        musicA = NewSource(true);
        musicB = NewSource(true);
        active = musicA;
        old = musicB;

        pool = new AudioSource[PoolSize];
        for (int i = 0; i < PoolSize; i++) pool[i] = NewSource(false);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        GameAudioSettings.Save();
    }

    private AudioSource NewSource(bool loop)
    {
        AudioSource s = gameObject.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.loop = loop;
        s.spatialBlend = 0f;   // 2D
        return s;
    }

    // ---- music ----
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (library == null) return;

        AudioClip clip = null;
        float volume = 1f;

        // a level can override the shared level track
        LevelDefinition level = LevelSession.current;
        if (level != null && level.sceneName == scene.name && level.music != null)
        {
            clip = level.music;
        }
        else
        {
            foreach (AudioLibrary.SceneMusic m in library.sceneMusic)
            {
                if (m.sceneName != scene.name) continue;
                clip = m.clip;
                volume = m.volume;
                break;
            }
        }

        PlayMusic(clip, volume);
    }

    public static void PlayMusic(AudioClip clip, float volume = 1f)
    {
        if (instance != null) instance.SwitchMusic(clip, volume);
    }

    private void SwitchMusic(AudioClip clip, float volume)
    {
        // the same track carries on, so a retry or a scene with the same music doesn't restart it
        if (clip != null && active.clip == clip && active.isPlaying)
        {
            activeClipVolume = volume;
            return;
        }

        // the current track becomes the one fading out
        AudioSource temp = old;
        old = active;
        active = temp;
        oldWeight = activeWeight;
        oldClipVolume = activeClipVolume;

        active.Stop();
        active.clip = clip;
        activeClipVolume = volume;
        activeWeight = 0f;
        if (clip != null) active.Play();
    }

    private void Update()
    {
        float fade = library != null ? library.musicFadeTime : 1f;
        float step = fade <= 0f ? 1f : Time.unscaledDeltaTime / fade;   // unscaled, so it works while paused

        activeWeight = Mathf.MoveTowards(activeWeight, 1f, step);
        oldWeight = Mathf.MoveTowards(oldWeight, 0f, step);

        float amp = GameAudioSettings.MusicAmp;
        active.volume = activeWeight * activeClipVolume * amp;
        old.volume = oldWeight * oldClipVolume * amp;

        if (old.isPlaying && oldWeight <= 0f) old.Stop();
    }

    // ---- sound effects ----
    public static void Play(string id, float volumeScale = 1f)
    {
        if (instance == null || !instance.byId.TryGetValue(id, out SoundEffect sfx))
        {
            if (instance != null) Debug.LogWarning("AudioManager: no sound effect named '" + id + "' in the library.");
            return;
        }
        Play(sfx, volumeScale);
    }

    public static void Play(SoundEffect sfx, float volumeScale = 1f)
    {
        if (instance != null && sfx != null) instance.PlayInternal(sfx, volumeScale);
    }

    private void PlayInternal(SoundEffect sfx, float volumeScale)
    {
        if (sfx.clips == null || sfx.clips.Length == 0) return;

        float now = Time.realtimeSinceStartup;
        if (lastPlayed.TryGetValue(sfx, out float last) && now - last < sfx.minInterval) return;
        lastPlayed[sfx] = now;

        AudioSource s = pool[nextSource];
        nextSource = (nextSource + 1) % PoolSize;   // the oldest sound is replaced when the pool is full

        s.clip = sfx.clips[Random.Range(0, sfx.clips.Length)];
        s.pitch = Random.Range(sfx.pitchRange.x, sfx.pitchRange.y);
        s.volume = sfx.volume * volumeScale * GameAudioSettings.SfxAmp;
        s.Play();
    }
}