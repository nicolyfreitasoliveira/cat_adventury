using System;
using CatAdventure.Core;
using UnityEngine;

namespace CatAdventure.Levels
{
    // Reads only this level's item count. Healing/energy/defeat scores never count.
    [DisallowMultipleComponent]
    public sealed class LevelObjective : MonoBehaviour
    {
        [SerializeField] private LevelDefinition definition;
        private GameSession session;
        public int Required => definition != null ? definition.RequiredItems : 0;
        public int Progress => session == null ? 0 : session.IsLevelCommitted ? Required : Mathf.Min(Required, session.LevelItems);
        public bool IsComplete => Required == 0 || session != null && (session.IsLevelCommitted || session.LevelItems >= Required);
        public event Action Changed;
        public void Bind(GameSession source, LevelDefinition settings)
        {
            if (session != null) session.Changed -= Refresh;
            definition = settings; session = source;
            if (session != null) session.Changed += Refresh;
            Refresh();
        }
        private void Refresh() => Changed?.Invoke();
        private void OnDestroy() { if (session != null) session.Changed -= Refresh; }
    }
}
