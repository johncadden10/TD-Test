using UnityEngine;

public class StatusVisuals : MonoBehaviour
{
    [Header("Tints (multiplied over the sprite)")]
    [SerializeField] private Color burnTint = new Color(1f, 0.6f, 0.25f);
    [SerializeField] private Color chillTint = new Color(0.55f, 0.8f, 1f);
    [SerializeField] private Color weakenTint = new Color(0.6f, 0.6f, 0.6f);
    [SerializeField] private float fadeSpeed = 8f;

    [Header("Animated overlays (prefab = SpriteRenderer + looping Animator)")]
    [SerializeField] private GameObject stunOverlayPrefab;
    [SerializeField] private Vector2 stunOffset = Vector2.zero;
    [SerializeField] private GameObject vulnerableOverlayPrefab;
    [SerializeField] private Vector2 vulnerableOffset = Vector2.zero;

    private StatusController status;
    private SpriteRenderer[] renderers;
    private Color[] baseColors;
    private Color currentTint = Color.white;

    private GameObject stunOverlay, vulnerableOverlay;

    private void Awake()
    {
        status = GetComponent<StatusController>();

        // cached before any overlays exist, so overlays and the Belted/Fused rings are never tinted
        var list = new System.Collections.Generic.List<SpriteRenderer>();
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
            if (sr.GetComponent<NoTierTint>() == null) list.Add(sr);

        renderers = list.ToArray();
        baseColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) baseColors[i] = renderers[i].color;

        stunOverlay = CreateOverlay(stunOverlayPrefab, stunOffset);
        vulnerableOverlay = CreateOverlay(vulnerableOverlayPrefab, vulnerableOffset);
    }

    private GameObject CreateOverlay(GameObject prefab, Vector2 offset)
    {
        if (prefab == null) return null;

        GameObject obj = Instantiate(prefab, transform);
        obj.transform.localPosition = offset;
        obj.SetActive(false);

        // draw above the star
        SpriteRenderer main = renderers.Length > 0 ? renderers[0] : null;
        if (main != null)
            foreach (SpriteRenderer sr in obj.GetComponentsInChildren<SpriteRenderer>())
            {
                sr.sortingLayerID = main.sortingLayerID;
                sr.sortingOrder = main.sortingOrder + 2;
            }
        return obj;
    }

    private void Update()
    {
        if (status == null) return;

        // priority: burning, then chilled, then weakened
        Color target = Color.white;
        if (status.IsBurning) target = burnTint;
        else if (status.IsChilled) target = chillTint;
        else if (status.IsWeakened) target = weakenTint;

        currentTint = Color.Lerp(currentTint, target, 1f - Mathf.Exp(-fadeSpeed * Time.deltaTime));
        ApplyTint();

        SetOverlay(stunOverlay, status.IsStunned);
        SetOverlay(vulnerableOverlay, status.IsVulnerable);
    }

    private void ApplyTint()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;

            Color c = baseColors[i] * currentTint;
            c.a = renderers[i].color.a;      // keep alpha, so the Protostar fade still works
            renderers[i].color = c;
        }
    }

    private static void SetOverlay(GameObject overlay, bool on)
    {
        if (overlay != null && overlay.activeSelf != on) overlay.SetActive(on);
    }
}