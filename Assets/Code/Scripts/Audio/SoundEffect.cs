using UnityEngine;

[CreateAssetMenu(menuName = "Tower Defense/Sound Effect")]
public class SoundEffect : ScriptableObject
{
    public AudioClip[] clips;                       // several clips = a random one each time
    [Range(0f, 1f)] public float volume = 1f;
    public Vector2 pitchRange = new Vector2(0.95f, 1.05f);
    public float minInterval = 0.05f;               // stops 20 identical sounds in one frame
}