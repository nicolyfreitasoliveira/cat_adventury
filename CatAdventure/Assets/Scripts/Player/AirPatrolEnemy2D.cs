using UnityEngine;

namespace CatAdventure.Player
{
    [DisallowMultipleComponent, RequireComponent(typeof(Rigidbody2D), typeof(EnemyContact2D))]
    public sealed class AirPatrolEnemy2D : MonoBehaviour
    {
        [SerializeField, Min(0)] private float speed = 2f;
        [SerializeField, Min(0)] private float patrolDistance = 4f;
        [SerializeField] private Vector2 direction = Vector2.right;
        private Rigidbody2D body;
        private EnemyContact2D contact;
        private Vector2 origin;
        private bool positive = true;
        private void Awake()
        {
            body = GetComponent<Rigidbody2D>(); contact = GetComponent<EnemyContact2D>(); origin = body.position;
        }
        private void FixedUpdate()
        {
            if (contact.IsDefeated || speed <= 0 || patrolDistance <= 0) return;
            Vector2 axis = direction.sqrMagnitude > 0 ? direction.normalized : Vector2.right;
            Vector2 target = origin + axis * (positive ? 0.5f : -0.5f) * patrolDistance;
            body.MovePosition(Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime));
            if (Vector2.Distance(body.position, target) <= speed * Time.fixedDeltaTime) positive = !positive;
        }
    }
}
