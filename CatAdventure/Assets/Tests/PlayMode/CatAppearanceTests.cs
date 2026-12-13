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
    public sealed class CatAppearanceTests
    {
        private GameObject arena;
        private GameSession session;
        private PlayerController2D motor;
        private PlayerLifeController life;
        private Animator animator;
        private SpriteRenderer visual;
        private Keyboard keyboard;
        private InputTestContext input;
        private static readonly string[] Poses = { "Idle", "Walk", "Run", "Jump", "Land", "Fall", "Hurt", "Die" };
        [UnitySetUp]
        public IEnumerator SetUp()
        {
            Time.timeScale = 1;
            foreach (var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            yield return null;
            input = new InputTestContext(); keyboard = InputSystem.AddDevice<Keyboard>("Cat appearance test keyboard");
            arena = new GameObject("Cat appearance arena");
            session = new GameObject("Cat appearance session").AddComponent<GameSession>(); session.NewGame();
            var floor = new GameObject("Floor"); floor.transform.SetParent(arena.transform); floor.transform.position = new Vector3(-100, -.5f);
            floor.AddComponent<BoxCollider2D>().size = new Vector2(40,1);
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxPlayer.prefab");
            var player = Object.Instantiate(prefab, new Vector3(-100,.72f), Quaternion.identity, arena.transform);
            motor = player.GetComponent<PlayerController2D>(); life = player.GetComponent<PlayerLifeController>(); life.Initialize(session,new Vector2(-100,.72f));
            animator = player.GetComponent<Animator>(); visual = player.GetComponentInChildren<SpriteRenderer>();
            yield return Keys(); yield return new WaitForSeconds(.3f);
        }
        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale=1;
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            if(arena != null) Object.Destroy(arena);
            var scene=SceneManager.GetActiveScene();
            if(scene.path.StartsWith("Assets/Scenes/"))
            {
                SceneManager.SetActiveScene(SceneManager.CreateScene("After cat appearance "+System.Guid.NewGuid().ToString("N")));
                yield return SceneManager.UnloadSceneAsync(scene);
            }
            foreach(var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            input?.Dispose(); yield return null;
        }
        private IEnumerator Keys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
            yield return null; yield return new WaitForFixedUpdate(); yield return null; yield return null;
        }
        private static Sprite Pose(string pose) => UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/OrangeCat/Cat_"+pose+".png");

        [UnityTest]
        public IEnumerator AlphaAndImportSettingsAreConsistentAcrossEightPoses()
        {
            foreach(string name in Poses)
            {
                var sprite=Pose(name); Assert.That(sprite,Is.Not.Null);
                Assert.That(sprite.texture.width,Is.EqualTo(256)); Assert.That(sprite.texture.height,Is.EqualTo(256));
                float expectedPpu = name == "Run" ? 92 : name == "Jump" || name == "Fall" ? 80 : name == "Land" || name == "Hurt" ? 86 : 100;
                Assert.That(sprite.pixelsPerUnit,Is.EqualTo(expectedPpu)); Assert.That(sprite.pivot,Is.EqualTo(new Vector2(128,16)));
                var importer=(UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(UnityEditor.AssetDatabase.GetAssetPath(sprite));
                Assert.That(importer.filterMode,Is.EqualTo(FilterMode.Point));
                Assert.That(importer.textureCompression,Is.EqualTo(UnityEditor.TextureImporterCompression.Uncompressed));
                Assert.That(importer.mipmapEnabled,Is.False);
                var pixels=sprite.texture.GetPixels32();
                Assert.That(pixels[0].a,Is.Zero); Assert.That(pixels[255].a,Is.Zero); Assert.That(pixels[pixels.Length-1].a,Is.Zero);
                int lowest=256, opaque=0;
                for(int i=0;i<pixels.Length;i++) if(pixels[i].a>0) {lowest=Mathf.Min(lowest,i/256);opaque++;}
                Assert.That(lowest,Is.EqualTo(16)); Assert.That(opaque,Is.GreaterThan(3000));
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator HeadProportionsStayWithinFivePercentOfIdleWithoutChangingIdlePixels()
        {
            // Approximate ear-to-muzzle spans measured on the ORIGINAL sheet.
            // Unlike whole-silhouette bounds, these do not confuse crouching,
            // raised tails or stretched legs with a change in character scale.
            float[] headWidths={87,89,80,70,75,70,75,91};
            float idleWidth=headWidths[0]/Pose("Idle").pixelsPerUnit;
            for(int i=0;i<Poses.Length;i++)
                Assert.That(headWidths[i]/Pose(Poses[i]).pixelsPerUnit/idleWidth,Is.InRange(.95f,1.05f),Poses[i]);
            using(var sha=System.Security.Cryptography.SHA256.Create())
            {
                string hash=System.BitConverter.ToString(sha.ComputeHash(System.IO.File.ReadAllBytes("Assets/Sprites/OrangeCat/Cat_Idle.png"))).Replace("-","");
                Assert.That(hash,Is.EqualTo("6FC0DCA1921EC92536DE707BFA039CE8CEA5A459CE827018B10467A06D20B15A"));
            }
            Assert.That(Pose("Idle").pixelsPerUnit,Is.EqualTo(100));
            Assert.That(visual.transform.localScale,Is.EqualTo(Vector3.one));
            yield return null;
        }

        [UnityTest]
        public IEnumerator EveryPoseClipPreservesTransformsAndWorldFeetAnchor()
        {
            motor.GetComponent<PlayerAnimationPresenter>().enabled=false;
            motor.enabled=false; motor.GetComponent<Rigidbody2D>().simulated=false; animator.enabled=false;
            Vector3 rootPosition=motor.transform.position,rootScale=motor.transform.localScale;
            Vector3 visualPosition=visual.transform.localPosition;
            foreach(var clip in animator.runtimeAnimatorController.animationClips.Distinct())
            {
                Assert.That(UnityEditor.AnimationUtility.GetCurveBindings(clip),Is.Empty,"No transform/scale curves: "+clip.name);
                foreach(float time in new[]{0f,.04f,.08f})
                {
                    clip.SampleAnimation(motor.gameObject,time);
                    Assert.That(motor.transform.position,Is.EqualTo(rootPosition));
                    Assert.That(motor.transform.localScale,Is.EqualTo(rootScale));
                    Assert.That(visual.transform.localScale,Is.EqualTo(Vector3.one));
                    Assert.That(visual.transform.localPosition,Is.EqualTo(visualPosition));
                    // First opaque row is y=16 for every source pose; the pivot
                    // must keep this feet baseline fixed even when PPU differs.
                    var sprite=visual.sprite;
                    Vector3 feet=visual.transform.TransformPoint(new Vector3(0,(16-sprite.pivot.y)/sprite.pixelsPerUnit,0));
                    Assert.That(feet.y,Is.EqualTo(visual.transform.position.y).Within(.0001f));
                }
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator WalkingRunningFlipAndDamageUseRealMovementEvents()
        {
            Assert.That(visual.sprite,Is.EqualTo(Pose("Idle")));
            yield return Keys(Key.D); Assert.That(visual.sprite,Is.EqualTo(Pose("Walk")));
            Assert.That(motor.GetComponent<Rigidbody2D>().linearVelocity.x,Is.EqualTo(5).Within(.05f));
            yield return Keys(Key.D,Key.LeftShift); Assert.That(visual.sprite,Is.EqualTo(Pose("Run")));
            Assert.That(motor.GetComponent<Rigidbody2D>().linearVelocity.x,Is.EqualTo(8).Within(.05f));
            yield return Keys(Key.A); Assert.That(visual.flipX,Is.True);
            yield return Keys();
            Assert.That(life.TakeDamage(motor.transform.position+Vector3.left),Is.True);
            yield return null; yield return null;
            Assert.That(visual.sprite,Is.EqualTo(Pose("Hurt")));
        }

        [UnityTest]
        public IEnumerator RealJumpFallAndLandingSelectEachPoseWithoutChangingPhysics()
        {
            yield return Keys(Key.Space);
            Assert.That(visual.sprite,Is.EqualTo(Pose("Jump")));
            yield return Keys();
            bool fall=false,land=false;
            float end=Time.time+1.5f;
            while(Time.time<end)
            {
                fall |= visual.sprite==Pose("Fall"); land |= visual.sprite==Pose("Land"); yield return null;
            }
            Assert.That(fall,Is.True,"Fall must appear during descent"); Assert.That(land,Is.True,"Land must appear after contact");
            Assert.That(visual.sprite,Is.EqualTo(Pose("Idle")));
            Assert.That(motor.IsGrounded,Is.True);
        }

        [UnityTest]
        public IEnumerator DeathPoseWorksWhenGameOverFreezesTime()
        {
            Assert.That(life.TakeDamage(motor.transform.position,true,3),Is.True);
            yield return new WaitForSecondsRealtime(.1f);
            Assert.That(Time.timeScale,Is.Zero); Assert.That(session.State,Is.EqualTo(SessionState.GameOver));
            Assert.That(visual.sprite,Is.EqualTo(Pose("Die")));
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Die"),Is.True);
        }

        [UnityTest]
        public IEnumerator ControllerTransitionsCoverAllStatesAndClimbFallback()
        {
            motor.GetComponent<PlayerAnimationPresenter>().enabled=false; motor.enabled=false; motor.GetComponent<Rigidbody2D>().simulated=false;
            foreach(string state in Poses.Concat(new[]{"Climb"}))
            {
                foreach(string name in new[]{"Dead","Hurt","Climbing","Landing","Running","Grounded"}) animator.SetBool(name,false);
                animator.SetFloat("Speed",0);animator.SetFloat("VerticalSpeed",0);
                if(state=="Die")animator.SetBool("Dead",true);
                else if(state=="Hurt")animator.SetBool("Hurt",true);
                else if(state=="Climb")animator.SetBool("Climbing",true);
                else if(state=="Jump" || state=="Fall")animator.SetFloat("VerticalSpeed",state=="Jump"?5:-5);
                else
                {
                    animator.SetBool("Grounded",true);
                    animator.SetBool("Landing",state=="Land");
                    animator.SetBool("Running",state=="Run");
                    animator.SetFloat("Speed",state=="Run"?8:state=="Walk"?5:0);
                }
                animator.Update(.05f);animator.Update(.05f);
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName(state),Is.True,state);
                Assert.That(visual.sprite,Is.EqualTo(Pose(state=="Climb"?"Idle":state)),state);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator AppearanceIsAppliedInAllFourScenesWithUnchangedColliderAndFeet()
        {
            foreach(string name in new[]{"Sandbox/Sandbox","Campaign/Level01_Neighborhood","Campaign/Level02_Park","Campaign/Level03_Forest"})
            {
                yield return SceneManager.LoadSceneAsync("Assets/Scenes/"+name+".unity");
                yield return new WaitForSeconds(.4f);
                var player=Object.FindAnyObjectByType<PlayerController2D>();
                var shape=player.GetComponent<CapsuleCollider2D>();
                var renderer=player.GetComponentInChildren<SpriteRenderer>();
                Assert.That(shape.size,Is.EqualTo(new Vector2(.8f,1.4f)));
                Assert.That(shape.offset,Is.EqualTo(Vector2.zero));
                Assert.That(renderer.transform.localPosition,Is.EqualTo(new Vector3(0,-.7f,0)));
                Assert.That(renderer.transform.localScale,Is.EqualTo(Vector3.one));
                Assert.That(renderer.color.r,Is.EqualTo(1));Assert.That(renderer.color.g,Is.EqualTo(1));Assert.That(renderer.color.b,Is.EqualTo(1));
                Assert.That(renderer.sprite.name,Does.StartWith("Cat_"));
                Assert.That(player.GetComponent<CharacterAppearance>().Definition,Is.Not.Null);
                Assert.That(Mathf.Abs(renderer.transform.position.y-shape.bounds.min.y),Is.LessThan(.025f));
            }
        }

        [UnityTest]
        public IEnumerator RespawnKeepsAppearanceAndClearsTransientPose()
        {
            Assert.That(life.TakeDamage(motor.transform.position,true),Is.True);
            yield return new WaitForSeconds(.2f);
            Assert.That(motor.GetComponent<CharacterAppearance>().Definition,Is.Not.Null);
            Assert.That(animator.GetBool("Dead"),Is.False); Assert.That(animator.GetBool("Hurt"),Is.False);
            Assert.That(visual.sprite.name,Does.StartWith("Cat_"));
            Assert.That(motor.IsGrounded,Is.True);
        }
    }
}
#endif
