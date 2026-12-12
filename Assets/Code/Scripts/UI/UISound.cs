using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UISound : MonoBehaviour
{
    [SerializeField] private SoundEffect sound;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => AudioManager.Play(sound));
    }
}