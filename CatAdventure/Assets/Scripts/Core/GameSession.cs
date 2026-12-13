using System;
using UnityEngine;

namespace CatAdventure.Core
{
    public enum SessionState { Menu, Playing, Paused, Victory, GameOver }

    // Persistent data only. Scene references remain owned by LevelFlowController.
    public sealed class GameSession : MonoBehaviour
    {
        [SerializeField, Min(1)] private int startingLives = 3;
        public int Lives { get; private set; }
        public int MaximumLives => Mathf.Max(1, startingLives);
        public int Score => bankedScore + LevelScore;
        public int Items => bankedItems + LevelItems;
        public int LevelScore { get; private set; }
        public int LevelItems { get; private set; }
        public SessionState State { get; private set; } = SessionState.Menu;
        public bool HasAudioSettings { get; private set; }
        public float MusicVolume { get; private set; }
        public float EffectsVolume { get; private set; }
        public event Action Changed;
        private int bankedScore, bankedItems;
        private bool levelCommitted;
        public bool IsLevelCommitted => levelCommitted;

        private void Awake()
        {
            Lives = Mathf.Max(1, startingLives);
            DontDestroyOnLoad(gameObject);
        }
        public void SetAudioVolumes(float music, float effects)
        {
            MusicVolume = Mathf.Clamp01(music);
            EffectsVolume = Mathf.Clamp01(effects);
            HasAudioSettings = true;
        }
        public void ConfigureStartingLives(int value)
        {
            startingLives = Mathf.Max(1, value);
            Lives = startingLives;
        }

        public void NewGame()
        {
            Lives = Mathf.Max(1, startingLives);
            bankedScore = bankedItems = 0;
            ResetLevel();
            SetState(SessionState.Playing);
        }

        public void ResetLevel()
        {
            LevelScore = LevelItems = 0;
            levelCommitted = false;
            Changed?.Invoke();
        }

        public bool Collect(int points, int items)
        {
            if (State != SessionState.Playing || levelCommitted) return false;
            LevelScore += Mathf.Max(0, points);
            LevelItems += Mathf.Max(0, items);
            Changed?.Invoke();
            return true;
        }

        public bool LoseLife(int amount = 1)
        {
            if (State != SessionState.Playing) return false;
            Lives = Mathf.Max(0, Lives - Mathf.Max(1, amount));
            if (Lives == 0) SetState(SessionState.GameOver);
            else Changed?.Invoke();
            return true;
        }

        public bool Heal(int amount)
        {
            if (State != SessionState.Playing || amount <= 0 || Lives >= MaximumLives) return false;
            Lives = Mathf.Min(MaximumLives, Lives + amount);
            Changed?.Invoke();
            return true;
        }

        public bool AddScore(int points) => Collect(points, 0);

        public bool CompleteLevel()
        {
            if (State != SessionState.Playing || levelCommitted) return false;
            bankedScore += LevelScore;
            bankedItems += LevelItems;
            LevelScore = LevelItems = 0;
            levelCommitted = true;
            Changed?.Invoke();
            return true;
        }

        public void SetState(SessionState state)
        {
            State = state;
            Time.timeScale = state == SessionState.Playing ? 1f : 0f;
            Changed?.Invoke();
        }

        private void OnDestroy() { Time.timeScale = 1f; }
    }
}
