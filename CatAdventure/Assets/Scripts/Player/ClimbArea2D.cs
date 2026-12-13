using UnityEngine;

namespace CatAdventure.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class ClimbArea2D : MonoBehaviour
    {
        private void Reset() => GetComponent<BoxCollider2D>().isTrigger = true;
        private void OnValidate() => GetComponent<BoxCollider2D>().isTrigger = true;
    }
}
