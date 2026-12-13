using UnityEngine;

namespace CatAdventure.Player
{
    [CreateAssetMenu(menuName = "CatAdventure/Character Definition")]
    public sealed class CharacterDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private RuntimeAnimatorController controller;
        [SerializeField] private Sprite idle;
        [SerializeField] private Vector3 visualScale = new Vector3(1.1875f, 1.1875f, 1);
        [SerializeField] private Vector3 feetOffset = new Vector3(0, -0.7f, 0);
        public string DisplayName => displayName;
        public RuntimeAnimatorController Controller => controller;
        public Sprite Idle => idle;
        public Vector3 VisualScale => visualScale;
        public Vector3 FeetOffset => feetOffset;
    }
}
