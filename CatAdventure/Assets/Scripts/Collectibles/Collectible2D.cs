using System;
using CatAdventure.Health;
using CatAdventure.Player;
using CatAdventure.Core;
using UnityEngine;
using UnityEngine.Events;

namespace CatAdventure.Collectibles
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Collectible2D : MonoBehaviour
    {
        [SerializeField, Min(0)] private int points = 10;
        [SerializeField, Min(0)] private int itemCount = 1;
        [Tooltip("Positive values turn this into a healing pickup. It is kept when life is already full.")]
        [SerializeField, Min(0)] private int healingLives;
        [SerializeField, Min(0f)] private float energyAmount;
        [SerializeField] private UnityEvent onCollected = new UnityEvent();
        public event Action<Vector3> Collected;
        private bool consumed;
        private void OnTriggerEnter2D(Collider2D other)
        {
            TryCollect(other.GetComponentInParent<PlayerLifeController>());
        }
        private void OnTriggerStay2D(Collider2D other)
        {
            if (healingLives > 0 || energyAmount > 0) TryCollect(other.GetComponentInParent<PlayerLifeController>());
        }
        private void TryCollect(PlayerLifeController life)
        {
            if (consumed || life == null || life.Session == null || life.Session.State != SessionState.Playing) return;
            if (healingLives > 0)
            {
                if (!life.Session.Heal(healingLives)) return;
                if (points > 0 || itemCount > 0) life.Session.Collect(points, itemCount);
            }
            else if (energyAmount > 0)
            {
                var energy = life.GetComponent<PlayerEnergy>();
                if (energy == null || !energy.Restore(energyAmount)) return;
                if (points > 0 || itemCount > 0) life.Session.Collect(points, itemCount);
            }
            else if (!life.Session.Collect(points, itemCount)) return;
            consumed = true;
            onCollected.Invoke();
            Collected?.Invoke(transform.position);
            // A short expanding geometric flash; audio is owned by the scene service.
            var flash = new GameObject("Collection feedback");
            flash.transform.position = transform.position;
            flash.transform.localScale = transform.lossyScale;
            SpriteRenderer source = null;
            foreach (var candidate in GetComponentsInChildren<SpriteRenderer>())
                if (candidate.enabled) { source = candidate; break; }
            var renderer = flash.AddComponent<SpriteRenderer>();
            if (source != null)
            {
                renderer.sprite = source.sprite; renderer.color = Color.white;
                renderer.sortingOrder = source.sortingOrder + 1;
                flash.transform.localScale = source.transform.lossyScale;
            }
            flash.AddComponent<CollectionFeedback>();
            gameObject.SetActive(false);
        }
        private void Reset() { GetComponent<BoxCollider2D>().isTrigger = true; }
    }
}
