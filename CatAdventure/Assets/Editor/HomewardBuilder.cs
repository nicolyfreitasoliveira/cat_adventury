using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CatAdventure.Collectibles;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Levels;
using CatAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace CatAdventure.EditorTools
{
    public static class HomewardBuilder
    {
        public const float Scale=790f/29126f;
        public const float Ground=48*Scale;
        private const string Segments="Assets/Settings/HomewardSegments";
        private static readonly List<PlatformRecord> platforms=new List<PlatformRecord>();
        private static readonly List<SegmentRecord> segments=new List<SegmentRecord>();
        [Serializable] public class PersonShape { public float personPpu;public Vector2[] head; }
        [Serializable] public class PlatformRecord { public string name,kind;public float sourceLeft,sourceRight,sourceTop,left,right,top; }
        [Serializable] public class SegmentRecord { public string name;public float sourceLeft,sourceRight,left,right; }
        [Serializable] public class Layout { public float pixelScale=Scale,exit=790,ground=Ground,crosswalkLeft=520*Scale,crosswalkRight=770*Scale;public PlatformRecord[] platforms;public SegmentRecord[] segments; }
        public static void Apply()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use isolated batchmode.");
            ConfigureStreet();AssetDatabase.SaveAssets();
            Debug.Log("HOMEWARD_OK: 790 units, unique starting alley and home, original gameplay/camera preserved.");
        }
        private static void ConfigureStreet()
        {
            var scene=EditorSceneManager.OpenScene(ProjectBuilder.Campaign[2]);
            if(GameObject.Find("Homeward Artwork")!=null)throw new InvalidOperationException("Homeward level already migrated.");
            Import("Assets/Art/Reference/HomewardOriginal.png",100,false);
            Directory.CreateDirectory(Segments);AssetDatabase.Refresh();
            var geometry=GameObject.Find("Geometry").transform;
            var floor=GameObject.Find("Provisional floor");
            var climbers=Object.FindObjectsByType<ClimbArea2D>().OrderBy(c=>c.transform.position.x).ToArray();
            foreach(var child in geometry.Cast<Transform>().ToArray())
            {
                if(child.gameObject==floor||child.GetComponent<ClimbArea2D>()!=null||child.GetComponent<LevelExit2D>()!=null||
                   child.GetComponent<DamageSource2D>()!=null&&child.position.y<-3)continue;
                Object.DestroyImmediate(child.gameObject);
            }
            foreach(var climb in climbers)foreach(Transform child in climb.transform.Cast<Transform>().ToArray())Object.DestroyImmediate(child.gameObject);
            foreach(Transform child in floor.transform.Cast<Transform>().ToArray())Object.DestroyImmediate(child.gameObject);
            foreach(var damage in Object.FindObjectsByType<DamageSource2D>().Where(d=>d.transform.position.y>-3).ToArray())Object.DestroyImmediate(damage.gameObject);
            var exit=Object.FindAnyObjectByType<LevelExit2D>();foreach(Transform child in exit.transform.Cast<Transform>().ToArray())Object.DestroyImmediate(child.gameObject);
            platforms.Clear();segments.Clear();
            var artwork=new GameObject("Homeward Artwork").transform;
            float cursor=-578*Scale;
            for(int i=0;i<8;i++)Piece("Left Wall Padding "+i,0,56,false);
            Piece("Starting Alley",0,650,false);Piece("Pedestrian Crossing",650,900,false);
            string pattern="ABBABAAB";
            for(int i=0;i<92;i++)
            {
                char part=i<88?pattern[i%8]:"ABBA"[i-88];
                Piece("Homeward Block "+i.ToString("00"),part=='A'?900:1230,part=='A'?1230:1510,false);
            }
            Piece("Cat Home End",1510,2172,false);
            for(int i=0;i<3;i++)Piece("Right Garden Padding "+i,1444,1510,false);
            float crossingLeft=520*Scale,crossingRight=770*Scale;
            floor.transform.position=new Vector3((crossingRight+cursor)/2,Ground-.5f,0);floor.GetComponent<BoxCollider2D>().size=new Vector2(cursor-crossingRight,1);
            Floor("Alley sidewalk",-578*Scale,crossingLeft,Ground);
            Floor("Crosswalk road",crossingLeft,crossingRight,0);
            var spawn=(Transform)new SerializedObject(Object.FindAnyObjectByType<LevelFlowController>()).FindProperty("initialSpawn").objectReferenceValue;
            spawn.position=new Vector3(0,Ground+.72f,0);Object.FindAnyObjectByType<PlayerController2D>().transform.position=spawn.position;
            Record(Object.FindAnyObjectByType<PlayerController2D>().transform);
            exit.transform.position=new Vector3(790,Ground+.95f,0);
            for(int i=0;i<climbers.Length;i++)
            {
                var target=platforms.Where(p=>p.kind=="Fence" || p.kind=="Wall cap").OrderBy(p=>Mathf.Abs((p.left+p.right)*.5f-(200+i*200))).First();
                climbers[i].transform.position=new Vector3((target.left+target.right)*.5f,Ground+1.1f,0);
                climbers[i].GetComponent<BoxCollider2D>().size=new Vector2(.45f,2.2f);
            }
            var ground=Object.FindObjectsByType<EnemyGroundMovement2D>().OrderBy(e=>e.transform.position.x).ToArray();
            for(int i=0;i<ground.Length;i++)
            {
                int section=i/5,index=i%5;float x=section*197.5f+new[]{46f,84f,123f,160f,181f}[index];
                ground[i].transform.position=new Vector3(x,Ground+.42f,0);
                var patrol=ground[i].GetComponent<PatrolEnemy2D>();var data=new SerializedObject(patrol);
                float range=index==4?data.FindProperty("patrolDistance").floatValue:7.5f;
                data.FindProperty("useSpawnRelativeRange").boolValue=true;data.FindProperty("patrolDistance").floatValue=range;
                data.FindProperty("leftPoint").vector2Value=new Vector2(x-range/2,Ground+.42f);data.FindProperty("rightPoint").vector2Value=new Vector2(x+range/2,Ground+.42f);data.ApplyModifiedPropertiesWithoutUndo();
                Record(ground[i].transform);
            }
            int airIndex=0;foreach(var air in Object.FindObjectsByType<AirPatrolEnemy2D>().OrderBy(e=>e.transform.position.x))
            {air.transform.position=new Vector3(135+airIndex*197.5f,Ground+(airIndex%2==0?4.35f:4.7f),0);Record(air.transform);airIndex++;}
            var checkpoints=Object.FindObjectsByType<Checkpoint2D>().OrderBy(c=>c.transform.position.x).ToArray();
            for(int i=0;i<checkpoints.Length;i++){checkpoints[i].transform.position=new Vector3(190+i*205,Ground+.6f,0);Record(checkpoints[i].transform);}
            var items=Object.FindObjectsByType<Collectible2D>().OrderBy(c=>c.transform.position.x).ToArray();int fish=0,milk=0,packet=0;
            foreach(var item in items)
            {
                var data=new SerializedObject(item);var shape=item.GetComponent<BoxCollider2D>();Physics2D.SyncTransforms();
                if(data.FindProperty("energyAmount").floatValue>0)Place(item,48+(packet+++.5f)*70,Ground);
                else if(data.FindProperty("healingLives").intValue>0)Place(item,28+(milk+++.5f)*735/19,Ground);
                else
                {
                    float wanted=25+(fish+.5f)*740/24;
                    if(fish++%2==0)
                    {
                        var target=platforms.Where(p=>p.right-p.left>1.1f&&p.left>8&&p.right<775&&p.kind!="Fence").OrderBy(p=>Mathf.Abs((p.left+p.right)*.5f-wanted)).First();
                        Place(item,(target.left+target.right)*.5f,target.top);
                    }
                    else Place(item,wanted,Ground);
                }
            }
            var flow=Object.FindAnyObjectByType<LevelFlowController>();var definition=new SerializedObject(flow.Definition);
            definition.FindProperty("title").stringValue="Caminho de Casa";definition.ApplyModifiedPropertiesWithoutUndo();
            File.WriteAllText("Assets/Settings/HomewardLayout.json",JsonUtility.ToJson(new Layout{platforms=platforms.ToArray(),segments=segments.ToArray()},true));
            EditorSceneManager.SaveScene(scene);AssetDatabase.Refresh();

            void Piece(string name,int from,int to,bool original)
            {
                float start=cursor,width=(to-from)*Scale;
                Render(name,Sprite("Slice "+from+"-"+to,from,to,0,724,original),new Vector2(cursor+width/2,(580-362)*Scale),artwork,-20);
                for(int row=0;row<3;row++)Render(name+" Subsoil "+row,Sprite("Soil "+from+"-"+to,from,to,692,724,false),new Vector2(cursor+width/2,-144*Scale-(16+row*32)*Scale),artwork,-20);
                segments.Add(new SegmentRecord{name=name,sourceLeft=from,sourceRight=to,left=start,right=start+width});
                if(!name.Contains("Padding"))
                {
                    Feature("Trash bag",5,54,486);Feature("Green bin",78,124,441);Feature("Green bin",158,202,423);
                    Feature("Lower wooden crate",67,107,482);Feature("Lower wooden crate",178,232,477);Feature("Upper wooden crate",193,232,439);
                    Feature("Trash bag",266,309,483);Feature("Green bin",311,383,435);Feature("Trash bag",382,421,481);
                    Feature("Wall cap",571,603,426);Feature("Wall cap",798,830,423);Feature("Fence",833,937,446);
                    Feature("Red car trunk",978,1014,476);Feature("Red car roof",1019,1108,410);Feature("Red car hood",1111,1200,473);
                    Feature("Blue car trunk",1247,1280,477);Feature("Blue car roof",1283,1380,419);Feature("Blue car hood",1384,1452,477);
                    Feature("Wall cap",1203,1235,423);Feature("Wall cap",1487,1541,439);
                    Feature("Mailbox",1643,1693,436);Feature("Wall cap",1709,1749,443);Feature("Home fence",1754,1851,449);
                    Feature("Wall cap",1866,1905,443);Feature("Fence",1990,2172,450);
                }
                cursor+=width;
                void Feature(string kind,int left,int right,int top)
                {
                    int a=Math.Max(left,from),b=Math.Min(right,to);if(b-a<8)return;
                    float x0=start+(a-from)*Scale,x1=start+(b-from)*Scale,y=(580-top)*Scale;
                    var obj=new GameObject("Platform Homeward "+name+" / "+kind+" "+a);obj.transform.SetParent(geometry,false);obj.transform.position=new Vector3((x0+x1)/2,y-.06f,0);
                    obj.AddComponent<BoxCollider2D>().size=new Vector2(x1-x0,.12f);obj.AddComponent<OneWayPlatform2D>().Configure();
                    platforms.Add(new PlatformRecord{name=obj.name,kind=kind,sourceLeft=a,sourceRight=b,sourceTop=top,left=x0,right=x1,top=y});
                }
            }
        }
        private static void Place(Collectible2D item,float x,float surface)
        {
            var shape=item.GetComponent<BoxCollider2D>();Physics2D.SyncTransforms();float half=shape.bounds.extents.y;
            var terrain=Object.FindObjectsByType<Collider2D>().Where(c=>!c.isTrigger&&c.attachedRigidbody==null).ToArray();
            for(int step=0;step<101;step++)
            {
                float px=x+(step%2==0?1:-1)*((step+1)/2)*.1f;
                item.transform.position=new Vector3(px,surface+half+.09f,0);Physics2D.SyncTransforms();
                if(terrain.Any(c=>shape.Distance(c).isValid&&shape.Distance(c).distance<.02f))continue;
                Record(item.transform);return;
            }
            throw new InvalidOperationException("No accessible placement for "+item.name);
        }
        private static void Record(Object obj){if(PrefabUtility.IsPartOfPrefabInstance(obj))PrefabUtility.RecordPrefabInstancePropertyModifications(obj);}
        private static void Floor(string name,float left,float right,float top)
        {
            var obj=new GameObject(name);obj.transform.SetParent(GameObject.Find("Geometry").transform,false);obj.transform.position=new Vector3((left+right)/2,top-.5f,0);
            obj.AddComponent<BoxCollider2D>().size=new Vector2(right-left,1);
        }
        private static Material Material()=>AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxPlayer.prefab").GetComponentInChildren<SpriteRenderer>().sharedMaterial;
        private static void Import(string path,float ppu,bool bottom)
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
            importer.spritePixelsPerUnit=ppu;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled=false;importer.isReadable=true;importer.alphaIsTransparency=true;importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=4096;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;
            settings.spritePivot=bottom?new Vector2(.5f,0):Vector2.one*.5f;settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.SaveAndReimport();
        }
        private static Sprite Sprite(string name,int from,int to,int top,int bottom,bool original)
        {
            string path=Segments+"/"+name.Replace(" ","_")+".asset";var result=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(result!=null)return result;
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Reference/HomewardOriginal.png");
            result=UnityEngine.Sprite.Create(texture,new Rect(from,724-bottom,to-from,bottom-top),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);result.name=name;AssetDatabase.CreateAsset(result,path);return result;
        }
        private static void Render(string name,Sprite sprite,Vector2 position,Transform parent,int order)
        {
            var obj=new GameObject(name);obj.transform.SetParent(parent,false);obj.transform.position=position;obj.transform.localScale=Vector3.one*(Scale*100);
            var renderer=obj.AddComponent<SpriteRenderer>();renderer.sprite=sprite;renderer.sharedMaterial=Material();renderer.sortingOrder=order;
        }
    }
}
