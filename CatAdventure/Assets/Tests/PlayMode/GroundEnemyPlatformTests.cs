#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CatAdventure.Tests
{
    public sealed class GroundEnemyPlatformTests
    {
        private GameObject arena;
        private GameSession session;
        private PlayerLifeController life;
        private PlayerController2D motor;
        private BoxCollider2D floor;
        private InputTestContext input;
        [UnitySetUp]
        public IEnumerator SetUp()
        {
            foreach (var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            yield return null;
            Time.timeScale = 1;
            input = new InputTestContext();
            arena = new GameObject("Ground enemy platform arena");
            session = new GameObject("Ground enemy test session").AddComponent<GameSession>();
            session.NewGame();
            floor = Box("Solid floor", new Vector2(-100, -.5f), new Vector2(40, 1));
            var player = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxPlayer.prefab"), new Vector3(-112, .72f), Quaternion.identity, arena.transform);
            motor = player.GetComponent<PlayerController2D>(); life = player.GetComponent<PlayerLifeController>();
            life.Initialize(session, new Vector2(-112, .72f));
            yield return new WaitForSeconds(.15f);
        }
        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (arena != null) Object.Destroy(arena);
            var previous = SceneManager.GetActiveScene();
            // Do not unload the initial scene containing the test controller.
            if (previous.path.StartsWith("Assets/Scenes/Campaign/"))
            {
                SceneManager.SetActiveScene(SceneManager.CreateScene("After ground enemy test " + System.Guid.NewGuid().ToString("N")));
                yield return SceneManager.UnloadSceneAsync(previous);
            }
            foreach (var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            input?.Dispose(); Time.timeScale = 1;
            yield return null;
        }
        private BoxCollider2D Box(string name, Vector2 position, Vector2 size)
        {
            var item = new GameObject(name); item.transform.SetParent(arena.transform); item.transform.position = position;
            var collider = item.AddComponent<BoxCollider2D>(); collider.size = size; return collider;
        }
        private BoxCollider2D Furniture(string name, float x, float top)
        {
            float thickness = Mathf.Max(.1f, top);
            var collider = Box(name, new Vector2(x, top - thickness / 2), new Vector2(2.5f, thickness));
            collider.gameObject.AddComponent<OneWayPlatform2D>().Configure(); return collider;
        }
        private GameObject Enemy(string prefab = "SandboxEnemy", float x = -104)
        {
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + prefab + ".prefab");
            var enemy = Object.Instantiate(asset, new Vector3(x, .375f), Quaternion.identity, arena.transform);
            // Campaign instances have this low profile; shared prefab defaults
            // are preserved for the independent Sandbox and other consumers.
            var scale = enemy.transform.localScale;
            scale.y = .75f / enemy.GetComponent<SpriteRenderer>().sprite.bounds.size.y;
            enemy.transform.localScale = scale;
            Physics2D.SyncTransforms();
            var patrol = enemy.GetComponent<PatrolEnemy2D>();
            if (patrol != null)
            {
                var data = new UnityEditor.SerializedObject(patrol);
                data.FindProperty("leftPoint").vector2Value = new Vector2(-116, .375f);
                data.FindProperty("rightPoint").vector2Value = new Vector2(-92, .375f);
                data.ApplyModifiedPropertiesWithoutUndo();
            }
            return enemy;
        }
        private void MovePlayer(Vector2 position, Vector2 velocity = default)
        {
            motor.Teleport(position); motor.GetComponent<Rigidbody2D>().linearVelocity = velocity; Physics2D.SyncTransforms();
        }

        [UnityTest]
        public IEnumerator PatrolCrossesUnderBenchesFountainsAndCratesIgnoringOnlyFurniture()
        {
            var objects = new[] { Furniture("Bench", -102, .918f), Furniture("Fountain", -100, .972f), Furniture("Crate", -98, 1.512f) };
            var enemy = Enemy();
            var shape = enemy.GetComponent<BoxCollider2D>();
            foreach (var furniture in objects) Assert.That(Physics2D.GetIgnoreCollision(shape, furniture), Is.True);
            Assert.That(Physics2D.GetIgnoreCollision(shape, floor), Is.False);
            yield return new WaitForSeconds(4.5f);
            Assert.That(enemy.transform.position.x, Is.GreaterThan(-95.5f));
            Assert.That(shape.bounds.min.y, Is.EqualTo(0).Within(.01f));
        }

        [UnityTest]
        public IEnumerator RaisedFurnitureSeparatesPlayerWithoutInvulnerability()
        {
            var furniture = Furniture("Furniture", -100, .918f);
            var enemy = Enemy(x: -101.3f);
            int damage = 0; life.Damaged += () => damage++;
            foreach (float top in new[] { .918f, .972f, 1.512f })
            {
                furniture.size = new Vector2(4, top);
                furniture.transform.position = new Vector3(-100, top / 2);
                enemy.GetComponent<Rigidbody2D>().position = new Vector2(-101.3f, .375f);
                MovePlayer(new Vector2(-100, top + .72f));
                yield return new WaitForSeconds(.8f);
                Assert.That(session.Lives, Is.EqualTo(3));
                Assert.That(damage, Is.Zero);
                Assert.That(life.IsInvulnerable, Is.False, "Safety must come from separation, not immunity.");
                Assert.That(enemy.GetComponent<Collider2D>().bounds.max.y, Is.LessThan(life.GetComponent<Collider2D>().bounds.min.y));
            }
        }

        [UnityTest]
        public IEnumerator PhysicalContactOnFloorStillDamagesPlayer()
        {
            Furniture("Bench", -100, .918f);
            var enemy = Enemy(x: -96);
            enemy.GetComponent<PatrolEnemy2D>().enabled = false;
            MovePlayer(new Vector2(-95.6f, .72f));
            yield return new WaitForSeconds(.1f);
            Assert.That(session.Lives, Is.EqualTo(2));
            Assert.That(life.IsInvulnerable, Is.True);
            Assert.That(enemy.GetComponent<EnemyContact2D>().IsDefeated, Is.False);
        }

        [UnityTest]
        public IEnumerator StompAfterLeavingFurnitureDefeatsGroundEnemyAndBounces()
        {
            Furniture("Bench", -100, .918f);
            var enemy = Enemy(x: -96);
            enemy.GetComponent<PatrolEnemy2D>().enabled = false;
            MovePlayer(new Vector2(-96, 3), new Vector2(0, -5));
            float deadline = Time.realtimeSinceStartup + 2;
            while (!enemy.GetComponent<EnemyContact2D>().IsDefeated && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(enemy.GetComponent<EnemyContact2D>().IsDefeated, Is.True);
            Assert.That(session.Lives, Is.EqualTo(3));
            Assert.That(session.Score, Is.EqualTo(200));
            Assert.That(motor.GetComponent<Rigidbody2D>().linearVelocity.y, Is.GreaterThan(0));
        }

        [UnityTest]
        public IEnumerator OneWaySurfaceCannotReplaceSolidFloorForGroundSensors()
        {
            Furniture("Unsupported one-way", -100, 0);
            floor.enabled = false;
            var enemy = Enemy(x: -100);
            float start = enemy.transform.position.x;
            yield return new WaitForSeconds(.3f);
            Assert.That(enemy.transform.position.x, Is.EqualTo(start).Within(.01f));
        }

        [UnityTest]
        public IEnumerator NewlyCreatedOneWaySurfaceIsIgnoredByPatrolProbes()
        {
            var enemy = Enemy(x: -102);
            var furniture = Furniture("New fountain", -100, .972f);
            yield return new WaitForSeconds(1.5f);
            Assert.That(enemy.transform.position.x, Is.GreaterThan(-99.1f));
            Assert.That(Physics2D.GetIgnoreCollision(enemy.GetComponent<Collider2D>(), furniture), Is.True);
        }

        [UnityTest]
        public IEnumerator AerialPatrolKeepsOriginalHeightShapeAndMotion()
        {
            var platform = Furniture("Bench", -100, .918f);
            var bee = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bee.prefab"), new Vector3(-100, 3.2f), Quaternion.identity, arena.transform);
            yield return new WaitForSeconds(.3f);
            Assert.That(bee.GetComponent<EnemyGroundMovement2D>(), Is.Null);
            Assert.That(bee.transform.position.x, Is.GreaterThan(-100));
            Assert.That(bee.transform.position.y, Is.EqualTo(3.2f).Within(.01f));
            Assert.That(bee.GetComponent<Collider2D>().bounds.size.y, Is.EqualTo(.65f).Within(.01f));
            Assert.That(Physics2D.GetIgnoreCollision(bee.GetComponent<Collider2D>(), platform), Is.False);
        }

        [UnityTest]
        public IEnumerator AerialContactStillDamagesPlayerStandingOnFurniture()
        {
            Furniture("Bench", -100, .918f);
            MovePlayer(new Vector2(-100, 1.638f));
            yield return new WaitForSeconds(.15f);
            Assert.That(life.IsInvulnerable, Is.False);
            var bee = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bee.prefab"), new Vector3(-100, 1.6f), Quaternion.identity, arena.transform);
            yield return new WaitForSeconds(.12f);
            Assert.That(session.Lives, Is.EqualTo(2));
            Assert.That(bee.GetComponent<EnemyContact2D>().IsDefeated, Is.False);
        }

        [UnityTest]
        public IEnumerator AllCampaignGroundEnemiesUseMainFloorAndMatchingVisibleHitboxes()
        {
            string[] scenes = { "Level01_Neighborhood", "Level02_Park", "Level03_Forest" };
            int[] counts = { 8, 16, 20 };
            for (int phase = 0; phase < 3; phase++)
            {
                yield return SceneManager.LoadSceneAsync("Assets/Scenes/Campaign/" + scenes[phase] + ".unity");
                yield return new WaitForSeconds(.15f);
                var ground = Object.FindObjectsByType<EnemyGroundMovement2D>();
                Assert.That(ground.Length, Is.EqualTo(counts[phase]));
                var mainFloor = (GameObject.Find("Park path floor") ?? GameObject.Find("Provisional floor")).GetComponent<Collider2D>();
                foreach (var enemy in ground)
                {
                    var shape = enemy.GetComponent<BoxCollider2D>();
                    var appearance = enemy.GetComponent<EnemyAppearance>();
                    var visual = appearance.Visual;
                    Assert.That(shape.bounds.min.y, Is.EqualTo(mainFloor.bounds.max.y).Within(.01f));
                    Assert.That(shape.bounds.size.y, Is.EqualTo(.84f).Within(.01f));
                    // Transparent canvas is larger than the animal. Check opaque
                    // pose height and its feet anchor, rather than canvas bounds.
                    float opaqueHeight = (appearance.Pose == "Walk" ? 150 : 156) / 100f * visual.transform.lossyScale.y;
                    Assert.That(opaqueHeight, Is.EqualTo(shape.bounds.size.y).Within(.04f));
                    Assert.That(visual.transform.position.y, Is.EqualTo(shape.bounds.min.y).Within(.001f));
                    Assert.That(visual.enabled, Is.True);
                    Assert.That(Physics2D.GetIgnoreCollision(shape, mainFloor), Is.False);
                    foreach (var platform in Object.FindObjectsByType<OneWayPlatform2D>())
                        Assert.That(Physics2D.GetIgnoreCollision(shape, platform.GetComponent<Collider2D>()), Is.True);
                }
            }
        }
    }
}
#endif
