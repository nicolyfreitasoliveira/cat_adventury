using UnityEngine;

namespace CatAdventure.Player
{
    [DisallowMultipleComponent, RequireComponent(typeof(PlatformEffector2D))]
    public sealed class OneWayPlatform2D : MonoBehaviour
    {
        public void Configure()
        {
            var surface = GetComponent<Collider2D>();
            var effector = GetComponent<PlatformEffector2D>();
            if (surface == null) return;
            surface.usedByEffector = true;
            effector.useColliderMask = false;
            effector.useOneWay = true;
            effector.useOneWayGrouping = true;
            effector.surfaceArc = 160f;
            effector.useSideFriction = false;
            effector.useSideBounce = false;
        }
        private void Awake() => Configure();
        private void Reset() => Configure();
        private void OnValidate() => Configure();
    }
}
