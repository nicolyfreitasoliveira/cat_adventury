#if UNITY_EDITOR
using System.Collections;
using CatAdventure.Collectibles;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CatAdventure.Tests
{
    // Real prefabs and physics in an isolated arena, without modifying source assets.
    public sealed class CombatTests
    {
        private GameObject rig, floor;
        private GameSession session;
        private PlayerLifeController life;
        private PlayerController2D motor;
        private Rigidbody2D body;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            Time.timeScale = 1;
            rig = new GameObject("Combat test arena");
            session = new GameObject("Combat test session").AddComponent<GameSession>();
            session.NewGame();
            var player = Prefab("SandboxPlayer", new Vector2(-100, 0.75f));
            life = player.GetComponent<PlayerLifeController>();
            life.Initialize(session, new Vector2(-104, 0.75f));
            motor = player.GetComponent<PlayerController2D>();
            body = player.GetComponent<Rigidbody2D>();
            floor = Box("Combat test floor", new Vector2(-100, -0.5f), new Vector2(20, 1));
            yield return new WaitForSeconds(0.12f);
        }
        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1;
            Object.Destroy(rig);
            Object.Destroy(session.gameObject);
            yield return null;
        }
        private GameObject Prefab(string name, Vector2 position)
        {
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + name + ".prefab");
            Assert.That(asset, Is.Not.Null, "Run Create or Open before tests.");
            return Object.Instantiate(asset, position, Quaternion.identity, rig.transform);
        }
        private GameObject Box(string name, Vector2 position, Vector2 size)
        {
            var item = new GameObject(name);
            item.transform.SetParent(rig.transform);
            item.transform.position = position;
            item.AddComponent<BoxCollider2D>().size = size;
            return item;
        }
        private static void SetFloat(Object component, string property, float value)
        {
            var data = new UnityEditor.SerializedObject(component);
            data.FindProperty(property).floatValue = value;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        private void Move(Vector2 position, Vector2 velocity = default)
        {
            motor.Teleport(position);
            body.linearVelocity = velocity;
            Physics2D.SyncTransforms();
        }
        private static IEnumerator Tick(float seconds = 0.12f) { yield return new WaitForSecondsRealtime(seconds); }

        [UnityTest]
        public IEnumerator ContactKnocksAwayAndCannotRepeatDuringProtection()
        {
            Assert.That(session.Lives, Is.EqualTo(3));
            Assert.That(life.InvulnerabilitySeconds, Is.EqualTo(1.5f));
            Prefab("SandboxStaticEnemy", new Vector2(-98, 0.6f));
            Move(new Vector2(-98.7f, 0.75f));
            yield return Tick(0.08f);
            Assert.That(session.Lives, Is.EqualTo(2));
            Assert.That(body.linearVelocity.x, Is.LessThan(0), "Impact from the right must push left.");
            Assert.That(life.transform.position.x, Is.GreaterThan(-103), "Contact must not teleport to checkpoint.");
            Assert.That(life.TakeDamage(new Vector2(-101, 0)), Is.False);
            Move(new Vector2(-98.7f, 0.75f));
            yield return Tick(0.15f);
            Assert.That(session.Lives, Is.EqualTo(2), "Remaining in the real contact trigger must not drain life each frame.");
        }

        [UnityTest]
        public IEnumerator InvulnerabilityBlinksExpiresAndDamageCanHappenAgain()
        {
            int deaths = 0;
            life.Died += () => deaths++;
            Assert.That(life.TakeDamage(new Vector2(-101, 0)), Is.True);
            float minAlpha = 1, maxAlpha = 0;
            var visual = life.GetComponentInChildren<SpriteRenderer>();
            yield return Tick(0.06f);
            for (int i = 0; i < 18; i++)
            {
                yield return Tick(0.02f);
                minAlpha = Mathf.Min(minAlpha, visual.color.a);
                maxAlpha = Mathf.Max(maxAlpha, visual.color.a);
            }
            Assert.That(minAlpha, Is.LessThan(0.5f));
            Assert.That(maxAlpha, Is.GreaterThan(0.9f));
            Assert.That(deaths, Is.Zero, "Nonfatal damage must not play the death event.");
            yield return Tick(1.2f);
            Assert.That(life.IsInvulnerable, Is.False);
            Assert.That(visual.color.a, Is.EqualTo(1).Within(0.01f));
            Assert.That(life.TakeDamage(new Vector2(-101, 0)), Is.True);
            Assert.That(session.Lives, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator HealingPickupWaitsAtFullHealthThenHealsOnceAndClamps()
        {
            var pickup = Prefab("SandboxHealingCollectible", new Vector2(-100, 0.75f));
            yield return Tick();
            Assert.That(pickup.activeSelf, Is.True, "Do not waste healing at full life.");
            life.TakeDamage(new Vector2(-99, 0));
            Move(new Vector2(-100, 0.75f));
            yield return Tick();
            Assert.That(session.Lives, Is.EqualTo(3));
            Assert.That(pickup.activeSelf, Is.False);
            Assert.That(session.Score, Is.Zero);
            Assert.That(session.Items, Is.Zero);
            Assert.That(session.Heal(10), Is.False);
            yield return Tick(1.55f);
            life.TakeDamage(new Vector2(-99, 0));
            Assert.That(session.Heal(10), Is.True);
            Assert.That(session.Lives, Is.EqualTo(3));
        }

        [UnityTest]
        public IEnumerator VoidReturnsToCheckpointDuringProtectionAndZeroLifeEndsGame()
        {
            int respawns = 0, deaths = 0;
            life.Respawned += () => respawns++;
            life.Died += () => deaths++;
            var zone = Box("Void test zone", new Vector2(-100, -4), new Vector2(15, 1));
            zone.GetComponent<BoxCollider2D>().isTrigger = true;
            var damage = zone.AddComponent<DamageSource2D>();
            var data = new UnityEditor.SerializedObject(damage);
            data.FindProperty("returnToCheckpoint").boolValue = true;
            data.ApplyModifiedPropertiesWithoutUndo();
            Move(new Vector2(-100, -4));
            yield return Tick();
            Assert.That(session.Lives, Is.EqualTo(2));
            Assert.That(body.position.x, Is.EqualTo(-104).Within(0.02f));
            Move(new Vector2(-100, -4));
            yield return Tick();
            Assert.That(body.position.x, Is.EqualTo(-104).Within(0.02f));
            Assert.That(session.Lives, Is.EqualTo(2));
            Assert.That(respawns, Is.EqualTo(2));
            SetFloat(life, "invulnerabilitySeconds", 0.05f);
            yield return Tick(1.55f);
            life.TakeDamage(body.position, true);
            yield return Tick();
            life.TakeDamage(body.position, true);
            Assert.That(session.State, Is.EqualTo(SessionState.GameOver));
            Assert.That(session.Lives, Is.Zero);
            Assert.That(deaths, Is.EqualTo(1));
            Assert.That(session.Heal(1), Is.False);
            Assert.That(life.TakeDamage(), Is.False);
        }

        [UnityTest]
        public IEnumerator FallingOnHeadDefeatsOnceAwardsScoreAndBounces()
        {
            var enemy = Prefab("SandboxStaticEnemy", new Vector2(-97, 0.6f)).GetComponent<EnemyContact2D>();
            Move(new Vector2(-97, 3), new Vector2(0, -5));
            float deadline = Time.realtimeSinceStartup + 2;
            while (!enemy.IsDefeated && session.Lives == 3 && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(enemy.IsDefeated, Is.True);
            Assert.That(session.Lives, Is.EqualTo(3));
            Assert.That(session.Score, Is.EqualTo(200));
            Assert.That(body.linearVelocity.y, Is.GreaterThan(0));
            Assert.That(enemy.GetComponent<BoxCollider2D>().enabled, Is.False);
            Move(new Vector2(-97, 1.3f), new Vector2(0, -2));
            yield return Tick();
            Assert.That(session.Score, Is.EqualTo(200));
        }

        [UnityTest]
        public IEnumerator StompCanBeDisabledPerEnemy()
        {
            var enemy = Prefab("SandboxStaticEnemy", new Vector2(-97, 0.6f)).GetComponent<EnemyContact2D>();
            var data = new UnityEditor.SerializedObject(enemy);
            data.FindProperty("canBeStomped").boolValue = false;
            data.ApplyModifiedPropertiesWithoutUndo();
            Move(new Vector2(-97, 3), new Vector2(0, -5));
            float deadline = Time.realtimeSinceStartup + 2;
            while (session.Lives == 3 && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(session.Lives, Is.EqualTo(2));
            Assert.That(enemy.IsDefeated, Is.False);
            Assert.That(session.Score, Is.Zero);
        }

        [UnityTest]
        public IEnumerator HittingEnemyFromBelowDamagesPlayer()
        {
            floor.SetActive(false);
            var enemy = Prefab("SandboxStaticEnemy", new Vector2(-97, 1.6f)).GetComponent<EnemyContact2D>();
            Move(new Vector2(-97, 0.2f), new Vector2(0, 8));
            yield return Tick(0.08f);
            Assert.That(session.Lives, Is.EqualTo(2));
            Assert.That(enemy.IsDefeated, Is.False);
            Assert.That(session.Score, Is.Zero);
        }

        [UnityTest]
        public IEnumerator PatrolTurnsAtWalls()
        {
            var enemy = Prefab("SandboxEnemy", new Vector2(-101, 0.6f)).GetComponent<PatrolEnemy2D>();
            ConfigurePatrol(enemy);
            Box("Patrol test wall", new Vector2(-99, 1), new Vector2(0.2f, 2));
            Move(new Vector2(-108, 0.75f));
            float maxX = -101;
            bool turned = false;
            for (int i = 0; i < 55; i++)
            {
                yield return new WaitForFixedUpdate();
                float x = enemy.GetComponent<Rigidbody2D>().position.x;
                if (x < maxX - 0.1f) turned = true;
                maxX = Mathf.Max(maxX, x);
            }
            Assert.That(maxX, Is.LessThan(-99.5f));
            Assert.That(maxX, Is.GreaterThan(-100.2f));
            Assert.That(turned, Is.True);
        }

        [UnityTest]
        public IEnumerator PatrolTurnsBeforePlatformEdge()
        {
            floor.GetComponent<BoxCollider2D>().size = new Vector2(6, 1);
            var enemy = Prefab("SandboxEnemy", new Vector2(-100, 0.6f)).GetComponent<PatrolEnemy2D>();
            ConfigurePatrol(enemy);
            Move(new Vector2(-100, 5));
            body.simulated = false;
            float maxX = -100;
            bool turned = false;
            for (int i = 0; i < 95; i++)
            {
                yield return new WaitForFixedUpdate();
                float x = enemy.GetComponent<Rigidbody2D>().position.x;
                if (x < maxX - 0.1f) turned = true;
                maxX = Mathf.Max(maxX, x);
            }
            Assert.That(maxX, Is.InRange(-98f, -97.4f));
            Assert.That(turned, Is.True);
            Assert.That(enemy.GetComponent<Rigidbody2D>().position.y, Is.EqualTo(0.6f).Within(0.01f));
        }
        private static void ConfigurePatrol(PatrolEnemy2D enemy)
        {
            var data = new UnityEditor.SerializedObject(enemy);
            data.FindProperty("leftPoint").vector2Value = new Vector2(-109, 0.6f);
            data.FindProperty("rightPoint").vector2Value = new Vector2(-91, 0.6f);
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        [UnityTest]
        public IEnumerator ChaserDetectsLosesPlayerAndReturnsHome()
        {
            Move(new Vector2(-103, 0.75f));
            var enemy = Prefab("SandboxChaseEnemy", new Vector2(-100, 0.6f)).GetComponent<ChaseEnemy2D>();
            yield return Tick(0.3f);
            Assert.That(enemy.HasTarget, Is.True);
            Assert.That(enemy.GetComponent<Rigidbody2D>().position.x, Is.LessThan(-100.25f));
            Move(new Vector2(-108, 0.75f));
            yield return Tick(0.08f);
            Assert.That(enemy.HasTarget, Is.False);
            Assert.That(enemy.IsReturning, Is.True);
            yield return Tick(0.6f);
            Assert.That(enemy.IsReturning, Is.False);
            Assert.That(enemy.GetComponent<Rigidbody2D>().position.x, Is.EqualTo(-100).Within(0.16f));
        }
    }
}
#endif
