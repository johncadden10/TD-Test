using UnityEngine;

public class SettingsTabs : MonoBehaviour
{
    [SerializeField] private GameObject[] tabPanels;   // 0 = Controls, 1 = Audio

    private void OnEnable() { Show(0); }

    // wire to each tab button's OnClick with an int argument
    public void Show(int index)
    {
        for (int i = 0; i < tabPanels.Length; i++)
            tabPanels[i].SetActive(i == index);
    }
}