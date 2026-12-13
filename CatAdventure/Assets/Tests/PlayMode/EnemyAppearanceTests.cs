#if UNITY_EDITOR
using System.Collections;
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
    public sealed class EnemyAppearanceTests
    {
        private GameObject arena;
        private GameSession session;
        private PlayerController2D motor;
        private InputTestContext input;
        private static readonly string[] Poses={"Dog_Idle","Dog_Walk","Dog_Defeated","Pigeon_Fly","Pigeon_Defeated"};
        [UnitySetUp] public IEnumerator SetUp()
        {
            Time.timeScale=1;
            foreach(var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            yield return null;
            input=new InputTestContext(); arena=new GameObject("Enemy appearance arena");
            session=new GameObject("Enemy appearance session").AddComponent<GameSession>(); session.NewGame();
            var floor=new GameObject("Floor"); floor.transform.SetParent(arena.transform); floor.transform.position=new Vector3(-100,-.5f);
            floor.AddComponent<BoxCollider2D>().size=new Vector2(40,1);
            var player=Prefab("SandboxPlayer",new Vector2(-112,.72f)); motor=player.GetComponent<PlayerController2D>();
            player.GetComponent<PlayerLifeController>().Initialize(session,new Vector2(-112,.72f));
            yield return new WaitForSeconds(.15f);
        }
        [UnityTearDown] public IEnumerator TearDown()
        {
            Time.timeScale=1; if(arena!=null) Object.Destroy(arena);
            var scene=SceneManager.GetActiveScene();
            if(scene.path.StartsWith("Assets/Scenes/"))
            {
                SceneManager.SetActiveScene(SceneManager.CreateScene("After enemy appearance "+System.Guid.NewGuid().ToString("N")));
                yield return SceneManager.UnloadSceneAsync(scene);
            }
            foreach(var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            input?.Dispose(); yield return null;
        }
        private GameObject Prefab(string name,Vector2 position)=>Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/"+name+".prefab"),position,Quaternion.identity,arena.transform);
        private static void Float(Object component,string name,float value)
        {
            var data=new UnityEditor.SerializedObject(component); data.FindProperty(name).floatValue=value; data.ApplyModifiedPropertiesWithoutUndo();
        }
        [UnityTest] public IEnumerator FiveTransparentSpritesHaveConsistentPixelImportAndFeet()
        {
            foreach(string name in Poses)
            {
                string path="Assets/Sprites/Enemies/"+name+".png";
                var sprite=UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path); Assert.That(sprite,Is.Not.Null);
                Assert.That(sprite.texture.width,Is.EqualTo(256));Assert.That(sprite.texture.height,Is.EqualTo(256));
                Assert.That(sprite.pivot,Is.EqualTo(new Vector2(128,16)));Assert.That(sprite.pixelsPerUnit,Is.EqualTo(100));
                var importer=(UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path);
                Assert.That(importer.filterMode,Is.EqualTo(FilterMode.Point));Assert.That(importer.mipmapEnabled,Is.False);
                Assert.That(importer.textureCompression,Is.EqualTo(UnityEditor.TextureImporterCompression.Uncompressed));
                var pixels=sprite.texture.GetPixels32();int lowest=256,count=0;
                for(int i=0;i<pixels.Length;i++)if(pixels[i].a>0){lowest=Mathf.Min(lowest,i/256);count++;}
                Assert.That(lowest,Is.EqualTo(16));Assert.That(count,Is.GreaterThan(10000));
                Assert.That(pixels[0].a,Is.Zero);Assert.That(pixels[pixels.Length-1].a,Is.Zero);
            }
            yield return null;
        }
        [UnityTest] public IEnumerator DogUsesIdleWalkAndFlipsWithRealPatrolWithoutChangingHitbox()
        {
            var still=Prefab("SandboxStaticEnemy",new Vector2(-106,.6f));
            var dog=Prefab("DogFast",new Vector2(-100,.375f));
            dog.transform.localScale=new Vector3(.8f,.75f,1);
            var patrol=dog.GetComponent<PatrolEnemy2D>();
            Float(patrol,"patrolDistance",1); // Awake already captured the serialized range; set endpoints explicitly.
            var data=new UnityEditor.SerializedObject(patrol);
            data.FindProperty("leftPoint").vector2Value=new Vector2(-100.5f,.375f);
            data.FindProperty("rightPoint").vector2Value=new Vector2(-99.5f,.375f);data.ApplyModifiedPropertiesWithoutUndo();
            var appearance=dog.GetComponent<EnemyAppearance>();var collider=dog.GetComponent<BoxCollider2D>();
            Vector2 size=collider.size,offset=collider.offset;
            yield return new WaitForSeconds(.1f);
            Assert.That(still.GetComponent<EnemyAppearance>().Pose,Is.EqualTo("Idle"));
            Assert.That(appearance.Pose,Is.EqualTo("Walk"));Assert.That(appearance.Visual.sprite.name,Is.EqualTo("Dog_Walk"));
            float end=Time.realtimeSinceStartup+2;
            while(!appearance.Visual.flipX && Time.realtimeSinceStartup<end)yield return null;
            Assert.That(appearance.Visual.flipX,Is.True);
            Assert.That(collider.size,Is.EqualTo(size));Assert.That(collider.offset,Is.EqualTo(offset));
            Assert.That(appearance.Visual.transform.position.y,Is.EqualTo(collider.bounds.min.y).Within(.01f));
            Assert.That(Mathf.Abs(appearance.Visual.transform.lossyScale.x),Is.EqualTo(Mathf.Abs(appearance.Visual.transform.lossyScale.y)).Within(.0001f));
        }
        [UnityTest] public IEnumerator PigeonFliesAndTurnsOnExistingAirPatrol()
        {
            var pigeon=Prefab("Bee",new Vector2(-100,3.2f)); var appearance=pigeon.GetComponent<EnemyAppearance>();
            var shape=pigeon.GetComponent<BoxCollider2D>();
            yield return new WaitForSeconds(.1f);
            Assert.That(appearance.Pose,Is.EqualTo("Fly"));Assert.That(appearance.Visual.sprite.name,Is.EqualTo("Pigeon_Fly"));
            Assert.That(pigeon.transform.position.x,Is.GreaterThan(-100));
            float end=Time.realtimeSinceStartup+3;
            while(!appearance.Visual.flipX && Time.realtimeSinceStartup<end)yield return null;
            Assert.That(appearance.Visual.flipX,Is.True);Assert.That(pigeon.transform.position.y,Is.EqualTo(3.2f).Within(.01f));
            Assert.That(shape.bounds.size.x,Is.EqualTo(.8f).Within(.001f));Assert.That(shape.bounds.size.y,Is.EqualTo(.65f).Within(.001f));
        }
        [UnityTest] public IEnumerator DogStompShowsDefeatedBeforeRemovalAndScoresOnce()=>Stomp("SandboxStaticEnemy",false);
        [UnityTest] public IEnumerator PigeonStompShowsDefeatedBeforeRemovalAndScoresOnce()=>Stomp("Bee",true);
        private IEnumerator Stomp(string prefab,bool aerial)
        {
            var enemy=Prefab(prefab,new Vector2(-100,aerial?1.8f:.6f));
            if(aerial)Float(enemy.GetComponent<AirPatrolEnemy2D>(),"speed",0);
            var appearance=enemy.GetComponent<EnemyAppearance>();var contact=enemy.GetComponent<EnemyContact2D>();
            motor.Teleport(new Vector2(-100,4));motor.GetComponent<Rigidbody2D>().linearVelocity=new Vector2(0,-5);Physics2D.SyncTransforms();
            float end=Time.realtimeSinceStartup+2;
            while(!contact.IsDefeated && Time.realtimeSinceStartup<end)yield return null;
            Assert.That(contact.IsDefeated,Is.True);Assert.That(session.Lives,Is.EqualTo(3));Assert.That(session.Score,Is.EqualTo(200));
            Assert.That(motor.GetComponent<Rigidbody2D>().linearVelocity.y,Is.GreaterThan(0));
            Assert.That(enemy.GetComponent<BoxCollider2D>().enabled,Is.False);
            Assert.That(appearance.Pose,Is.EqualTo("Defeated"));Assert.That(appearance.Visual.sprite.name,Is.EqualTo(aerial?"Pigeon_Defeated":"Dog_Defeated"));
            Assert.That(appearance.Visual.enabled,Is.True);Assert.That(appearance.Visual.transform.lossyScale.y,Is.GreaterThan(.1f));
            Vector3 position=enemy.transform.position;
            yield return new WaitForSecondsRealtime(.2f);Assert.That(appearance.Visual.enabled,Is.True);
            yield return new WaitForSecondsRealtime(.3f);Assert.That(appearance.Visual.enabled,Is.False);
            Assert.That(Vector3.Distance(enemy.transform.position,position),Is.LessThan(.01f));Assert.That(session.Score,Is.EqualTo(200));
        }
        [UnityTest] public IEnumerator AllEnemiesInFourScenesInheritSpeciesAndKeepGroundAndAirProfiles()
        {
            foreach(string name in new[]{"Sandbox/Sandbox","Campaign/Level01_Neighborhood","Campaign/Level02_Park","Campaign/Level03_Forest"})
            {
                yield return SceneManager.LoadSceneAsync("Assets/Scenes/"+name+".unity");yield return new WaitForSeconds(.2f);
                var enemies=Object.FindObjectsByType<EnemyContact2D>();Assert.That(enemies.Length,Is.GreaterThan(0));
                foreach(var enemy in enemies)
                {
                    var appearance=enemy.GetComponent<EnemyAppearance>();Assert.That(appearance,Is.Not.Null,enemy.name);
                    bool aerial=enemy.GetComponent<AirPatrolEnemy2D>()!=null;
                    Assert.That(appearance.Visual.sprite.name,Does.StartWith(aerial?"Pigeon_":"Dog_"));
                    Assert.That(enemy.GetComponent<SpriteRenderer>().enabled,Is.False);
                    Assert.That(appearance.Visual.color,Is.EqualTo(Color.white));
                    var shape=enemy.GetComponent<BoxCollider2D>();Assert.That(shape.size,Is.EqualTo(Vector2.one));Assert.That(shape.offset,Is.EqualTo(Vector2.zero));
                    Assert.That(appearance.Visual.transform.position.y,Is.EqualTo(shape.bounds.min.y).Within(.02f));
                    if(!aerial && name.StartsWith("Campaign"))Assert.That(shape.bounds.size.y,Is.EqualTo(.84f).Within(.01f));
                }
            }
        }
    }
}
#endif
