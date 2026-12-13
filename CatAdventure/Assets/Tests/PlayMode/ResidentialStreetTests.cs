#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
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
using Object=UnityEngine.Object;

namespace CatAdventure.Tests
{
    public sealed class ResidentialStreetTests
    {
        [Serializable] public class Platform {public string name,kind;public float sourceLeft,sourceRight,sourceTop,left,right,top;}
        [Serializable] public class Segment {public string name;public float sourceLeft,sourceRight,left,right;}
        [Serializable] public class Layout {public float pixelScale,exit;public Platform[] platforms;public Segment[] segments;}
        private InputTestContext input;private Keyboard keyboard;private GameSession session;private PlayerController2D player;private Layout layout;
        [UnitySetUp] public IEnumerator SetUp()
        {
            Time.timeScale=1;foreach(var old in Object.FindObjectsByType<GameSession>())Object.Destroy(old.gameObject);yield return null;
            input=new InputTestContext();keyboard=InputSystem.AddDevice<Keyboard>("Residential virtual test keyboard");
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/Campaign/Level02_Park.unity");
            session=Object.FindAnyObjectByType<GameSession>();session.NewGame();Keys();yield return new WaitForSeconds(.15f);
            player=Object.FindAnyObjectByType<PlayerController2D>();layout=JsonUtility.FromJson<Layout>(File.ReadAllText("Assets/Settings/ResidentialStreetLayout.json"));
        }
        [UnityTearDown] public IEnumerator TearDown()
        {
            Time.timeScale=1;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);
            var scene=SceneManager.GetActiveScene();SceneManager.SetActiveScene(SceneManager.CreateScene("After residential "+Guid.NewGuid().ToString("N")));
            yield return SceneManager.UnloadSceneAsync(scene);
            foreach(var old in Object.FindObjectsByType<GameSession>())Object.Destroy(old.gameObject);
            input?.Dispose();yield return null;
        }
        private void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
        [UnityTest] public IEnumerator StreetPreservesFramingAndHasOnlyOneStartSunAndAlley()
        {
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("Level02_Park"));
            Assert.That(Object.FindAnyObjectByType<LevelFlowController>().Definition.Title,Is.EqualTo("Rua Residencial"));
            Assert.That(Camera.main.orthographicSize,Is.EqualTo(6.5f));
            Assert.That(layout.exit,Is.EqualTo(750));Assert.That(layout.pixelScale,Is.EqualTo(.028f));
            Assert.That(layout.segments.Count(s=>s.name=="Park Exit Start"),Is.EqualTo(1));Assert.That(layout.segments.Count(s=>s.name=="Alley End"),Is.EqualTo(1));
            Assert.That(layout.segments.Length,Is.EqualTo(54));Assert.That(layout.segments.Min(s=>s.left),Is.LessThanOrEqualTo(-12));Assert.That(layout.segments.Max(s=>s.right),Is.GreaterThanOrEqualTo(764));
            foreach(var s in layout.segments)
            {
                Assert.That(s.right-s.left,Is.EqualTo((s.sourceRight-s.sourceLeft)*.028f).Within(.002f));
                if(s.name.StartsWith("Residential Block"))Assert.That(s.sourceRight,Is.LessThanOrEqualTo(1772));
            }
            var artwork=GameObject.Find("Residential Street Artwork");
            Assert.That(artwork.GetComponentsInChildren<SpriteRenderer>().Count(r=>r.name=="Single Street Sun"),Is.EqualTo(1));
            foreach(var visual in artwork.GetComponentsInChildren<SpriteRenderer>())
            {Assert.That(visual.flipX,Is.False);Assert.That(visual.transform.lossyScale.x,Is.EqualTo(visual.transform.lossyScale.y));Assert.That(visual.GetComponent<Collider2D>(),Is.Null);}
            var end=layout.segments.Single(s=>s.name=="Alley End");
            Assert.That(end.left+(1870-end.sourceLeft)*.028f,Is.EqualTo(750).Within(.05f));
            yield return null;
        }
        [UnityTest] public IEnumerator EveryPlatformMatchesItsSourcePixelSurfaceAndOnlyFloorIsSolid()
        {
            Assert.That(layout.platforms.Length,Is.GreaterThan(250));
            foreach(var p in layout.platforms)
            {
                var shape=GameObject.Find(p.name).GetComponent<BoxCollider2D>();
                Assert.That(shape.bounds.min.x,Is.EqualTo(p.left).Within(.002f));Assert.That(shape.bounds.max.x,Is.EqualTo(p.right).Within(.002f));Assert.That(shape.bounds.max.y,Is.EqualTo(p.top).Within(.002f));
                Assert.That(p.top,Is.EqualTo((532-p.sourceTop)*.028f).Within(.002f));
                Assert.That(shape.bounds.size.x,Is.EqualTo((p.sourceRight-p.sourceLeft)*.028f).Within(.002f));
                Assert.That(shape.isTrigger,Is.False);Assert.That(shape.GetComponent<OneWayPlatform2D>(),Is.Not.Null);Assert.That(shape.GetComponent<PlatformEffector2D>().useOneWay,Is.True);
            }
            foreach(var c in Object.FindObjectsByType<Collider2D>())
                if(!c.isTrigger&&c.attachedRigidbody==null&&c.GetComponent<OneWayPlatform2D>()==null)Assert.That(c.name,Is.EqualTo("Provisional floor"));
            Assert.That(GameObject.Find("Provisional floor").GetComponent<Collider2D>().bounds.max.y,Is.EqualTo(0));yield return null;
        }
        [UnityTest] public IEnumerator GroundDogsPassUnderActualCarBinAndCrateWithoutChangingHeight()
        {
            Time.timeScale=4;
            foreach(string kind in new[]{"Yellow car roof","Green bin","Wooden crate"})
            {
                var p=layout.platforms.First(x=>x.kind==kind&&x.left>15);float left=p.left-1,right=p.right+1;
                var dog=Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxEnemy.prefab"),new Vector3(left,.42f),Quaternion.identity);
                dog.transform.localScale=new Vector3(.896f,.84f,1);
                Physics2D.SyncTransforms();
                var patrol=new UnityEditor.SerializedObject(dog.GetComponent<PatrolEnemy2D>());
                patrol.FindProperty("leftPoint").vector2Value=new Vector2(left,.42f);patrol.FindProperty("rightPoint").vector2Value=new Vector2(right,.42f);patrol.ApplyModifiedPropertiesWithoutUndo();
                float deadline=Time.realtimeSinceStartup+5;
                while(dog.GetComponent<Rigidbody2D>().position.x<right-.15f&&Time.realtimeSinceStartup<deadline)
                {Assert.That(dog.GetComponent<Collider2D>().bounds.min.y,Is.EqualTo(0).Within(.01f));yield return null;}
                Assert.That(dog.GetComponent<Rigidbody2D>().position.x,Is.GreaterThan(right-.2f),kind);
                Assert.That(Physics2D.GetIgnoreCollision(dog.GetComponent<Collider2D>(),GameObject.Find(p.name).GetComponent<Collider2D>()),Is.True);
                Object.Destroy(dog);yield return null;
            }
        }
        [UnityTest] public IEnumerator PlayerCanUseCarHoodRoofAndDropThroughRoofWithS()
        {
            var hood=layout.platforms.First(p=>p.kind=="Yellow car hood");var roof=layout.platforms.First(p=>p.kind=="Yellow car roof");
            float x=(hood.left+hood.right)/2;player.Teleport(new Vector2(x,.72f));Physics2D.SyncTransforms();yield return new WaitForSeconds(.12f);
            Keys(Key.Space);yield return new WaitForSeconds(.1f);Keys();float deadline=Time.realtimeSinceStartup+3;
            var body=player.GetComponent<Rigidbody2D>();var shape=player.GetComponent<Collider2D>();var hoodShape=GameObject.Find(hood.name).GetComponent<Collider2D>();
            while((!player.IsGrounded||!shape.IsTouching(hoodShape))&&Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(shape.IsTouching(hoodShape)&&player.IsGrounded,Is.True,"Hood must be reachable from the sidewalk");
            Keys(Key.D,Key.Space);deadline=Time.realtimeSinceStartup+3;
            while(body.position.x<(roof.left+roof.right)/2&&Time.realtimeSinceStartup<deadline)yield return null;
            Keys();var roofShape=GameObject.Find(roof.name).GetComponent<Collider2D>();
            while((!player.IsGrounded||!shape.IsTouching(roofShape))&&Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(shape.IsTouching(roofShape)&&player.IsGrounded,Is.True,"Roof must be reachable from hood");
            Keys(Key.S);bool ignored=false;deadline=Time.realtimeSinceStartup+3;
            while((!player.IsGrounded||shape.bounds.min.y>.05f)&&Time.realtimeSinceStartup<deadline){ignored|=Physics2D.GetIgnoreCollision(shape,roofShape);yield return null;}
            Keys();Assert.That(ignored,Is.True);Assert.That(shape.bounds.min.y,Is.EqualTo(0).Within(.05f));Assert.That(Physics2D.GetIgnoreCollision(shape,roofShape),Is.False);Assert.That(session.Lives,Is.EqualTo(3));
        }
        [UnityTest] public IEnumerator CollectiblesHaveReachableSupportingSurfacesAndCheckpointsRespawnOnSidewalk()
        {
            var reachable=new System.Collections.Generic.HashSet<Platform>(layout.platforms.Where(p=>p.top<=2.44f));
            for(int pass=0;pass<4;pass++)foreach(var p in layout.platforms)
                if(reachable.Any(a=>p.top-a.top<=2.44f&&Mathf.Max(0,Mathf.Max(p.left-a.right,a.left-p.right))<3))reachable.Add(p);
            int raised=0;var items=Object.FindObjectsByType<Collectible2D>();Assert.That(items.Length,Is.EqualTo(53));
            foreach(var item in items)
            {
                Assert.That(item.transform.position.x,Is.InRange(0,750));
                if(item.GetComponent<Collider2D>().bounds.min.y>.2f)
                {raised++;Assert.That(reachable.Any(p=>item.transform.position.x>=p.left-.3f&&item.transform.position.x<=p.right+.3f&&Mathf.Abs(item.GetComponent<Collider2D>().bounds.min.y-p.top-.09f)<.03f),Is.True,item.name);}
            }
            Assert.That(raised,Is.GreaterThanOrEqualTo(10));
            var checkpoints=Object.FindObjectsByType<Checkpoint2D>().OrderBy(c=>c.transform.position.x).ToArray();Assert.That(checkpoints.Length,Is.EqualTo(3));
            player.Teleport(new Vector2(checkpoints[1].transform.position.x,.72f));Physics2D.SyncTransforms();yield return new WaitForSeconds(.15f);
            var life=player.GetComponent<PlayerLifeController>();Assert.That(life.RespawnPoint.x,Is.EqualTo(checkpoints[1].transform.position.x).Within(.01f));
            player.Teleport(new Vector2(life.RespawnPoint.x,-6));Physics2D.SyncTransforms();yield return new WaitForSeconds(.15f);
            Assert.That(player.transform.position.x,Is.EqualTo(checkpoints[1].transform.position.x).Within(.02f));Assert.That(session.Lives,Is.EqualTo(2));
        }
        [UnityTest] public IEnumerator AlleyExitTransfersToOriginalForestScene()
        {
            Assert.That(Object.FindAnyObjectByType<LevelExit2D>().transform.position.x,Is.EqualTo(750));
            player.Teleport(new Vector2(749,.72f));Keys(Key.D);float deadline=Time.realtimeSinceStartup+4;
            while(SceneManager.GetActiveScene().name=="Level02_Park"&&Time.realtimeSinceStartup<deadline)yield return null;
            Keys();Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("Level03_Forest"));
        }
        [UnityTest] public IEnumerator DefinitivePersonIsTransparentStaticAndKeepsOriginalHeight()
        {
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/Campaign/Level01_Neighborhood.unity");yield return null;
            var helper=GameObject.Find("Park Starting Helper");var visual=helper.transform.Find("Person Visual").GetComponent<SpriteRenderer>();
            Assert.That(helper.GetComponentsInChildren<SpriteRenderer>().Length,Is.EqualTo(1));Assert.That(visual.sprite.name,Is.EqualTo("ParkPerson"));
            Assert.That(visual.bounds.size.y,Is.EqualTo(3.8f).Within(.001f));Assert.That(visual.bounds.min.y,Is.EqualTo(helper.transform.position.y).Within(.001f));
            Assert.That(visual.sprite.texture.filterMode,Is.EqualTo(FilterMode.Point));Assert.That(visual.sprite.texture.GetPixels32()[0].a,Is.Zero);
            var head=helper.GetComponentInChildren<PolygonCollider2D>();Assert.That(head,Is.Not.Null);Assert.That(head.bounds.max.y,Is.EqualTo(visual.bounds.max.y).Within(.001f));
            Assert.That(helper.GetComponentInChildren<Animator>(),Is.Null);Assert.That(helper.GetComponentInChildren<Rigidbody2D>(),Is.Null);
        }
    }
}
#endif
