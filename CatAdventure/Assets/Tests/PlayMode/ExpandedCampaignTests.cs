#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using CatAdventure.CameraSystem;
using CatAdventure.Collectibles;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Levels;
using CatAdventure.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CatAdventure.Tests
{
    public sealed class ExpandedCampaignTests
    {
        private InputTestContext inputContext;
        private Keyboard keyboard;
        private GameSession session;
        private static readonly string[] Scenes = { "Level01_Neighborhood", "Level02_Park", "Level03_Forest" };
        private static string Output => Path.GetFullPath(Path.Combine(Application.dataPath, "../../Validation"));

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            Time.timeScale = 1;
            foreach (var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            yield return null;
            inputContext = new InputTestContext();
            keyboard = InputSystem.AddDevice<Keyboard>("Expanded route test keyboard");
        }
        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1;
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            var previous = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("After expanded route test"));
            yield return SceneManager.UnloadSceneAsync(previous);
            foreach (var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            inputContext?.Dispose();
            yield return null;
        }
        private IEnumerator Load(int phase)
        {
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/Campaign/" + Scenes[phase] + ".unity");
            yield return null;
            session = Object.FindAnyObjectByType<GameSession>();
            session.NewGame();
            yield return new WaitForSeconds(.2f);
        }

        [UnityTest]
        public IEnumerator ParkStartsOnBranchAndCameraContainsArtAfterCheckpointRespawn()
        {
            yield return Load(0);
            var motor = Object.FindAnyObjectByType<PlayerController2D>();
            Assert.That(motor.IsGrounded, Is.True, "Initial branch must physically support the player.");
            Assert.That(motor.transform.position.y, Is.GreaterThan(6));
            var art = GameObject.Find("Park Artwork").GetComponentsInChildren<SpriteRenderer>();
            Assert.That(art.Length, Is.EqualTo(47));
            Assert.That(art.Count(r => r.name == "Tree Start"), Is.EqualTo(1));
            Assert.That(art.Count(r => r.name == "Gate End"), Is.EqualTo(1));
            Assert.That(art.All(r => Mathf.Approximately(r.transform.localScale.x, r.transform.localScale.y)), Is.True);
            Assert.That(Object.FindObjectsByType<Checkpoint2D>().Length, Is.EqualTo(3));
            // Original 24 fish + 15 healing pickups, plus ten energy sachets.
            Assert.That(Object.FindObjectsByType<Collectible2D>().Length, Is.EqualTo(49));
            var camera = Camera.main;
            Assert.That(camera.orthographicSize, Is.EqualTo(6.5f));
            var world = art[0].bounds;
            foreach (var renderer in art) world.Encapsulate(renderer.bounds);
            var checkpoints = Object.FindObjectsByType<Checkpoint2D>().OrderBy(c => c.transform.position.x).ToArray();
            var life = motor.GetComponent<PlayerLifeController>();
            motor.Teleport(checkpoints[1].transform.position);
            Physics2D.SyncTransforms();
            yield return new WaitForSeconds(.12f);
            float checkpointX = life.RespawnPoint.x;
            Assert.That(checkpointX, Is.EqualTo(checkpoints[1].transform.position.x).Within(.01f));
            motor.Teleport(new Vector2(checkpointX, -6));
            Physics2D.SyncTransforms();
            yield return new WaitForSeconds(.12f);
            Assert.That(life.transform.position.x, Is.EqualTo(checkpointX).Within(.02f));
            Assert.That(session.Lives, Is.EqualTo(2));
            var half = new Vector2(camera.orthographicSize * camera.aspect, camera.orthographicSize);
            Assert.That(camera.transform.position.x - half.x, Is.GreaterThanOrEqualTo(world.min.x - .01f));
            Assert.That(camera.transform.position.x + half.x, Is.LessThanOrEqualTo(world.max.x + .01f));
            Assert.That(camera.transform.position.y - half.y, Is.GreaterThanOrEqualTo(world.min.y - .01f));
            Assert.That(camera.transform.position.y + half.y, Is.LessThanOrEqualTo(world.max.y + .01f));
        }

        [UnityTest] public IEnumerator WalkWholeParkWithRealInput() => Walk(0);
        [UnityTest] public IEnumerator WalkWholeSecondLevelWithRealInput() => Walk(1);
        [UnityTest] public IEnumerator WalkWholeForestWithRealInput() => Walk(2);

        [UnityTest]
        public IEnumerator ProvisionalCamerasStayBoundedDuringClimbAndRespawn()
        {
            for (int phase = 1; phase <= 2; phase++)
            {
                yield return Load(phase);
                var motor = Object.FindAnyObjectByType<PlayerController2D>();
                var ladder = Object.FindObjectsByType<ClimbArea2D>().OrderBy(a => a.transform.position.x).First();
                motor.Teleport(ladder.transform.position);
                Physics2D.SyncTransforms();
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
                yield return new WaitForSeconds(.2f);
                Assert.That(motor.IsClimbing, Is.True);
                Assert.That(motor.GetComponent<Rigidbody2D>().gravityScale, Is.Zero);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                var checkpoint = Object.FindObjectsByType<Checkpoint2D>().OrderBy(a => a.transform.position.x).Last();
                motor.Teleport(checkpoint.transform.position);
                Physics2D.SyncTransforms();
                yield return new WaitForSeconds(.12f);
                var life = motor.GetComponent<PlayerLifeController>();
                motor.Teleport(new Vector2(life.RespawnPoint.x, -6));
                Physics2D.SyncTransforms();
                yield return new WaitForSeconds(.12f);
                Assert.That(session.Lives, Is.EqualTo(2));
                Assert.That(motor.transform.position.x, Is.EqualTo(checkpoint.transform.position.x).Within(.02f));
                var camera = Camera.main;
                var data = new UnityEditor.SerializedObject(Object.FindAnyObjectByType<LevelFlowController>());
                Rect bounds = data.FindProperty("cameraBounds").rectValue;
                float halfX = camera.orthographicSize * camera.aspect;
                Assert.That(camera.transform.position.x - halfX, Is.GreaterThanOrEqualTo(bounds.xMin - .01f));
                Assert.That(camera.transform.position.x + halfX, Is.LessThanOrEqualTo(bounds.xMax + .01f));
                Assert.That(camera.transform.position.y - camera.orthographicSize, Is.GreaterThanOrEqualTo(bounds.yMin - .01f));
                Assert.That(camera.transform.position.y + camera.orthographicSize, Is.LessThanOrEqualTo(bounds.yMax + .01f));
            }
        }

        [UnityTest]
        public IEnumerator CompleteCampaignFromBranchToHomeWithoutResetOrTeleport()
        {
            yield return Load(0);
            for(int phase=0;phase<3;phase++) yield return Walk(phase,true);
            Assert.That(session.State,Is.EqualTo(SessionState.Victory));
            Assert.That(Object.FindObjectsByType<UnityEngine.UI.Text>().Any(t=>t.text.Contains("Lar, doce lar!")),Is.True);
        }

        private IEnumerator Walk(int phase,bool continuous=false)
        {
            if(!continuous)yield return Load(phase);
            var motor = Object.FindAnyObjectByType<PlayerController2D>();
            var body = motor.GetComponent<Rigidbody2D>();
            float startX = body.position.x;
            float exitX = Object.FindAnyObjectByType<LevelExit2D>().transform.position.x;
            float distance = exitX - startX;
            Assert.That(distance, Is.InRange(700, 800));
            var terrain = GameObject.Find("Geometry").GetComponentsInChildren<Collider2D>().Where(c => !c.isTrigger).ToArray();
            var enemies = Object.FindObjectsByType<EnemyContact2D>();
            var hazards = Object.FindObjectsByType<DamageSource2D>().Where(h => h.transform.position.y > -3).ToArray();
            double started = Time.timeAsDouble;
            float lastProgressAt = Time.realtimeSinceStartup, bestX = startX;
            float deadline = Time.realtimeSinceStartup + 100;
            Directory.CreateDirectory(Output);
            // Speed up wall-clock validation only; physics step and movement speeds stay unchanged.
            Time.timeScale = 4;
            while (SceneManager.GetActiveScene().name == Scenes[phase] && session.State == SessionState.Playing)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "Physical traversal timed out.");
                float x = body.position.x;
                if (x > bestX + .2f) { bestX = x; lastProgressAt = Time.realtimeSinceStartup; }
                Assert.That(Time.realtimeSinceStartup - lastProgressAt, Is.LessThan(5), $"Blocked at x={x:F2}, y={body.position.y:F2}");
                float feet = motor.GetComponent<Collider2D>().bounds.min.y;
                bool obstacle = terrain.Any(c => (phase == 0 || !EnemyGroundMovement2D.IsOneWayTerrain(c)) &&
                    c.bounds.min.x > x - .05f && c.bounds.min.x < x + 1.45f &&
                    c.bounds.max.x > x + .3f && c.bounds.max.y > feet + .25f && c.bounds.min.y < body.position.y + 1.4f);
                bool enemyAhead = enemies.Any(e => e != null && !e.IsDefeated &&
                    e.transform.position.x > x - .1f && e.transform.position.x < x + 2 && Mathf.Abs(e.transform.position.y - body.position.y) < 1.8f);
                bool hazardAhead = hazards.Any(h => h.transform.position.x > x - .2f &&
                    h.transform.position.x < x + 2 && Mathf.Abs(h.transform.position.y - body.position.y) < 2);
                bool jump = motor.IsGrounded && (obstacle || enemyAhead || hazardAhead);
                InputSystem.QueueStateEvent(keyboard, jump ? new KeyboardState(Key.D, Key.Space) : new KeyboardState(Key.D));
                yield return null;
            }
            double elapsed = Time.timeAsDouble - started;
            Time.timeScale = 1;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            Assert.That(session.State, Is.Not.EqualTo(SessionState.GameOver), $"Real traversal exhausted three lives at x={bestX:F2} after {elapsed:F2}s.");
            Assert.That(bestX, Is.GreaterThan(exitX - 2), "Must reach the real exit trigger without teleporting.");
            Assert.That(elapsed, Is.InRange(120, 210), "Expected a roughly 2Ã¢â‚¬â€œ3 minute route with normal walking and physical jumps.");
            File.AppendAllText(Path.Combine(Output, "expanded-traversal.txt"),
                $"{Scenes[phase]}: distance={distance:F2}; gameSeconds={elapsed:F2}; lives={session.Lives}; score={session.Score}; real input; timeScale=4; no teleport/life override\n");
            yield return null;
            if (phase < 2) Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(Scenes[phase + 1]));
            else Assert.That(session.State, Is.EqualTo(SessionState.Victory));
        }
    }
}
#endif
