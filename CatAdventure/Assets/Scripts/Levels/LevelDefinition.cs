using CatAdventure.Player;
using UnityEngine;

namespace CatAdventure.Levels
{
    [CreateAssetMenu(menuName = "CatAdventure/Level Definition")]
    public sealed class LevelDefinition : ScriptableObject
    {
        [SerializeField] private string title;
        [SerializeField] private CharacterDefinition character;
        [SerializeField, Min(0)] private int requiredItems = 3;
        public string Title => title;
        public CharacterDefinition Character => character;
        public int RequiredItems => Mathf.Max(0, requiredItems);
    }
}
