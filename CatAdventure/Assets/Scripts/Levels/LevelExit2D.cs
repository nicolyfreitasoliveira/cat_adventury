using CatAdventure.Health;
using UnityEngine;

namespace CatAdventure.Levels
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class LevelExit2D : MonoBehaviour
    {
        [SerializeField] private LevelFlowController flow;
        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponentInParent<PlayerLifeController>();
            if (player != null && player.Session == flow.Session) flow.CompleteLevel();
        }
        private void OnTriggerStay2D(Collider2D other) => OnTriggerEnter2D(other);
        private void Reset() { GetComponent<BoxCollider2D>().isTrigger = true; }
    }
}
