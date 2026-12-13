using System;
using UnityEngine;

namespace CatAdventure.Player
{
    // Resource model only: no input, character identity, art or UI dependencies.
    [DisallowMultipleComponent]
    public sealed class PlayerEnergy : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maximum = 100f;
        [SerializeField, Min(0f)] private float sprintCostPerSecond = 20f;
        [SerializeField, Min(0f)] private float recoveryPerSecond = 8f;
        [Tooltip("Energy required to sprint again after exhaustion; prevents rapid run/walk flickering.")]
        [SerializeField, Min(0.01f)] private float resumeSprintAt = 20f;
        public float Maximum => Mathf.Max(1, maximum);
        public float Current { get; private set; }
        public bool IsExhausted { get; private set; }
        public bool CanSprint => !IsExhausted && Current > 0;
        public event Action Changed;

        private void Awake() => Refill();
        public void Refill()
        {
            Current = Maximum;
            IsExhausted = false;
            Changed?.Invoke();
        }
        // Invoked by the motor with scaled physics time, so pause never consumes/refills.
        public void Tick(float seconds, bool sprinting)
        {
            if (seconds <= 0 || float.IsNaN(seconds) || float.IsInfinity(seconds)) return;
            float before = Current;
            Current = Mathf.Clamp(Current + seconds * (sprinting && CanSprint ? -sprintCostPerSecond : recoveryPerSecond), 0, Maximum);
            UpdateExhaustion();
            if (!Mathf.Approximately(before, Current)) Changed?.Invoke();
        }
        public bool Restore(float amount)
        {
            if (amount <= 0 || float.IsNaN(amount) || float.IsInfinity(amount) || Current >= Maximum) return false;
            Current = Mathf.Min(Maximum, Current + amount);
            UpdateExhaustion();
            Changed?.Invoke();
            return true;
        }
        private void UpdateExhaustion()
        {
            if (Current <= 0) IsExhausted = true;
            else if (Current >= Mathf.Clamp(resumeSprintAt, 0.01f, Maximum)) IsExhausted = false;
        }
    }
}
