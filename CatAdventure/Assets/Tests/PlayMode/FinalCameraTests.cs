#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using CatAdventure.CameraSystem;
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
using Object=UnityEngine.Object;

namespace CatAdventure.Tests
{
    public sealed class FinalCameraTests
    {
        private InputTestContext input;private Keyboard keyboard;
        private readonly string[] scenes={"Level01_Neighborhood","Level02_Park","Level03_Forest"};
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1;foreach(var old in Object.FindObjectsByType<GameSession>())Object.Destroy(old.gameObject);
            yield return null;input=new InputTestContext();keyboard=InputSystem.AddDevice<Keyboard>("Camera validation keyboard");
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);
            var old=SceneManager.GetActiveScene();
            if(old.path.StartsWith("Assets/Scenes/"))
            {SceneManager.SetActiveScene(SceneManager.CreateScene("After camera "+Guid.NewGuid()));yield return SceneManager.UnloadSceneAsync(old);}
            foreach(var session in Object.FindObjectsByType<GameSession>())Object.Destroy(session.gameObject);
            input?.Dispose();yield return null;
        }
        private IEnumerator Load(int phase)
        {
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/Campaign/"+scenes[phase]+".unity");yield return null;
            Object.FindAnyObjectByType<GameSession>().NewGame();Keys();yield return new WaitForSeconds(.15f);
        }
        private void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
        private static bool Locked(CameraFollow2D camera)=>new UnityEditor.SerializedObject(camera).FindProperty("lockVertical").boolValue;

        [UnityTest] public IEnumerator StreetAndHomeKeepHeightDuringJumpFallAndLandingAndKeepSmoothHorizontalFollow()
        {
            for(int phase=1;phase<=2;phase++)
            {
                yield return Load(phase);var player=Object.FindAnyObjectByType<PlayerController2D>();
                var camera=Camera.main;var follow=camera.GetComponent<CameraFollow2D>();Assert.That(Locked(follow),Is.True);
                Assert.That(camera.orthographicSize,Is.EqualTo(6.5f));float y=camera.transform.position.y;
                float cx=camera.transform.position.x,px=player.transform.position.x;
                Keys(Key.D);yield return new WaitForSeconds(.3f);Keys();
                Assert.That(camera.transform.position.x,Is.GreaterThan(cx+.05f));
                Assert.That(camera.transform.position.x-cx,Is.LessThan(player.transform.position.x-px));
                // Highest accessible surfaces exercise both ground jumps and elevated jumps.
                var platform=Object.FindObjectsByType<OneWayPlatform2D>().Select(p=>p.GetComponent<Collider2D>())
                    .Where(c=>c.bounds.center.x>20&&c.bounds.center.x<70).OrderByDescending(c=>c.bounds.max.y).First();
                player.Teleport(new Vector2(platform.bounds.center.x,platform.bounds.max.y+.72f));follow.Snap();
                yield return new WaitForSeconds(.2f);Assert.That(player.IsGrounded,Is.True);
                float baseline=player.transform.position.y,peak=baseline;bool descending=false;
                Keys(Key.Space);float deadline=Time.realtimeSinceStartup+1.5f;
                while(Time.realtimeSinceStartup<deadline)
                {
                    peak=Mathf.Max(peak,player.transform.position.y);descending|=player.GetComponent<Rigidbody2D>().linearVelocity.y<-.5f;
                    Assert.That(camera.transform.position.y,Is.EqualTo(y).Within(.0001f));
                    var bounds=player.GetComponent<Collider2D>().bounds;
                    Assert.That(bounds.min.y,Is.GreaterThan(camera.transform.position.y-camera.orthographicSize));
                    Assert.That(bounds.max.y,Is.LessThan(camera.transform.position.y+camera.orthographicSize));
                    yield return null;Keys();
                }
                Assert.That(peak-baseline,Is.GreaterThan(1.5f));Assert.That(descending,Is.True);Assert.That(player.IsGrounded,Is.True);
            }
        }
        [UnityTest] public IEnumerator FixedHeightSurvivesCheckpointRespawnAndTransitionToFinalLevel()
        {
            yield return Load(1);
            for(int phase=1;phase<=2;phase++)
            {
                var player=Object.FindAnyObjectByType<PlayerController2D>();var follow=Camera.main.GetComponent<CameraFollow2D>();
                float height=follow.transform.position.y;
                var checkpoint=Object.FindObjectsByType<Checkpoint2D>().OrderBy(c=>c.transform.position.x).ElementAt(1);
                player.Teleport(checkpoint.transform.position);Physics2D.SyncTransforms();yield return new WaitForSeconds(.15f);
                var life=player.GetComponent<PlayerLifeController>();Assert.That(life.RespawnPoint.x,Is.EqualTo(checkpoint.transform.position.x).Within(.02f));
                Assert.That(life.TakeDamage(player.transform.position,true),Is.True);
                Assert.That(follow.transform.position.y,Is.EqualTo(height).Within(.0001f));
                Assert.That(player.transform.position.x,Is.EqualTo(life.RespawnPoint.x).Within(.02f));
                if(phase==1)
                {
                    Object.FindAnyObjectByType<LevelFlowController>().CompleteLevel();float deadline=Time.realtimeSinceStartup+10;
                    while(SceneManager.GetActiveScene().name!=scenes[2]&&Time.realtimeSinceStartup<deadline)yield return null;
                    yield return null;Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo(scenes[2]));
                    Assert.That(Locked(Camera.main.GetComponent<CameraFollow2D>()),Is.True);
                    Assert.That(Camera.main.transform.position.y,Is.EqualTo(6.22193f).Within(.001f));
                }
            }
        }
    }
}
#endif
