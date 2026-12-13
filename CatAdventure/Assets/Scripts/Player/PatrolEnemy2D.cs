using UnityEngine;

namespace CatAdventure.Player
{
    [RequireComponent(typeof(EnemyGroundMovement2D))]
    public sealed class PatrolEnemy2D : MonoBehaviour
    {
        [SerializeField] private Vector2 leftPoint = new Vector2(13f, 0.6f);
        [SerializeField] private Vector2 rightPoint = new Vector2(18f, 0.6f);
        [SerializeField, Min(0f)] private float speed = 2f;
        [SerializeField] private bool useSpawnRelativeRange;
        [SerializeField, Min(0f)] private float patrolDistance = 4f;
        [SerializeField] private Animator animator;
        private Rigidbody2D body;
        private EnemyGroundMovement2D movement;
        private bool goingRight = true;
        private void Awake()
        {
            body = GetComponent<Rigidbody2D>(); movement = GetComponent<EnemyGroundMovement2D>();
            if (useSpawnRelativeRange)
            {
                leftPoint = body.position + Vector2.left * patrolDistance * 0.5f;
                rightPoint = body.position + Vector2.right * patrolDistance * 0.5f;
            }
        }
        private void FixedUpdate()
        {
            Vector2 target = goingRight ? rightPoint : leftPoint;
            bool arrived = Mathf.Abs(body.position.x - target.x) <= Mathf.Max(0.02f, speed * Time.fixedDeltaTime);
            bool moved = !arrived && movement.TryMove(target.x - body.position.x, speed);
            if (arrived || !moved)
            {
                goingRight = !goingRight;
                target = goingRight ? rightPoint : leftPoint;
                moved = movement.TryMove(target.x - body.position.x, speed);
            }
            if (animator != null) animator.SetFloat("Speed", moved ? speed : 0);
        }
    }
}
