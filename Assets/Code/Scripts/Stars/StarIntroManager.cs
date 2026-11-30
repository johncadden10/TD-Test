using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StarIntroManager : MonoBehaviour
{
    public static StarIntroManager main;

    [SerializeField] private EnemyRegistry registry;
    [SerializeField] private GameObject panel;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private HighlightFrame highlight;
    [SerializeField] private float minOpenTime = 0.35f;     // stops a stray click closing it instantly

    private struct Pending { public string id; public Transform star; }

    private readonly Queue<Pending> queue = new Queue<Pending>();
    private readonly HashSet<string> handled = new HashSet<string>();
    private bool showing, pressed;
    private float shownAt;

    private void Awake()
    {
        main = this;
        panel.SetActive(false);
    }

    private void OnDestroy() { if (main == this) main = null; }

    public static void Notify(string id, Transform star)
    {
        if (main == null || string.IsNullOrEmpty(id) || !TutorialProgress.Enabled) return;
        main.Enqueue(id, star);
    }

    private void Enqueue(string id, Transform star)
    {
        // one popup per type per level, even when a whole wave spawns together
        if (!handled.Add(id)) return;
        if (TutorialProgress.SeenStar(id)) return;
        if (registry.GetById(id) == null) return;

        queue.Enqueue(new Pending { id = id, star = star });
    }

    private void Update()
    {
        if (showing)
        {
            if (Input.GetMouseButtonDown(0)) pressed = true;

            // closes on release of a click that started while the popup was open
            if (pressed && Input.GetMouseButtonUp(0) && Time.unscaledTime - shownAt >= minOpenTime)
                Close();
            return;
        }

        if (queue.Count == 0) return;
        if (TutorialManager.Active || GameSpeed.IsPaused) return;   // wait for tutorials, pause and victory screens

        Show(queue.Dequeue());
    }

    private void Show(Pending p)
    {
        EnemyDefinition def = registry.GetById(p.id);
        TutorialProgress.MarkStar(p.id);

        icon.sprite = def.icon;
        nameText.text = def.displayName;
        descriptionText.text = def.description;

        if (p.star != null) highlight.Show(p.star);

        showing = true;
        pressed = false;
        shownAt = Time.unscaledTime;
        GameSpeed.Pause();
        panel.SetActive(true);
    }

    private void Close()
    {
        showing = false;
        panel.SetActive(false);
        highlight.Hide();
        GameSpeed.Resume();
    }
}