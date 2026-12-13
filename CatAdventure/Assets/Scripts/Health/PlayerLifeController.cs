using System;
using CatAdventure.Core;
using CatAdventure.Player;
using UnityEngine;
using UnityEngine.Events;

namespace CatAdventure.Health
{
    [RequireComponent(typeof(PlayerController2D))]
    public sealed class PlayerLifeController : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float invulnerabilitySeconds = 1.5f;
        [SerializeField] private Vector2 knockbackSpeed = new Vector2(6f, 5f);
        [SerializeField, Min(0.02f)] private float knockbackControlLock = 0.25f;
        [SerializeField, Min(1f)] private float blinkFrequency = 12f;
        [SerializeField] private UnityEvent onDamage = new UnityEvent();
        [SerializeField] private UnityEvent onDeath = new UnityEvent();
        public event Action Damaged;
        public event Action Died;
        public event Action Respawned;
        public GameSession Session { get; private set; }
        public Vector2 RespawnPoint { get; private set; }
        public bool IsInvulnerable => Time.timeAsDouble < protectedUntil;
        public float InvulnerabilitySeconds => invulnerabilitySeconds;
        private double protectedUntil;
        private bool processingDamage;
        private SpriteRenderer[] visuals;
        private Color[] colors;

        private void Awake()
        {
            visuals = GetComponentsInChildren<SpriteRenderer>();
            colors = new Color[visuals.Length];
            for (int i = 0; i < visuals.Length; i++) colors[i] = visuals[i].color;
        }

        public void Initialize(GameSession session, Vector2 spawn)
        {
            Session = session;
            RespawnPoint = spawn;
        }

        public void SetCheckpoint(Vector2 position) { RespawnPoint = position; }

        public bool TakeDamage() => TakeDamage((Vector2)transform.position + Vector2.left);

        public bool TakeDamage(Vector2 impactPosition, bool returnToCheckpoint = false, int amount = 1)
        {
            if (Session == null || Session.State != SessionState.Playing || processingDamage) return false;
            // Falling must still return a protected player to safety. It must not charge
            // another life for the same impact while invulnerability is active.
            if (IsInvulnerable)
            {
                if (returnToCheckpoint) Respawn();
                return false;
            }
            processingDamage = true;
            protectedUntil = Time.timeAsDouble + invulnerabilitySeconds;
            Session.LoseLife(amount);
            onDamage.Invoke();
            Damaged?.Invoke();
            if (Session.Lives == 0)
            {
                onDeath.Invoke();
                Died?.Invoke();
            }
            else if (returnToCheckpoint) Respawn();
            else
            {
                float direction = transform.position.x >= impactPosition.x ? 1f : -1f;
                GetComponent<PlayerController2D>().ApplyKnockback(
                    new Vector2(direction * Mathf.Abs(knockbackSpeed.x), Mathf.Abs(knockbackSpeed.y)), knockbackControlLock);
            }
            processingDamage = false;
            return true;
        }

        private void Respawn()
        {
            GetComponent<PlayerController2D>().Teleport(RespawnPoint);
            Respawned?.Invoke();
        }

        private void Update()
        {
            float alpha = IsInvulnerable && Mathf.FloorToInt(Time.time * blinkFrequency) % 2 == 0 ? 0.3f : 1f;
            for (int i = 0; i < visuals.Length; i++)
                if (visuals[i] != null) visuals[i].color = new Color(colors[i].r, colors[i].g, colors[i].b, colors[i].a * alpha);
        }

        private void OnDisable()
        {
            if (visuals == null) return;
            for (int i = 0; i < visuals.Length; i++) if (visuals[i] != null) visuals[i].color = colors[i];
        }
    }
}
