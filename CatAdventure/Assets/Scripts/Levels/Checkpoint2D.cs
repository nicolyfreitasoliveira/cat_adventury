using CatAdventure.Core;
using CatAdventure.Health;
using UnityEngine;
using UnityEngine.Events;

namespace CatAdventure.Levels
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Checkpoint2D : MonoBehaviour
    {
        [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 1f);
        [SerializeField] private UnityEvent onActivated = new UnityEvent();
        [SerializeField] private SpriteRenderer marker;
        private bool activated;
        private void OnTriggerEnter2D(Collider2D other)
        {
            var life = other.GetComponentInParent<PlayerLifeController>();
            if (life == null || life.Session == null || life.Session.State != SessionState.Playing) return;
            life.SetCheckpoint((Vector2)transform.position + spawnOffset);
            if (activated) return;
            activated = true;
            var visual = marker != null ? marker : GetComponent<SpriteRenderer>();
            if (visual != null) visual.color = Color.white;
            onActivated.Invoke();
        }
        private void Reset() { GetComponent<BoxCollider2D>().isTrigger = true; }
    }
}
