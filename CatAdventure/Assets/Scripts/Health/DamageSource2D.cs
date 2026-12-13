using UnityEngine;

namespace CatAdventure.Health
{
    public sealed class DamageSource2D : MonoBehaviour
    {
        [Tooltip("Enable only for void/kill zones. Normal contact applies knockback in place.")]
        [SerializeField] private bool returnToCheckpoint;
        private void OnTriggerEnter2D(Collider2D other) => Hit(other);
        private void OnTriggerStay2D(Collider2D other) => Hit(other);
        private void OnCollisionEnter2D(Collision2D other) => Hit(other.collider);
        private void OnCollisionStay2D(Collision2D other) => Hit(other.collider);
        private void Hit(Collider2D other)
        {
            var life = other.GetComponentInParent<PlayerLifeController>();
            if (life != null) life.TakeDamage(transform.position, returnToCheckpoint);
        }
    }
}
