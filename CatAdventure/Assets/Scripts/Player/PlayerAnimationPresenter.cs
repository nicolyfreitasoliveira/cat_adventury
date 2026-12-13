using CatAdventure.Health;
using CatAdventure.Input;
using UnityEngine;

namespace CatAdventure.Player
{
    [RequireComponent(typeof(PlayerController2D))]
    public sealed class PlayerAnimationPresenter : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField, Min(0f)] private float hurtPoseSeconds = 0.35f;
        private float hurtUntil;
        private float landingUntil;
        private bool dead, sampled, wasGrounded, wasClimbing;
        private bool descended;
        private PlayerController2D motor;
        private Rigidbody2D body;
        private PlayerLifeController life;
        private PlayerInputReader input;
        private void Awake()
        {
            motor = GetComponent<PlayerController2D>();
            body = GetComponent<Rigidbody2D>();
            life = GetComponent<PlayerLifeController>();
            input = GetComponent<PlayerInputReader>();
        }
        private void OnEnable()
        {
            motor.Jumped += Jump;
            if (life != null) { life.Damaged += Damage; life.Died += Death; life.Respawned += ResetPresentation; }
        }
        private void OnDisable()
        {
            motor.Jumped -= Jump;
            if (life != null) { life.Damaged -= Damage; life.Died -= Death; life.Respawned -= ResetPresentation; }
        }
        private void Update()
        {
            if (animator == null) return;
            if (!motor.IsGrounded && !motor.IsClimbing && body.linearVelocity.y < -.1f) descended = true;
            if (sampled && !wasGrounded && motor.IsGrounded && !wasClimbing && descended)
                landingUntil = Time.time + .12f;
            if (motor.IsGrounded || motor.IsClimbing) descended = false;
            sampled = true;
            wasGrounded = motor.IsGrounded;
            wasClimbing = motor.IsClimbing;
            // Flip only the art. The Rigidbody2D, collider and root transform stay intact.
            if (visual != null && input != null && Mathf.Abs(input.Move.x) > 0.1f)
                visual.flipX = input.Move.x < 0;
            animator.SetFloat("Speed", Mathf.Abs(body.linearVelocity.x));
            animator.SetFloat("VerticalSpeed", body.linearVelocity.y);
            animator.SetBool("Grounded", motor.IsGrounded);
            animator.SetBool("Running", motor.IsRunning);
            animator.SetBool("Climbing", motor.IsClimbing);
            animator.SetBool("Hurt", Time.time < hurtUntil);
            animator.SetBool("Landing", motor.IsGrounded && Time.time < landingUntil);
            animator.SetBool("Dead", dead);
        }
        private void Jump() { if (animator != null) animator.SetTrigger("Jump"); }
        private void Damage()
        {
            hurtUntil = Time.time + hurtPoseSeconds;
            if (animator != null) animator.SetTrigger("Damage");
        }
        private void Death()
        {
            dead = true;
            if (animator == null) return;
            animator.SetBool("Dead", true);
            animator.SetTrigger("Death");
            // Game Over sets timeScale=0 before Died is emitted.
            animator.Play("Die", 0, 0);
            animator.Update(0);
        }
        private void ResetPresentation()
        {
            dead = sampled = descended = false;
            hurtUntil = landingUntil = 0;
            if (animator == null) return;
            animator.SetBool("Dead", false);
            animator.SetBool("Hurt", false);
            animator.SetBool("Landing", false);
            foreach (string trigger in new[] { "Jump", "Damage", "Death" }) animator.ResetTrigger(trigger);
        }
    }
}
