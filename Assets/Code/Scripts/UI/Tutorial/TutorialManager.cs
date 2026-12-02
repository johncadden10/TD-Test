using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager main;
    public static bool Active => main != null && main.running;

    [SerializeField] private bool playLevelTutorial;          // on in the Level scene only
    [SerializeField] private GameObject root;
    [SerializeField] private RectTransform textBox;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private GameObject continueHint;        // "Click to continue"
    [SerializeField] private GameObject clickCatcher;        // full-screen invisible button
    [SerializeField] private HighlightFrame highlight;
    [SerializeField] private float edgeMargin = 40f;

    private readonly Queue<TutorialSequence> queue = new Queue<TutorialSequence>();
    private bool running, advance, skip;
    private string waitingEvent = "";
    private TutorialSequence current;

    private void Awake()
    {
        main = this;
        root.SetActive(false);
    }

    private void OnEnable()  { TutorialEvents.OnEvent += OnTutorialEvent; }
    private void OnDisable() { TutorialEvents.OnEvent -= OnTutorialEvent; }

    private void OnDestroy() { if (main == this) main = null; }

    private void Start()
    {
        if (playLevelTutorial && LevelSession.current != null)
            Play(LevelSession.current.tutorial);
    }

    public void Play(TutorialSequence sequence)
    {
        if (sequence == null || !TutorialProgress.Enabled) return;
        if (current == sequence) return;
        if (!sequence.repeatable && TutorialProgress.SeenSequence(sequence.sequenceId)) return;
        if (queue.Contains(sequence)) return;

        queue.Enqueue(sequence);
        if (!running) StartCoroutine(RunQueue());
    }

    private IEnumerator RunQueue()
    {
        running = true;
        yield return null; // let the scene finish setting up
        while (queue.Count > 0) yield return RunSequence(queue.Dequeue());
        running = false;
    }

    private IEnumerator RunSequence(TutorialSequence seq)
    {
        current = seq;
        skip = false;

        foreach (TutorialStep step in seq.steps)
        {
            if (skip) break;

            advance = false;
            waitingEvent = step.waitForEvent ?? "";
            bool isMessage = waitingEvent == "";

            // wait with the tutorial UI hidden and the game running
            if (step.delayBefore > 0f)
            {
                root.SetActive(false);

                float t = 0f;
                while (t < step.delayBefore && !advance)
                {
                    t += Time.deltaTime;
                    yield return null;
                }

                // the player already did the action while we were waiting
                if (advance) continue;
            }

            root.SetActive(true);

            bodyText.text = step.text;
            PositionTextBox(step.position);
            clickCatcher.SetActive(isMessage);
            continueHint.SetActive(isMessage);

            if (step.freezeGame) GameSpeed.Freeze();

            while (!advance && !skip)
            {
                if (!string.IsNullOrEmpty(step.highlightId))
                {
                    Transform target = TutorialTarget.Find(step.highlightId);
                    if (target != null) highlight.Show(target); else highlight.Hide();
                }
                yield return null;
            }

            if (step.freezeGame) GameSpeed.Unfreeze();
            highlight.Hide();
        }

        waitingEvent = "";
        root.SetActive(false);
        current = null;
        TutorialProgress.MarkSequence(seq.sequenceId);
    }

    private void OnTutorialEvent(string id)
    {
        if (waitingEvent != "" && id == waitingEvent) advance = true;
    }

    private void PositionTextBox(TextPosition pos)
    {
        // anchor to the top, middle or bottom edge of the parent, with a pivot on the same edge
        float y = pos == TextPosition.Top ? 1f : pos == TextPosition.Center ? 0.5f : 0f;

        Vector2 anchor = new Vector2(0.5f, y);
        textBox.anchorMin = anchor;
        textBox.anchorMax = anchor;
        textBox.pivot = anchor;

        float offset = pos == TextPosition.Top ? -edgeMargin
                    : pos == TextPosition.Bottom ? edgeMargin
                    : 0f;

        textBox.anchoredPosition = new Vector2(0f, offset);
    }

    // wire to the click catcher's Button
    public void OnCatcherClicked() { advance = true; }

    // wire to the Skip button
    public void OnSkipPressed() { skip = true; }
}