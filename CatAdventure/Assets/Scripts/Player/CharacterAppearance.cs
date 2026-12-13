using UnityEngine;

namespace CatAdventure.Player
{
    // Scene composition only. No input binding or character-switch mechanic.
    [DisallowMultipleComponent, RequireComponent(typeof(PlayerController2D))]
    public sealed class CharacterAppearance : MonoBehaviour
    {
        [SerializeField] private CharacterDefinition definition;
        public CharacterDefinition Definition => definition;
        private void Awake() => Apply(definition);
        public void Apply(CharacterDefinition character)
        {
            if (character == null) return;
            definition = character;
            var visual = transform.Find("Character Visual");
            var animator = GetComponent<Animator>();
            if (visual == null || animator == null) return;
            animator.runtimeAnimatorController = character.Controller;
            visual.localPosition = character.FeetOffset;
            visual.localScale = character.VisualScale;
            var renderer = visual.GetComponent<SpriteRenderer>();
            renderer.sprite = character.Idle;
            renderer.flipX = false;
        }
    }
}
