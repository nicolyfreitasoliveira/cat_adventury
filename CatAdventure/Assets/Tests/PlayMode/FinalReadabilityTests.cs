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
using Object=UnityEngine.Object;

namespace CatAdventure.Tests
{
    public sealed class FinalReadabilityTests
    {
        private InputTestContext input;
        private GameSession session;
        private PlayerController2D player;
        [UnitySetUp] public IEnumerator SetUp()
        {
            Time.timeScale=1;foreach(var old in Object.FindObjectsByType<GameSession>())Object.Destroy(old.gameObject);
            yield return null;input=new InputTestContext();
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/Campaign/Level01_Neighborhood.unity");
            session=Object.FindAnyObjectByType<GameSession>();session.NewGame();yield return new WaitForSeconds(.15f);
            player=Object.FindAnyObjectByType<PlayerController2D>();
        }
        [UnityTearDown] public IEnumerator TearDown()
        {
            Time.timeScale=1;var scene=SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("After readability "+System.Guid.NewGuid().ToString("N")));
            yield return SceneManager.UnloadSceneAsync(scene);
            foreach(var old in Object.FindObjectsByType<GameSession>())Object.Destroy(old.gameObject);
            input?.Dispose();yield return null;
        }
        private static void Field(Object target,string name,object value)
        {
            var data=new UnityEditor.SerializedObject(target);var field=data.FindProperty(name);
            if(value is Vector2 vector)field.vector2Value=vector;else if(value is float number)field.floatValue=number;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        private GameObject Dog(float x)
        {
            var dog=Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxEnemy.prefab"),new Vector3(x,.42f,0),Quaternion.identity);
            dog.transform.localScale=new Vector3(.896f,.84f,1);Physics2D.SyncTransforms();return dog;
        }
        private Collider2D Furniture(string label)
        {
            var terrain=Object.FindObjectsByType<Collider2D>().Where(c=>!c.isTrigger&&c.attachedRigidbody==null&&!EnemyGroundMovement2D.IsOneWayTerrain(c)&&c.bounds.max.y>.05f&&c.bounds.min.y<.84f).ToArray();
            return Object.FindObjectsByType<Collider2D>().First(c=>c.name.Contains(label)&&
                !terrain.Any(t=>t.bounds.min.x<c.bounds.max.x+1.1f&&t.bounds.max.x>c.bounds.min.x-1.1f));
        }
        [UnityTest] public IEnumerator DogsCrossRealParkBenchAndFountainInBothDirections()
        {
            Time.timeScale=4;
            foreach(string label in new[]{"Bench seat","Fountain base"})
            {
                var furniture=Furniture(label);float left=furniture.bounds.min.x-.55f,right=furniture.bounds.max.x+.55f;
                var dog=Dog(left);var patrol=dog.GetComponent<PatrolEnemy2D>();
                Field(patrol,"leftPoint",new Vector2(left,.42f));Field(patrol,"rightPoint",new Vector2(right,.42f));
                var shape=dog.GetComponent<Collider2D>();bool crossed=false;float deadline=Time.realtimeSinceStartup+8;
                while(Time.realtimeSinceStartup<deadline)
                {
                    Assert.That(shape.bounds.min.y,Is.EqualTo(0).Within(.01f));
                    if(dog.GetComponent<Rigidbody2D>().position.x>right-.15f)crossed=true;
                    if(crossed&&dog.GetComponent<Rigidbody2D>().position.x<left+.15f)break;
                    yield return null;
                }
                Assert.That(crossed,Is.True,label+" must not stop forward patrol");
                Assert.That(dog.GetComponent<Rigidbody2D>().position.x,Is.LessThan(left+.2f),label+" must not stop return patrol");
                Assert.That(Physics2D.GetIgnoreCollision(shape,furniture),Is.True);
                Assert.That(Physics2D.GetIgnoreCollision(shape,GameObject.Find("Park path floor").GetComponent<Collider2D>()),Is.False);
                Object.Destroy(dog);yield return null;
            }
        }
        [UnityTest] public IEnumerator EveryConfiguredParkPatrolCoversItsExpandedLane()
        {
            var dogs=Object.FindObjectsByType<PatrolEnemy2D>();Assert.That(dogs.Length,Is.EqualTo(8));
            float[] min=dogs.Select(d=>d.transform.position.x).ToArray(),max=(float[])min.Clone();
            foreach(var dog in dogs)Assert.That(new UnityEditor.SerializedObject(dog).FindProperty("patrolDistance").floatValue,Is.EqualTo(5.5f));
            Time.timeScale=4;float until=Time.time+14;
            while(Time.time<until)
            {
                for(int i=0;i<dogs.Length;i++)
                {
                    float x=dogs[i].GetComponent<Rigidbody2D>().position.x;min[i]=Mathf.Min(min[i],x);max[i]=Mathf.Max(max[i],x);
                    Assert.That(dogs[i].GetComponent<Collider2D>().bounds.min.y,Is.EqualTo(0).Within(.01f));
                }
                yield return null;
            }
            for(int i=0;i<dogs.Length;i++)Assert.That(max[i]-min[i],Is.GreaterThan(4.7f),dogs[i].name+" should patrol rather than alternate in place");
        }
        [UnityTest] public IEnumerator FloorContactMarginDoesNotBlockMovementButWallsAndEdgesStillDo()
        {
            var floor=new GameObject("Probe floor");floor.transform.position=new Vector3(-100,-.5f,0);floor.AddComponent<BoxCollider2D>().size=new Vector2(10,1);
            var dog=Dog(-103);dog.GetComponent<PatrolEnemy2D>().enabled=false;
            dog.GetComponent<Rigidbody2D>().position=new Vector2(-103,.419f);Physics2D.SyncTransforms();
            var motor=dog.GetComponent<EnemyGroundMovement2D>();
            for(int i=0;i<20;i++){Assert.That(motor.TryMove(1,2),Is.True);yield return new WaitForFixedUpdate();}
            Assert.That(dog.GetComponent<Rigidbody2D>().position.x,Is.GreaterThan(-102.3f));
            var wall=new GameObject("Probe wall");wall.transform.position=new Vector3(-100,.5f,0);var shape=wall.AddComponent<BoxCollider2D>();shape.size=new Vector2(.4f,1);
            Physics2D.SyncTransforms();
            for(int i=0;i<80;i++){motor.TryMove(1,2);yield return new WaitForFixedUpdate();}
            Assert.That(dog.GetComponent<Collider2D>().bounds.max.x,Is.LessThanOrEqualTo(shape.bounds.min.x+.01f));
            Object.Destroy(wall);yield return null;
            for(int i=0;i<180;i++){motor.TryMove(1,2);yield return new WaitForFixedUpdate();}
            Assert.That(dog.GetComponent<Collider2D>().bounds.max.x,Is.LessThanOrEqualTo(-95+.01f));
        }
        [UnityTest] public IEnumerator EnlargedDogKeepsPhysicalPlatformSeparationAndStillDamagesAndCanBeStomped()
        {
            var furniture=Furniture("Bench seat");var dog=Dog(furniture.bounds.center.x);dog.GetComponent<PatrolEnemy2D>().enabled=false;
            var life=player.GetComponent<PlayerLifeController>();var body=player.GetComponent<Rigidbody2D>();
            player.Teleport(new Vector2(furniture.bounds.center.x,furniture.bounds.max.y+.72f));Physics2D.SyncTransforms();
            yield return new WaitForSeconds(.3f);
            Assert.That(session.Lives,Is.EqualTo(3));Assert.That(life.IsInvulnerable,Is.False);
            Assert.That(dog.GetComponent<Collider2D>().Distance(player.GetComponent<Collider2D>()).distance,Is.GreaterThan(.02f));
            player.Teleport(dog.transform.position);Physics2D.SyncTransforms();yield return new WaitForSeconds(.1f);
            Assert.That(session.Lives,Is.EqualTo(2),"Actual contact must still damage");
            int score=session.Score;
            // Leave the bench before stomping: its safe top should intercept
            // a fall directly above the dog underneath it.
            float stompX=Furniture("Fountain base").bounds.min.x-.55f;
            dog.GetComponent<Rigidbody2D>().position=new Vector2(stompX,.42f);
            dog.transform.position=new Vector3(stompX,.42f,0);
            Physics2D.SyncTransforms();
            player.Teleport(new Vector2(stompX,3));body.linearVelocity=new Vector2(0,-5);Physics2D.SyncTransforms();
            float deadline=Time.realtimeSinceStartup+2;
            while(!dog.GetComponent<EnemyContact2D>().IsDefeated&&Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(dog.GetComponent<EnemyContact2D>().IsDefeated,Is.True);Assert.That(session.Score,Is.GreaterThanOrEqualTo(score+200));Assert.That(body.linearVelocity.y,Is.GreaterThan(0));
        }
        [UnityTest] public IEnumerator ItemImportDensitiesIncreaseSizeWithoutChangingPixelArtOrValues()
        {
            foreach(var pair in new[]{("Fish",134f),("Milk",510f),("Sachet",360f)})
            {
                var sprite=UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Collectibles/"+pair.Item1+".png");
                Assert.That(sprite.pixelsPerUnit,Is.EqualTo(pair.Item2));Assert.That(sprite.texture.filterMode,Is.EqualTo(FilterMode.Point));
            }
            foreach(string name in new[]{"SandboxCollectible","SandboxHealingCollectible","SachetCollectible"})
            {
                var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/"+name+".prefab");
                var sprite=prefab.GetComponent<SpriteRenderer>().sprite;var expected=(Vector2)sprite.bounds.size;
                if(sprite.name=="Milk")expected.x*=.9f;
                Assert.That(prefab.GetComponent<BoxCollider2D>().size,Is.EqualTo(expected));
            }
            yield return null;
        }
    }
}
#endif
