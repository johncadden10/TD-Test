using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameSpeed
{
    public static float Speed { get; private set; } = 1f;
    private static int pauseCount;
    private static int freezeCount;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        Speed = 1f;
        pauseCount = 0;
        freezeCount = 0;
        Apply();
        SceneManager.sceneLoaded += (s, m) => { pauseCount = 0; freezeCount = 0; Apply(); }; // a new scene is never paused
    }

    public static void SetSpeed(float speed)
    {
        Speed = Mathf.Clamp(speed, 0.25f, 8f);
        Apply();
        OnSpeedChanged?.Invoke();
    }

    public static event System.Action OnSpeedChanged;

    public static void Pause()  { pauseCount++; Apply(); }
    public static void Resume() { pauseCount = Mathf.Max(0, pauseCount - 1); Apply(); }
    public static void ClearPauses() { pauseCount = 0; freezeCount = 0; Apply(); }
    public static bool IsPaused => pauseCount > 0;

    public static void Freeze()   { freezeCount++; Apply(); }
    public static void Unfreeze() { freezeCount = Mathf.Max(0, freezeCount - 1); Apply(); }

    private static void Apply()
    {
        Time.timeScale = (pauseCount > 0 || freezeCount > 0) ? 0f : Speed;
    }
}