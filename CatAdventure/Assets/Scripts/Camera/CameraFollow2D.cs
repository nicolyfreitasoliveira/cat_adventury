using UnityEngine;

namespace CatAdventure.CameraSystem
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, -10f);
        [SerializeField, Min(0.001f)] private float smoothTime = 0.18f;
        [SerializeField] private bool lockVertical;
        [SerializeField] private float fixedVerticalPosition;
        private Vector3 velocity;
        [SerializeField] private bool useBounds;
        [SerializeField] private Rect bounds = new Rect(-12f, -6f, 36f, 18f);

        public void ConfigureBounds(Rect area) { bounds = area; useBounds = true; Snap(); }
        public void Snap()
        {
            velocity = Vector3.zero;
            if (target != null) transform.position = Constrain(DesiredPosition());
        }

        private Vector3 DesiredPosition()
        {
            var position = target.position + offset;
            if (lockVertical) position.y = fixedVerticalPosition;
            return position;
        }

        private Vector3 Constrain(Vector3 position)
        {
            if (!useBounds) return position;
            var camera = GetComponent<Camera>();
            float halfY = camera.orthographicSize;
            float halfX = halfY * camera.aspect;
            position.x = bounds.width <= halfX * 2f ? bounds.center.x : Mathf.Clamp(position.x, bounds.xMin + halfX, bounds.xMax - halfX);
            position.y = bounds.height <= halfY * 2f ? bounds.center.y : Mathf.Clamp(position.y, bounds.yMin + halfY, bounds.yMax - halfY);
            return position;
        }

        private void OnEnable()
        {
            Snap();
        }

        private void LateUpdate()
        {
            if (target != null)
                transform.position = Constrain(Vector3.SmoothDamp(transform.position,
                    Constrain(DesiredPosition()), ref velocity, smoothTime));
        }
    }
}
