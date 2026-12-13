#if UNITY_EDITOR
using System.Collections;
using CatAdventure.CameraSystem;
using CatAdventure.Input;
using CatAdventure.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace CatAdventure.Tests
{
    public sealed class PlayerMovementTests
    {
        private GameObject rig;
        private PlayerController2D controller;
        private Rigidbody2D body;
        private Keyboard keyboard;
        private InputTestContext inputContext;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            inputContext = new InputTestContext();
            // Use a fresh copy of the real Sandbox prefab in an isolated physics area.
            // No test modifies the scene, original input asset or project configuration.
            rig = new GameObject("Movement test objects");
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxPlayer.prefab");
            Assert.That(prefab, Is.Not.Null, "Generate Sandbox first.");
            var player = Object.Instantiate(prefab, new Vector3(-100f, 0.72f, 0f), Quaternion.identity, rig.transform);
            controller = player.GetComponent<PlayerController2D>();
            body = player.GetComponent<Rigidbody2D>();
            CreateBox("Test floor", new Vector2(-100f, -0.5f), new Vector2(8f, 1f), false);
            keyboard = InputSystem.AddDevice<Keyboard>("Movement test keyboard");
            yield return SetKeys();
            yield return new WaitForSeconds(0.15f);
            Assert.That(controller.IsGrounded, Is.True, "Player must settle on the floor.");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (keyboard != null && keyboard.added)
                InputSystem.RemoveDevice(keyboard);
            if (rig != null)
                Object.Destroy(rig);
            inputContext?.Dispose();
            yield return null;
        }

        private static IEnumerator PhysicsFrames(int count = 3)
        {
            // Resume after physics, not immediately before the controller's FixedUpdate.
            for (int i = 0; i < count; i++)
            {
                yield return new WaitForFixedUpdate();
                yield return null;
            }
        }

        private IEnumerator SetKeys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            yield return null;
            yield return PhysicsFrames();
        }

        private void Teleport(Vector2 position)
        {
            body.position = position;
            body.linearVelocity = Vector2.zero;
            Physics2D.SyncTransforms();
        }

        private BoxCollider2D CreateBox(string name, Vector2 position, Vector2 size, bool climb)
        {
            var box = new GameObject(name);
            box.transform.SetParent(rig.transform);
            box.transform.position = position;
            var collider = box.AddComponent<BoxCollider2D>();
            collider.size = size;
            collider.isTrigger = climb;
            if (climb)
                box.AddComponent<ClimbArea2D>();
            return collider;
        }

        [UnityTest]
        public IEnumerator WalkRunArrowsAndRotation()
        {
            yield return SetKeys(Key.D);
            Assert.That(body.linearVelocity.x, Is.EqualTo(5f).Within(0.05f));
            yield return SetKeys(Key.D, Key.LeftShift);
            Assert.That(body.linearVelocity.x, Is.EqualTo(8f).Within(0.05f));
            yield return SetKeys(Key.A);
            Assert.That(body.linearVelocity.x, Is.EqualTo(-5f).Within(0.05f));
            Assert.That(controller.GetComponentInChildren<SpriteRenderer>().flipX, Is.True);
            yield return SetKeys(Key.RightArrow);
            Assert.That(body.linearVelocity.x, Is.EqualTo(5f).Within(0.05f));
            yield return SetKeys(Key.LeftArrow);
            Assert.That(body.linearVelocity.x, Is.EqualTo(-5f).Within(0.05f));
            yield return SetKeys();
            Assert.That(body.linearVelocity.x, Is.EqualTo(0f).Within(0.05f));
            body.AddTorque(20f, ForceMode2D.Impulse);
            yield return PhysicsFrames();
            Assert.That(body.rotation, Is.EqualTo(0f).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator JumpCannotBeRepeatedInAir()
        {
            yield return SetKeys(Key.Space);
            Assert.That(body.linearVelocity.y, Is.GreaterThan(0f));
            Assert.That(controller.IsGrounded, Is.False);
            yield return SetKeys();
            float before = body.linearVelocity.y;
            yield return SetKeys(Key.Space);
            Assert.That(body.linearVelocity.y, Is.LessThan(before), "A second press must not reset vertical speed.");
        }

        [UnityTest]
        public IEnumerator CoyoteJumpWorksButExpires()
        {
            // Remove support rather than teleporting: this exercises loss of ground contact.
            var floor = rig.transform.Find("Test floor").GetComponent<BoxCollider2D>();
            floor.enabled = false;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space));
            yield return PhysicsFrames(2);
            Assert.That(body.linearVelocity.y, Is.GreaterThan(0f), "Jump shortly after losing ground should work.");
            yield return SetKeys();
            Teleport(new Vector2(-100f, 8f));
            yield return new WaitForSeconds(0.2f);
            yield return SetKeys(Key.Space);
            Assert.That(body.linearVelocity.y, Is.LessThan(0f), "Coyote time must expire.");
        }

        [UnityTest]
        public IEnumerator BufferedJumpFiresOnLanding()
        {
            // First expire coyote time far from the floor, then drop close to it.
            Teleport(new Vector2(-100f, 4f));
            yield return new WaitForSeconds(0.2f);
            Teleport(new Vector2(-100f, 0.85f));
            body.linearVelocity = new Vector2(0f, -3f);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space));
            yield return PhysicsFrames(3);
            Assert.That(body.linearVelocity.y, Is.GreaterThan(0f), "Buffered press should launch when landing.");
        }

        [UnityTest]
        public IEnumerator ClimbRequiresAreaAndRestoresGravity()
        {
            Teleport(new Vector2(-100f, 3f));
            yield return SetKeys(Key.W);
            Assert.That(controller.IsClimbing, Is.False);
            Assert.That(body.gravityScale, Is.EqualTo(3f));
            var area = CreateBox("Climb A", new Vector2(-100f, 3f), new Vector2(2f, 7f), true);
            var other = CreateBox("Climb B", new Vector2(-100f, 3f), new Vector2(2f, 7f), true);
            Physics2D.SyncTransforms();
            yield return SetKeys(Key.W);
            Assert.That(controller.IsClimbing, Is.True);
            Assert.That(body.linearVelocity.y, Is.EqualTo(4f).Within(0.05f));
            Assert.That(body.gravityScale, Is.Zero);
            yield return SetKeys();
            Assert.That(body.linearVelocity.y, Is.EqualTo(0f).Within(0.05f));
            yield return SetKeys(Key.S);
            Assert.That(body.linearVelocity.y, Is.EqualTo(-4f).Within(0.05f));
            area.enabled = false;
            yield return PhysicsFrames();
            Assert.That(controller.IsClimbing, Is.True, "Overlapping climb area must remain usable.");
            other.enabled = false;
            yield return PhysicsFrames();
            Assert.That(controller.IsClimbing, Is.False);
            Assert.That(body.gravityScale, Is.EqualTo(3f));
        }

        [UnityTest]
        public IEnumerator JumpLeavesClimbAndDisableClearsState()
        {
            CreateBox("Climb", new Vector2(-100f, 2f), new Vector2(2f, 6f), true);
            Teleport(new Vector2(-100f, 2f));
            yield return SetKeys(Key.W);
            yield return SetKeys(Key.W, Key.Space);
            Assert.That(controller.IsClimbing, Is.False, "Held W must not immediately reattach after a jump.");
            Assert.That(body.linearVelocity.y, Is.GreaterThan(0f));
            Assert.That(body.gravityScale, Is.EqualTo(3f));
            controller.enabled = false;
            Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
            controller.enabled = true;
            yield return SetKeys();
            yield return PhysicsFrames();
            Assert.That(body.linearVelocity.y, Is.LessThanOrEqualTo(0f));
        }

        [UnityTest]
        public IEnumerator CameraFollowsSmoothly()
        {
            var cameraObject = new GameObject("Test camera");
            cameraObject.SetActive(false);
            cameraObject.transform.SetParent(rig.transform);
            var follow = cameraObject.AddComponent<CameraFollow2D>();
            var serialized = new UnityEditor.SerializedObject(follow);
            serialized.FindProperty("target").objectReferenceValue = body.transform;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            cameraObject.SetActive(true);
            yield return null;
            Vector3 before = cameraObject.transform.position;
            Teleport(body.position + Vector2.right * 2f);
            // Interpolated Rigidbody transforms are published after physics steps.
            yield return PhysicsFrames(2);
            Assert.That(cameraObject.transform.position.x, Is.GreaterThan(before.x));
            Assert.That(cameraObject.transform.position.x, Is.LessThan(body.position.x));
            Assert.That(cameraObject.transform.position.z, Is.EqualTo(-10f));
        }
    }
}
#endif
