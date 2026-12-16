#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using CatAdventure.CameraSystem;
using CatAdventure.Collectibles;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Levels;
using CatAdventure.Player;
using CatAdventure.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CatAdventure.Tests
{
    public sealed class SandboxSystemsTests
    {
        private LevelFlowController flow;
        private GameSession session;
        private Keyboard keyboard;
        private InputTestContext inputContext;
        private const string ScenePath = "Assets/Scenes/Sandbox/Sandbox.unity";

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            inputContext = new InputTestContext();
            Time.timeScale = 1;
            foreach (var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            yield return null;
            yield return SceneManager.LoadSceneAsync(ScenePath);
            yield return null;
            flow = Object.FindAnyObjectByType<LevelFlowController>();
            Assert.That(flow, Is.Not.Null);
            session = flow.Session;
        }
        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            var scene = SceneManager.GetActiveScene();
            var empty = SceneManager.CreateScene("After Sandbox systems test");
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(scene);
            if (session != null) Object.Destroy(session.gameObject);
            inputContext?.Dispose();
            Time.timeScale = 1;
            yield return null;
        }
        private IEnumerator Reloaded(LevelFlowController previous)
        {
            float deadline = Time.realtimeSinceStartup + 10;
            do
            {
                yield return null;
                flow = Object.FindAnyObjectByType<LevelFlowController>();
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "Scene transition timed out.");
            } while (flow == null || flow == previous || flow.IsLoading);
            yield return null;
        }
        private IEnumerator StartGame()
        {
            var previous = flow;
            var start = Object.FindObjectsByType<Button>().Single(b => b.name == "Iniciar nova partida");
            start.onClick.Invoke();
            yield return Reloaded(previous);
            Assert.That(flow.Session, Is.SameAs(session), "Only one persistent session may survive reload.");
            Assert.That(Object.FindObjectsByType<GameSession>().Length, Is.EqualTo(1));
        }
        private PlayerLifeController Life => Object.FindAnyObjectByType<PlayerLifeController>();
        private void MoveTo(Vector2 position)
        {
            Life.GetComponent<PlayerController2D>().Teleport(position);
            Physics2D.SyncTransforms();
        }
        private static IEnumerator Tick() { yield return new WaitForSecondsRealtime(0.15f); }

        [UnityTest]
        public IEnumerator HeartsUpdateImmediatelyForDamageAndHealing()
        {
            yield return StartGame();
            var hearts = Object.FindObjectsByType<HeartGraphic>();
            Assert.That(hearts.Length, Is.EqualTo(3));
            Canvas.ForceUpdateCanvases();
            foreach (var heart in hearts)
            {
                var mesh = heart.canvasRenderer.GetMesh();
                Assert.That(mesh, Is.Not.Null);
                Assert.That(mesh.vertexCount, Is.GreaterThan(0), "A life icon must produce visible UI geometry.");
                Assert.That(mesh.bounds.size.x, Is.GreaterThan(10f));
                Assert.That(heart.canvasRenderer.cull, Is.False);
                var corners = new Vector3[4];
                heart.rectTransform.GetWorldCorners(corners);
                foreach (var corner in corners)
                    Assert.That(RectTransformUtility.RectangleContainsScreenPoint(
                        (RectTransform)heart.canvas.transform, RectTransformUtility.WorldToScreenPoint(null, corner)), Is.True,
                        "Life icons must fit inside the screen rather than clipping at a fixed reference height.");
                Object.Destroy(mesh);
            }
            Assert.That(hearts.Count(h => h.color.r > h.color.g), Is.EqualTo(3));
            Life.TakeDamage(Life.transform.position + Vector3.right);
            Assert.That(hearts.Count(h => h.color.r > h.color.g), Is.EqualTo(2));
            Assert.That(session.Heal(1), Is.True);
            Assert.That(hearts.Count(h => h.color.r > h.color.g), Is.EqualTo(3));
            Assert.That(Life.GetComponent<Rigidbody2D>().position.x, Is.LessThan(0));
            Assert.That(Object.FindObjectsByType<AudioSource>().Any(source => source.isPlaying), Is.True,
                "Existing damage sound must be routed through GameAudio.");
        }

        [UnityTest]
        public IEnumerator MenuStartPauseResumeAndVolumes()
        {
            Assert.That(session.State, Is.EqualTo(SessionState.Menu));
            Assert.That(Time.timeScale, Is.Zero);
            yield return StartGame();
            Assert.That(Object.FindObjectsByType<HeartGraphic>().Length, Is.EqualTo(3));
            keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
            yield return null;
            yield return null;
            Assert.That(session.State, Is.EqualTo(SessionState.Paused));
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(Life.GetComponent<Rigidbody2D>().simulated, Is.False);
            var buttons = Object.FindObjectsByType<Button>();
            var audio = Object.FindAnyObjectByType<GameAudio>();
            float before = audio.EffectsVolume;
            buttons.Single(b => b.name == "Efeitos -").onClick.Invoke();
            Assert.That(audio.EffectsVolume, Is.LessThan(before));
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            buttons.Single(b => b.name == "Continuar").onClick.Invoke();
            yield return null;
            Assert.That(Time.timeScale, Is.EqualTo(1));
            Assert.That(Life.GetComponent<Rigidbody2D>().simulated, Is.True);
            var previous = flow;
            float savedVolume = audio.EffectsVolume;
            flow.RestartLevel();
            yield return Reloaded(previous);
            Assert.That(Object.FindAnyObjectByType<GameAudio>().EffectsVolume, Is.EqualTo(savedVolume).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator CollectOnceRespawnRetainsItemsAndRestartResetsLevel()
        {
            yield return StartGame();
            int initialPickupCount = Object.FindObjectsByType<Collectible2D>().Length;
            var item = Object.FindObjectsByType<Collectible2D>().Single(c => c.name == "Collectible 1");
            MoveTo(item.transform.position);
            yield return Tick();
            Assert.That(session.Score, Is.EqualTo(10));
            Assert.That(session.Items, Is.EqualTo(1));
            Assert.That(item.gameObject.activeSelf, Is.False);
            Assert.That(Life.TakeDamage(Life.transform.position, true), Is.True);
            Assert.That(session.Score, Is.EqualTo(10));
            Assert.That(session.Lives, Is.EqualTo(2));
            Assert.That(Life.TakeDamage(), Is.False, "Invulnerability rejects duplicate damage.");
            var previous = flow;
            flow.RestartLevel();
            yield return Reloaded(previous);
            Assert.That(session.Score, Is.Zero);
            Assert.That(session.Items, Is.Zero);
            Assert.That(session.Lives, Is.EqualTo(2));
            Assert.That(Object.FindObjectsByType<Collectible2D>().Length, Is.EqualTo(initialPickupCount));
        }

        [UnityTest]
        public IEnumerator CheckpointDamageRespawnAndGameOver()
        {
            yield return StartGame();
            MoveTo(new Vector2(7.5f, 0.8f));
            yield return Tick();
            Assert.That(Life.RespawnPoint.x, Is.EqualTo(7.5f).Within(0.01f));
            var settings = new UnityEditor.SerializedObject(Life);
            settings.FindProperty("invulnerabilitySeconds").floatValue = 0.1f;
            settings.ApplyModifiedPropertiesWithoutUndo();
            MoveTo(new Vector2(10f, -4f));
            yield return Tick();
            Assert.That(session.Lives, Is.EqualTo(2), "Real void trigger must deal damage and respawn.");
            Assert.That(Life.transform.position.x, Is.EqualTo(7.5f).Within(0.05f));
            yield return Tick();
            Assert.That(Life.TakeDamage(Life.transform.position, true), Is.True);
            yield return Tick();
            Assert.That(Life.TakeDamage(Life.transform.position, true), Is.True);
            Assert.That(session.Lives, Is.Zero);
            Assert.That(session.State, Is.EqualTo(SessionState.GameOver));
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(Life.TakeDamage(), Is.False);
            yield return StartGame();
            Assert.That(session.Lives, Is.EqualTo(3));
        }

        [UnityTest]
        public IEnumerator ExitWinsOnceAndMenuCanStartAnotherGame()
        {
            yield return StartGame();
            session.Collect(200, 2);
            MoveTo(new Vector2(33f, 1f));
            yield return Tick();
            Assert.That(session.State, Is.EqualTo(SessionState.Victory));
            Assert.That(session.Score, Is.EqualTo(200));
            flow.CompleteLevel();
            Assert.That(session.Score, Is.EqualTo(200), "Repeated exit must not bank twice.");
            Object.FindObjectsByType<Button>().Single(b => b.name == "Menu inicial").onClick.Invoke();
            float deadline = Time.realtimeSinceStartup + 10;
            while (SceneManager.GetActiveScene().name != "MainMenu")
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline));
                yield return null;
            }
            yield return null;
            Assert.That(session.State, Is.EqualTo(SessionState.Menu));
            Object.FindObjectsByType<Button>().Single(b => b.name == "Iniciar aventura").onClick.Invoke();
            yield return Reloaded(flow);
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Level01_Neighborhood"));
            Assert.That(session.Score, Is.Zero);
        }

        [UnityTest]
        public IEnumerator CameraBoundsAndPatrolStayInConfiguredArea()
        {
            yield return StartGame();
            var camera = Object.FindAnyObjectByType<CameraFollow2D>();
            camera.ConfigureBounds(new Rect(-2, -1, 4, 2));
            Assert.That(camera.transform.position.x, Is.EqualTo(0).Within(0.01f));
            Assert.That(camera.transform.position.y, Is.EqualTo(0).Within(0.01f));
            var enemy = Object.FindObjectsByType<PatrolEnemy2D>().Single(e => e.name == "Dog Slow (placeholder)");
            float before = enemy.transform.position.x;
            yield return new WaitForSeconds(0.2f);
            Assert.That(enemy.transform.position.x, Is.GreaterThan(before));
            Assert.That(enemy.transform.position.x, Is.InRange(13f, 18f));
            camera.ConfigureBounds(new Rect(-12, -6, 36, 18));
            MoveTo(new Vector2(50f, 7f));
            yield return Tick();
            var lens = camera.GetComponent<Camera>();
            Assert.That(camera.transform.position.x + lens.orthographicSize * lens.aspect, Is.LessThanOrEqualTo(24.01f));
        }
    }
}
#endif
