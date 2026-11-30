using UnityEngine;

public class HighlightFrame : MonoBehaviour
{
    [SerializeField] private RectTransform frame;   // center anchors and center pivot
    [SerializeField] private float padding = 16f;
    [SerializeField] private float pulseAmount = 0.06f;
    [SerializeField] private float pulseSpeed = 4f;

    private Transform target;
    private Canvas canvas;

    private void Awake()
    {
        canvas = frame.GetComponentInParent<Canvas>().rootCanvas;
        frame.gameObject.SetActive(false);
    }

    public void Show(Transform t) { target = t; }

    public void Hide()
    {
        target = null;
        frame.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (target == null) { if (frame.gameObject.activeSelf) frame.gameObject.SetActive(false); return; }
        if (!TryGetScreenRect(target, out Vector2 min, out Vector2 max)) { frame.gameObject.SetActive(false); return; }

        frame.gameObject.SetActive(true);

        Camera uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        RectTransform parent = (RectTransform)frame.parent;

        RectTransformUtility.ScreenPointToWorldPointInRectangle(parent, (min + max) * 0.5f, uiCam, out Vector3 worldCenter);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, min, uiCam, out Vector2 lmin);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, max, uiCam, out Vector2 lmax);

        Vector2 size = new Vector2(Mathf.Abs(lmax.x - lmin.x), Mathf.Abs(lmax.y - lmin.y)) + Vector2.one * padding * 2f;
        float pulse = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;

        frame.position = worldCenter;
        frame.sizeDelta = size * pulse;
    }

    private bool TryGetScreenRect(Transform t, out Vector2 min, out Vector2 max)
    {
        min = max = Vector2.zero;

        // UI element
        if (t is RectTransform rt)
        {
            Camera uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            Vector3[] corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            min = RectTransformUtility.WorldToScreenPoint(uiCam, corners[0]);
            max = RectTransformUtility.WorldToScreenPoint(uiCam, corners[2]);
            return true;
        }

        // world object
        Camera cam = Camera.main;
        if (cam == null) return false;

        Bounds b;
        TutorialTarget marker = t.GetComponent<TutorialTarget>();
        Renderer r = t.GetComponentInChildren<Renderer>();
        Collider2D c = t.GetComponentInChildren<Collider2D>();

        if (marker != null && marker.worldSize != Vector2.zero) b = new Bounds(t.position, marker.worldSize);
        else if (r != null) b = r.bounds;
        else if (c != null) b = c.bounds;
        else b = new Bounds(t.position, Vector3.one);

        min = cam.WorldToScreenPoint(b.min);
        max = cam.WorldToScreenPoint(b.max);
        return true;
    }
}