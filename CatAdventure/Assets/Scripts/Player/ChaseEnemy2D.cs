using System.Collections.Generic;
using CatAdventure.Core;
using CatAdventure.Health;
using UnityEngine;

namespace CatAdventure.Player
{
    [RequireComponent(typeof(EnemyGroundMovement2D))]
    public sealed class ChaseEnemy2D : MonoBehaviour
    {
        [SerializeField, Min(0)] private float detectionRadius = 4f;
        [SerializeField, Min(0)] private float loseTargetRadius = 6f;
        [SerializeField, Min(0)] private float speed = 2.5f;
        [SerializeField, Min(0.02f)] private float stopDistance = 0.15f;
        [SerializeField] private LayerMask targetLayers = Physics2D.DefaultRaycastLayers;
        [SerializeField] private Animator animator;
        public Vector2 HomePosition { get; private set; }
        public bool IsReturning { get; private set; }
        public bool HasTarget => target != null;
        private PlayerLifeController target;
        private EnemyGroundMovement2D movement;
        private Rigidbody2D body;
        private readonly List<Collider2D> candidates = new List<Collider2D>(8);

        private void Awake()
        {
            movement = GetComponent<EnemyGroundMovement2D>();
            body = GetComponent<Rigidbody2D>();
            HomePosition = body.position;
        }

        private void FixedUpdate()
        {
            if (target != null && (!target.isActiveAndEnabled || target.Session == null || target.Session.State != SessionState.Playing ||
                Vector2.Distance(body.position, target.transform.position) > Mathf.Max(detectionRadius, loseTargetRadius)))
            {
                target = null;
                IsReturning = true;
            }
            if (IsReturning && Mathf.Abs(body.position.x - HomePosition.x) <= stopDistance) IsReturning = false;
            if (!IsReturning && target == null) DetectTarget();
            float destination = target != null ? target.transform.position.x : HomePosition.x;
            float distance = destination - body.position.x;
            bool moved = Mathf.Abs(distance) > stopDistance && movement.TryMove(distance, speed);
            if (animator != null) animator.SetFloat("Speed", moved ? speed : 0);
        }

        private void DetectTarget()
        {
            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(targetLayers);
            Physics2D.OverlapCircle(body.position, detectionRadius, filter, candidates);
            float nearest = float.PositiveInfinity;
            foreach (var candidate in candidates)
            {
                var life = candidate.GetComponentInParent<PlayerLifeController>();
                if (life == null || life.Session == null || life.Session.State != SessionState.Playing) continue;
                float distance = ((Vector2)life.transform.position - body.position).sqrMagnitude;
                if (distance < nearest) { nearest = distance; target = life; }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, Mathf.Max(detectionRadius, loseTargetRadius));
        }
    }
}
