using UnityEngine;

namespace CatAdventure.Player
{
    // Presentation only: movement, contact, score and hitboxes remain authoritative.
    [DisallowMultipleComponent, RequireComponent(typeof(EnemyContact2D))]
    public sealed class EnemyAppearance : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private Sprite idle, moving, defeated;
        [SerializeField] private bool aerial;
        private BoxCollider2D shape;
        private EnemyContact2D contact;
        private Vector2 previousPosition;
        private Rigidbody2D body;
        private bool walking;
        private double hideAt;
        public SpriteRenderer Visual => visual;
        public string Pose { get; private set; }
        private void Awake()
        {
            shape = GetComponent<BoxCollider2D>(); contact = GetComponent<EnemyContact2D>();
            body = GetComponent<Rigidbody2D>(); previousPosition = body.position;
            FitVisual(); SetPose(aerial ? "Fly" : "Idle", aerial ? moving : idle);
        }
        private void OnEnable() { if (contact != null) contact.Defeated += ShowDefeated; }
        private void OnDisable() { if (contact != null) contact.Defeated -= ShowDefeated; }
        private void FixedUpdate()
        {
            if (contact.IsDefeated || visual == null) return;
            Vector2 delta = body.position - previousPosition;
            previousPosition = body.position;
            if (Mathf.Abs(delta.x) > .00001f) visual.flipX = delta.x < 0;
            walking = delta.sqrMagnitude > .00000001f;
        }
        private void LateUpdate()
        {
            if (visual == null) return;
            FitVisual();
            if (contact.IsDefeated)
            {
                if (Time.unscaledTimeAsDouble >= hideAt) visual.enabled = false;
                return;
            }
            SetPose(aerial ? "Fly" : walking ? "Walk" : "Idle", aerial || walking ? moving : idle);
        }
        private void SetPose(string state, Sprite sprite) { Pose = state; if (visual != null) visual.sprite = sprite; }
        private void FitVisual()
        {
            if (visual == null || shape == null || !shape.enabled) return;
            // Art has a shared bottom pivot; use opaque height, not transparent canvas.
            float pixelHeight = aerial ? 196 : 156;
            float scale = shape.bounds.size.y / (pixelHeight / 100f);
            Vector3 parentScale = transform.lossyScale;
            visual.transform.localScale = new Vector3(scale / Mathf.Abs(parentScale.x), scale / Mathf.Abs(parentScale.y), 1);
            Vector3 feet = shape.bounds.center;
            feet.y = shape.bounds.min.y;
            visual.transform.position = feet;
        }
        private void ShowDefeated()
        {
            SetPose("Defeated", defeated);
            visual.enabled = true;
            hideAt = Time.unscaledTimeAsDouble + .45;
        }
    }
}
