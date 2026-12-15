using UnityEngine;

public class GhostShooter : MonoBehaviour
{
    public enum FaceMode { None, Rotate, FlipHorizontal }

    [Header("References")]
    [SerializeField] private StarBolt boltPrefab;
    [SerializeField] private Transform visual;           // the sprite child

    [Header("Attributes")]
    [SerializeField] private float range = 4f;
    [SerializeField] private float fireInterval = 2f;
    [SerializeField] private float lifetimeDamage = 2f;

    [Header("Facing")]
    [SerializeField] private FaceMode faceMode = FaceMode.Rotate;
    [Tooltip("Rotate: the angle the art points at when unrotated. Art pointing right = 0, up = -90 here, left = 180.")]
    [SerializeField] private float spriteFacingOffset = -90f;
    [SerializeField] private float turnSpeed = 540f;
    [SerializeField] private bool returnToRestWhenIdle = false;
    [Tooltip("Flip mode: tick if the art faces right by default.")]
    [SerializeField] private bool artFacesRight = true;

    private float timer;
    private StatusController status;
    private Quaternion restRotation;
    private Vector3 baseScale;

    private void Awake()
    {
        status = GetComponent<StatusController>();

        if (visual == null)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null) visual = sr.transform;
        }
        if (visual != null)
        {
            restRotation = visual.rotation;
            baseScale = visual.localScale;
        }
    }

    private void Update()
    {
        if (status != null && status.IsStunned) return;

        Ghost nearest = Ghost.Nearest(transform.position, range);
        Face(nearest);

        timer += Time.deltaTime;
        if (timer < fireInterval) return;
        if (nearest == null) return;   // keep the timer full until a ghost is in range

        Fire(nearest);
        timer = 0f;
    }

    private void Face(Ghost target)
    {
        if (faceMode == FaceMode.None || visual == null) return;

        if (target == null)
        {
            if (returnToRestWhenIdle && faceMode == FaceMode.Rotate)
                visual.rotation = Quaternion.RotateTowards(visual.rotation, restRotation, turnSpeed * Time.deltaTime);
            return;
        }

        Vector2 dir = target.transform.position - visual.position;

        if (faceMode == FaceMode.Rotate)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + spriteFacingOffset;
            Quaternion wanted = Quaternion.Euler(0f, 0f, angle);
            visual.rotation = Quaternion.RotateTowards(visual.rotation, wanted, turnSpeed * Time.deltaTime);
        }
        else
        {
            bool right = dir.x >= 0f;
            float sign = right == artFacesRight ? 1f : -1f;
            visual.localScale = new Vector3(Mathf.Abs(baseScale.x) * sign, baseScale.y, baseScale.z);
        }
    }

    private void Fire(Ghost target)
    {
        // weakened stars deal less damage, locked in when the shot is fired
        float damage = lifetimeDamage * (status != null ? status.DamageDealtMultiplier : 1f);

        AudioManager.Play("StarShoot");

        if (boltPrefab == null)
        {
            target.ReduceLifetime(damage);   // fallback: instant effect
            return;
        }

        StarBolt bolt = Instantiate(boltPrefab, transform.position, Quaternion.identity);
        bolt.Init(target, damage);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}