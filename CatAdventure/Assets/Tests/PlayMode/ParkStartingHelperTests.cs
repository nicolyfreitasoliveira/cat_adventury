#if UNITY_EDITOR
using System.Collections;
using CatAdventure.Core;
using CatAdventure.Health;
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
    public sealed class ParkStartingHelperTests
    {
        private InputTestContext input;
        private Keyboard keyboard;
        private GameSession session;
        private PlayerController2D motor;
        private Rigidbody2D body;
        private Collider2D player,head;
        private GameObject helper;
        [UnitySetUp] public IEnumerator SetUp()
        {
            Time.timeScale=1;
            foreach(var old in Object.FindObjectsByType<GameSession>())Object.Destroy(old.gameObject);
            yield return null;
            input=new InputTestContext();keyboard=InputSystem.AddDevice<Keyboard>("Park helper virtual test keyboard");
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/Campaign/Level01_Neighborhood.unity");
            session=Object.FindAnyObjectByType<GameSession>();session.NewGame();Keys();yield return new WaitForSeconds(.2f);
            motor=Object.FindAnyObjectByType<PlayerController2D>();body=motor.GetComponent<Rigidbody2D>();player=motor.GetComponent<Collider2D>();
            helper=GameObject.Find("Park Starting Helper");Assert.That(helper,Is.Not.Null);
            head=helper.transform.Find("Helper Head Platform").GetComponent<Collider2D>();
        }
        [UnityTearDown] public IEnumerator TearDown()
        {
            Time.timeScale=1;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);
            var scene=SceneManager.GetActiveScene();
            if(scene.path.StartsWith("Assets/Scenes/"))
            {
                SceneManager.SetActiveScene(SceneManager.CreateScene("After helper test "+System.Guid.NewGuid().ToString("N")));
                yield return SceneManager.UnloadSceneAsync(scene);
            }
            foreach(var old in Object.FindObjectsByType<GameSession>())Object.Destroy(old.gameObject);
            input?.Dispose();yield return null;
        }
        private void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
        private IEnumerator LandOnHead()
        {
            Assert.That(motor.IsGrounded,Is.True);Assert.That(player.bounds.min.y,Is.GreaterThan(5));
            Keys(Key.D,Key.Space);float deadline=Time.realtimeSinceStartup+3;
            while(body.position.x<7.6f&&Time.realtimeSinceStartup<deadline)yield return null;
            Keys();
            while((!motor.IsGrounded||!player.IsTouching(head))&&Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(motor.IsGrounded&&player.IsTouching(head),Is.True,"Real jump from the original branch must land on the helper head");
            Assert.That(player.Distance(head).distance,Is.LessThan(.03f));
            Assert.That(player.bounds.min.y,Is.InRange(head.bounds.min.y-.05f,head.bounds.max.y+.05f));
        }
        private IEnumerator ReachFloor()
        {
            Keys(Key.D);float deadline=Time.realtimeSinceStartup+4;
            while(body.position.x<9.5f&&Time.realtimeSinceStartup<deadline)yield return null;
            Keys();
            while((!motor.IsGrounded||player.bounds.min.y>.08f)&&Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(body.position.x,Is.GreaterThanOrEqualTo(9.5f));Assert.That(motor.IsGrounded,Is.True);
            Assert.That(player.bounds.min.y,Is.EqualTo(GameObject.Find("Park path floor").GetComponent<Collider2D>().bounds.max.y).Within(.05f));
        }
        [UnityTest] public IEnumerator JumpFromBranchToHeadThenWalkToFloorWithoutDamage()
        {
            yield return LandOnHead();yield return ReachFloor();Assert.That(session.Lives,Is.EqualTo(3));
        }
        [UnityTest] public IEnumerator HeadUsesExistingOneWaySupportAndSRestoresCollisionBelowIt()
        {
            Assert.That(helper.GetComponentsInChildren<Collider2D>().Length,Is.EqualTo(1));
            Assert.That(helper.GetComponentInChildren<EnemyContact2D>(),Is.Null);Assert.That(helper.GetComponentInChildren<DamageSource2D>(),Is.Null);
            Assert.That(helper.GetComponentInChildren<Rigidbody2D>(),Is.Null);
            Assert.That(head.GetComponent<OneWayPlatform2D>(),Is.Not.Null);Assert.That(head.isTrigger,Is.False);
            var hair=helper.transform.Find("Person Visual").GetComponent<SpriteRenderer>();
            Assert.That(head.bounds.max.y,Is.EqualTo(hair.bounds.max.y).Within(.001f));
            yield return LandOnHead();Keys(Key.S);float deadline=Time.realtimeSinceStartup+3;bool ignored=false;
            while((player.bounds.max.y>=head.bounds.min.y||!motor.IsGrounded)&&Time.realtimeSinceStartup<deadline)
            {ignored|=Physics2D.GetIgnoreCollision(player,head);yield return null;}
            Keys();yield return new WaitForFixedUpdate();
            Assert.That(ignored,Is.True);Assert.That(Physics2D.GetIgnoreCollision(player,head),Is.False);
            Assert.That(motor.IsGrounded,Is.True);Assert.That(session.Lives,Is.EqualTo(3));
        }
        [UnityTest] public IEnumerator WalkingOffBranchWithoutJumpDoesNotSoftlock()
        {
            yield return ReachFloor();Assert.That(session.Lives,Is.EqualTo(3));
        }
        [UnityTest] public IEnumerator CheckpointRespawnStillReturnsToBranchAndCanRepeatHelperRoute()
        {
            var life=motor.GetComponent<PlayerLifeController>();Vector2 original=life.RespawnPoint;
            yield return LandOnHead();Assert.That(life.TakeDamage(body.position,true),Is.True);yield return new WaitForSeconds(.2f);
            Assert.That(Vector2.Distance(body.position,original),Is.LessThan(.12f));Assert.That(session.Lives,Is.EqualTo(2));
            yield return LandOnHead();yield return ReachFloor();Assert.That(session.Lives,Is.EqualTo(2));
        }
    }
}
#endif
