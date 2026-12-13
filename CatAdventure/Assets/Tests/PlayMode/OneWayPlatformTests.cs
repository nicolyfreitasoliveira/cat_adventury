#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using CatAdventure.Core;
using CatAdventure.Health;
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
    public sealed class OneWayPlatformTests
    {
        private GameObject arena;
        private PlayerController2D motor;
        private Rigidbody2D body;
        private Collider2D player, floor;
        private GameSession session;
        private Keyboard keyboard;
        private InputTestContext inputContext;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            Time.timeScale = 1;
            inputContext = new InputTestContext();
            keyboard = InputSystem.AddDevice<Keyboard>("One-way platform test keyboard");
            arena = new GameObject("One-way platform arena");
            session = new GameObject("One-way test session").AddComponent<GameSession>();
            session.NewGame();
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxPlayer.prefab");
            var instance = Object.Instantiate(prefab, new Vector3(-100, .72f), Quaternion.identity, arena.transform);
            motor = instance.GetComponent<PlayerController2D>();
            body = instance.GetComponent<Rigidbody2D>();
            player = instance.GetComponent<Collider2D>();
            instance.GetComponent<PlayerLifeController>().Initialize(session, new Vector2(-108, .72f));
            floor = Box("Solid floor", new Vector2(-100, -.5f), new Vector2(40, 1));
            yield return Keys();
            yield return new WaitForSeconds(.15f);
        }
        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1;
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            if (arena != null) Object.Destroy(arena);
            var previous = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("After one-way test " + System.Guid.NewGuid().ToString("N")));
            yield return SceneManager.UnloadSceneAsync(previous);
            if (session != null) Object.Destroy(session.gameObject);
            inputContext?.Dispose();
            yield return null;
        }
        private BoxCollider2D Box(string name, Vector2 position, Vector2 size)
        {
            var item = new GameObject(name); item.transform.SetParent(arena.transform);
            item.transform.position = position;
            var collider = item.AddComponent<BoxCollider2D>(); collider.size = size; return collider;
        }
        private BoxCollider2D Platform(string name = "One-way platform", float top = 2.1f, float x = -100, float thickness = .2f)
        {
            var collider = Box(name, new Vector2(x, top - thickness / 2), new Vector2(3, thickness));
            collider.gameObject.AddComponent<OneWayPlatform2D>().Configure();
            return collider;
        }
        private void Move(Vector2 position)
        {
            motor.Teleport(position); Physics2D.SyncTransforms();
        }
        private IEnumerator Keys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            yield return null;
            yield return new WaitForFixedUpdate();
            yield return null;
        }
        private IEnumerator Stand(float top)
        {
            yield return Keys(); Move(new Vector2(-100, top + .72f));
            yield return new WaitForSeconds(.15f);
            Assert.That(motor.IsGrounded, Is.True);
        }

        [UnityTest]
        public IEnumerator WalksInFrontOfBenchesFountainsAndCratesWithoutLateralBlocking()
        {
            Platform("Bench seat", .92f, -102, .23f);
            Platform("Fountain base", .97f, -98, .94f);
            Platform("Wooden crate", 1.51f, -94, 1.46f);
            Move(new Vector2(-106, .72f));
            yield return Keys(Key.D);
            yield return new WaitForSeconds(2.9f);
            yield return Keys();
            Assert.That(body.position.x, Is.GreaterThan(-92));
            Assert.That(body.position.y, Is.EqualTo(.7f).Within(.08f));
        }

        [UnityTest]
        public IEnumerator JumpsThroughUndersideAndLandsOnTop()
        {
            var platform = Platform();
            yield return Keys(Key.Space);
            yield return new WaitForSeconds(.3f);
            Assert.That(player.bounds.min.y, Is.GreaterThan(platform.bounds.max.y));
            yield return Keys();
            yield return new WaitForSeconds(.5f);
            Assert.That(motor.IsGrounded, Is.True);
            Assert.That(player.bounds.min.y, Is.EqualTo(2.1f).Within(.04f));
        }

        [UnityTest]
        public IEnumerator DropsOnlySupportingPlatformRestoresCollisionAndCanLandAgain()
        {
            var platform = Platform();
            var neighbor = Platform("Neighbor", 2.1f, -95);
            yield return Stand(2.1f);
            yield return Keys(Key.S);
            Assert.That(Physics2D.GetIgnoreCollision(player, platform), Is.True);
            Assert.That(Physics2D.GetIgnoreCollision(player, neighbor), Is.False);
            Assert.That(Physics2D.GetIgnoreCollision(player, floor), Is.False);
            yield return new WaitForSeconds(.6f);
            Assert.That(Physics2D.GetIgnoreCollision(player, platform), Is.False);
            Assert.That(player.bounds.min.y, Is.EqualTo(0).Within(.04f));
            yield return Keys();
            yield return Keys(Key.Space);
            yield return new WaitForSeconds(.9f);
            Assert.That(player.bounds.min.y, Is.EqualTo(2.1f).Within(.04f));
        }

        [UnityTest]
        public IEnumerator HoldingDownDoesNotDropThroughTheNextPlatform()
        {
            var lower = Platform("Lower", 2.1f);
            var upper = Platform("Upper", 4.1f);
            yield return Stand(4.1f);
            yield return Keys(Key.S);
            Assert.That(Physics2D.GetIgnoreCollision(player, upper), Is.True);
            Assert.That(Physics2D.GetIgnoreCollision(player, lower), Is.False);
            yield return new WaitForSeconds(.75f);
            Assert.That(player.bounds.min.y, Is.EqualTo(2.1f).Within(.04f));
            Assert.That(Physics2D.GetIgnoreCollision(player, upper), Is.False);
            yield return Keys();
            yield return Keys(Key.S);
            yield return new WaitForSeconds(.65f);
            Assert.That(player.bounds.min.y, Is.EqualTo(0).Within(.04f));
        }

        [UnityTest]
        public IEnumerator DownOnSolidGroundOrInAirCannotDisableFloorCollision()
        {
            Platform();
            yield return Keys(Key.S);
            yield return new WaitForSeconds(.3f);
            Assert.That(motor.IsDroppingThrough, Is.False);
            Assert.That(motor.IsGrounded, Is.True);
            Assert.That(Physics2D.GetIgnoreCollision(player, floor), Is.False);
            yield return Keys();
            Move(new Vector2(-105, 1.3f));
            yield return Keys(Key.S);
            Assert.That(motor.IsDroppingThrough, Is.False);
            yield return new WaitForSeconds(.4f);
            Assert.That(player.bounds.min.y, Is.EqualTo(0).Within(.04f));
        }

        [UnityTest]
        public IEnumerator DropHasPriorityOverClimbAndClimbResumesAfterRelease()
        {
            Platform();
            var climb = Box("Climb volume", new Vector2(-100, 3), new Vector2(4, 8));
            climb.isTrigger = true; climb.gameObject.AddComponent<ClimbArea2D>();
            yield return Stand(2.1f);
            yield return Keys(Key.S);
            Assert.That(motor.IsClimbing, Is.False);
            Assert.That(body.gravityScale, Is.EqualTo(3));
            yield return new WaitForSeconds(.6f);
            Assert.That(motor.IsClimbing, Is.False, "Held S must not catch the ladder while dropping.");
            yield return Keys();
            yield return Keys(Key.W);
            yield return new WaitForSeconds(.1f);
            Assert.That(motor.IsClimbing, Is.True);
            Assert.That(body.gravityScale, Is.Zero);
            yield return Keys(Key.S);
            Assert.That(motor.IsClimbing, Is.True, "S still descends a ladder when there is no supporting platform.");
            Assert.That(body.linearVelocity.y, Is.EqualTo(-4).Within(.05f));
        }

        [UnityTest]
        public IEnumerator ClimbingDownOntoPlatformPrioritizesDropWithoutGettingStuck()
        {
            Platform();
            var climb = Box("Climb volume", new Vector2(-100, 3), new Vector2(4, 8));
            climb.isTrigger = true; climb.gameObject.AddComponent<ClimbArea2D>();
            Move(new Vector2(-100, 4));
            yield return Keys(Key.S);
            yield return new WaitForSeconds(1);
            Assert.That(player.bounds.min.y, Is.EqualTo(0).Within(.04f));
            Assert.That(motor.IsClimbing, Is.False);
            Assert.That(Physics2D.GetIgnoreCollision(player, floor), Is.False);
        }

        [UnityTest]
        public IEnumerator DamageRespawnRestoresIgnoredPairAndPreservesSolidGround()
        {
            var platform = Platform();
            yield return Stand(2.1f);
            yield return Keys(Key.S);
            Assert.That(Physics2D.GetIgnoreCollision(player, platform), Is.True);
            Assert.That(motor.GetComponent<PlayerLifeController>().TakeDamage(body.position, true), Is.True);
            Assert.That(session.Lives, Is.EqualTo(2));
            Assert.That(Physics2D.GetIgnoreCollision(player, platform), Is.False);
            Assert.That(Physics2D.GetIgnoreCollision(player, floor), Is.False);
            yield return new WaitForSeconds(.2f);
            Assert.That(body.position.x, Is.EqualTo(-108).Within(.02f));
            Assert.That(motor.IsGrounded, Is.True);
        }

        [UnityTest]
        public IEnumerator DisableAndTeleportRestoreIgnoredPairs()
        {
            var platform = Platform();
            yield return Stand(2.1f);
            yield return Keys(Key.S);
            motor.enabled = false;
            Assert.That(Physics2D.GetIgnoreCollision(player, platform), Is.False);
            Assert.That(motor.IsDroppingThrough, Is.False);
            motor.enabled = true;
            yield return Stand(2.1f);
            yield return Keys(Key.S);
            Move(new Vector2(-105, .72f));
            Assert.That(Physics2D.GetIgnoreCollision(player, platform), Is.False);
            Assert.That(motor.IsDroppingThrough, Is.False);
        }

        [UnityTest]
        public IEnumerator HeldDownCannotImmediatelyDropAgainAfterRespawnOnPlatform()
        {
            var platform = Platform();
            yield return Stand(2.1f);
            var life = motor.GetComponent<PlayerLifeController>();
            life.SetCheckpoint(new Vector2(-100, 2.82f));
            yield return Keys(Key.S);
            Assert.That(life.TakeDamage(body.position, true), Is.True);
            yield return new WaitForSeconds(.3f);
            Assert.That(Physics2D.GetIgnoreCollision(player, platform), Is.False);
            Assert.That(player.bounds.min.y, Is.EqualTo(2.1f).Within(.04f));
        }

        [UnityTest]
        public IEnumerator LowFurnitureDropKeepsFloorAndRestoresAfterWalkingClear()
        {
            var platform = Platform("Low fountain", .97f, -100, .94f);
            yield return Stand(.97f);
            yield return Keys(Key.S);
            yield return new WaitForSeconds(.5f);
            Assert.That(player.bounds.min.y, Is.EqualTo(0).Within(.04f));
            Assert.That(Physics2D.GetIgnoreCollision(player, floor), Is.False);
            yield return Keys(Key.D);
            yield return new WaitForSeconds(.6f);
            Assert.That(Physics2D.GetIgnoreCollision(player, platform), Is.False);
            yield return Keys();
            Move(new Vector2(-100, 2.4f));
            yield return new WaitForSeconds(.5f);
            Assert.That(player.bounds.min.y, Is.EqualTo(.97f).Within(.04f));
        }

        [UnityTest]
        public IEnumerator CanJumpBackOntoLowFurnitureAfterDropWithoutMovingSideways()
        {
            var platform = Platform("Low fountain", .97f, -100, .94f);
            yield return Stand(.97f);
            yield return Keys(Key.S);
            yield return new WaitForSeconds(.5f);
            Assert.That(player.bounds.min.y, Is.EqualTo(0).Within(.04f));
            yield return Keys();
            yield return Keys(Key.Space);
            yield return new WaitForSeconds(.9f);
            Assert.That(Physics2D.GetIgnoreCollision(player, platform), Is.False);
            Assert.That(player.bounds.min.y, Is.EqualTo(.97f).Within(.04f));
            Assert.That(body.position.x, Is.EqualTo(-100).Within(.02f));
        }

        [UnityTest]
        public IEnumerator ActualParkObjectsAreOneWayAndEarthRemainsSolid()
        {
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/Campaign/Level01_Neighborhood.unity");
            yield return null;
            var colliders = Object.FindObjectsByType<Collider2D>();
            foreach (string label in new[] { "Bench seat", "Fountain base", "Wooden crate", "Starting tree branch" })
            {
                var matching = colliders.Where(c => c.name.Contains(label)).ToArray();
                Assert.That(matching.Length, Is.GreaterThan(0));
                foreach (var collider in matching)
                {
                    Assert.That(collider.GetComponent<OneWayPlatform2D>(), Is.Not.Null);
                    Assert.That(collider.usedByEffector, Is.True);
                }
            }
            foreach (var ground in colliders.Where(c => c.name.Contains("grass block") || c.name.Contains("central block") || c.name == "Park path floor"))
                Assert.That(ground.usedByEffector, Is.False, ground.name);
        }
    }
}
#endif
