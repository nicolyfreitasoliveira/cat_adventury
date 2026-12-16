using System.Collections;
using CatAdventure.CameraSystem;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Input;
using CatAdventure.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace CatAdventure.Levels
{
    public sealed class LevelFlowController : MonoBehaviour
    {
        [Tooltip("Ordered scene paths from Build Profiles. Supports 3 to 5 future levels; Sandbox alone ends in victory.")]
        [SerializeField] private string[] levelScenes = { "Assets/Scenes/Sandbox/Sandbox.unity" };
        [SerializeField] private string menuScene = "Assets/Scenes/Sandbox/Sandbox.unity";
        [SerializeField] private PlayerLifeController player;
        [SerializeField] private Transform initialSpawn;
        [SerializeField] private CameraFollow2D followCamera;
        [SerializeField] private Rect cameraBounds = new Rect(-12f, -6f, 36f, 18f);
        [SerializeField] private GameSession session;
        [SerializeField, Min(1)] private int startingLives = 3;
        [SerializeField] private LevelDefinition definition;
        [SerializeField] private LevelObjective objective;
        public LevelDefinition Definition => definition;
        public LevelObjective Objective => objective;
        public bool CanCompleteLevel => objective == null || objective.IsComplete;
        public string LevelTitle => definition == null ? "Sandbox tecnica" : definition.Title + " | " +
            (definition.Character != null ? definition.Character.DisplayName : "");
        public GameSession Session => session;
        public PlayerEnergy Energy => player.GetComponent<PlayerEnergy>();
        public bool IsLoading { get; private set; }
        private InputAction pause;
        private Vector2? pausedVelocity;

        private void Awake()
        {
            // Resolve only at scene composition; no per-frame global lookups or static references.
            if (session == null) session = FindAnyObjectByType<GameSession>();
            if (session == null)
            {
                session = new GameObject("Game Session").AddComponent<GameSession>();
                session.ConfigureStartingLives(startingLives);
            }
            session.Changed += ApplyState;
            player.Initialize(session, initialSpawn.position);
            if (definition != null)
            {
                var appearance = player.GetComponent<CharacterAppearance>();
                if (appearance != null) appearance.Apply(definition.Character);
                if (objective != null) objective.Bind(session, definition);
            }
            player.Respawned += OnRespawn;
            followCamera.ConfigureBounds(cameraBounds);
            pause = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            pause.AddBinding("<Gamepad>/start");
            pause.performed += TogglePause;
            pause.Enable();
            session.SetState(session.State);
        }

        private void OnRespawn() { followCamera.Snap(); }
        private void TogglePause(InputAction.CallbackContext context)
        {
            if (IsLoading) return;
            if (session.State == SessionState.Playing) session.SetState(SessionState.Paused);
            else if (session.State == SessionState.Paused) Resume();
        }
        public void Resume() { if (!IsLoading) session.SetState(SessionState.Playing); }
        public void StartGame()
        {
            if (IsLoading) return;
            session.NewGame();
            Load(levelScenes[0], true);
        }
        public void RestartLevel()
        {
            if (IsLoading || session.Lives <= 0) return;
            session.SetState(SessionState.Playing);
            Load(SceneManager.GetActiveScene().path, true);
        }
        public void ReturnToMenu()
        {
            if (IsLoading) return;
            session.SetState(SessionState.Menu);
            Load(menuScene, true);
        }
        public void CompleteLevel()
        {
            if (IsLoading || !CanCompleteLevel || session.State != SessionState.Playing) return;
            int index = System.Array.IndexOf(levelScenes, SceneManager.GetActiveScene().path);
            if (index < 0)
            {
                Debug.LogError("Current scene is absent from the level sequence.", this);
                session.SetState(SessionState.Paused);
                return;
            }
            if (index + 1 < levelScenes.Length && !Application.CanStreamedLevelBeLoaded(levelScenes[index + 1]))
            {
                Debug.LogError("Next scene must be enabled in Build Profiles: " + levelScenes[index + 1], this);
                return;
            }
            if (!session.CompleteLevel()) return;
            if (index + 1 >= levelScenes.Length) session.SetState(SessionState.Victory);
            else Load(levelScenes[index + 1], true);
        }

        private void Load(string path, bool resetLevel)
        {
            if (!Application.CanStreamedLevelBeLoaded(path))
            {
                Debug.LogError("Add this scene to Build Profiles before loading: " + path, this);
                session.SetState(SessionState.Paused);
                return;
            }
            IsLoading = true;
            ApplyState();
            StartCoroutine(LoadScene(path, resetLevel));
        }
        private IEnumerator LoadScene(string path, bool resetLevel)
        {
            // Reset before activation, so the new scene's HUD always sees the correct totals.
            if (resetLevel) session.ResetLevel();
            yield return SceneManager.LoadSceneAsync(path);
        }
        private void FixedUpdate()
        {
            // A sprint off either edge can miss the finite fall trigger at y = -6.
            if (definition != null && !IsLoading && session.State == SessionState.Playing &&
                player.transform.position.y < -6.5f)
                player.TakeDamage(player.transform.position, true);
        }

        private void ApplyState()
        {
            bool playing = session.State == SessionState.Playing && !IsLoading;
            player.GetComponent<PlayerInputReader>().enabled = playing;
            // Disabling the motor clears velocity and jump state. Pause freezes physics instead.
            player.GetComponent<PlayerController2D>().enabled = playing ||
                (!IsLoading && session.State == SessionState.Paused);
            var body = player.GetComponent<Rigidbody2D>();
            if (session.State == SessionState.Paused && body.simulated && !IsLoading)
                pausedVelocity = body.linearVelocity;
            body.simulated = playing;
            if (playing && pausedVelocity.HasValue)
                body.linearVelocity = pausedVelocity.Value;
            if (session.State != SessionState.Paused || IsLoading)
                pausedVelocity = null;
        }
        private void OnDestroy()
        {
            if (session != null) session.Changed -= ApplyState;
            if (player != null) player.Respawned -= OnRespawn;
            pause?.Dispose();
        }
    }
}
