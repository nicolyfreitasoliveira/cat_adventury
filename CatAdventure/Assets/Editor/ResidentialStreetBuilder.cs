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
    public static class ResidentialStreetBuilder
    {
        public const float Scale=.028f;
        private const string Segments="Assets/Settings/ResidentialStreetSegments";
        private static readonly List<PlatformRecord> platforms=new List<PlatformRecord>();
        private static readonly List<SegmentRecord> segments=new List<SegmentRecord>();
        [Serializable] public class PersonShape { public float personPpu;public Vector2[] head; }
        [Serializable] public class PlatformRecord { public string name,kind;public float sourceLeft,sourceRight,sourceTop,left,right,top; }
        [Serializable] public class SegmentRecord { public string name;public float sourceLeft,sourceRight,left,right; }
        [Serializable] public class Layout { public float pixelScale=Scale,exit=750;public PlatformRecord[] platforms;public SegmentRecord[] segments; }
        public static void Apply()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use isolated batchmode.");
            ConfigurePerson();ConfigureStreet();AssetDatabase.SaveAssets();
            Debug.Log("RESIDENTIAL_OK: static person sprite, 750-unit street, unique alley, unchanged camera/runtime systems.");
        }
        private static void ConfigurePerson()
        {
            var data=JsonUtility.FromJson<PersonShape>(File.ReadAllText("Assets/Settings/ParkPersonShape.json"));
            string path="Assets/Sprites/NPC/ParkPerson.png";Import(path,data.personPpu,true);
            var root=PrefabUtility.LoadPrefabContents(ParkStartingHelperBuilder.PrefabPath);
            try
            {
                var head=root.transform.Find("Helper Head Platform");
                foreach(var child in root.transform.Cast<Transform>().ToArray())if(child!=head)Object.DestroyImmediate(child.gameObject);
                var visual=new GameObject("Person Visual");visual.transform.SetParent(root.transform,false);
                var renderer=visual.AddComponent<SpriteRenderer>();renderer.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
                renderer.sharedMaterial=Material();renderer.sortingOrder=-1;
                foreach(var collider in head.GetComponents<Collider2D>())Object.DestroyImmediate(collider);
                head.localPosition=Vector3.zero;var polygon=head.gameObject.AddComponent<PolygonCollider2D>();polygon.points=data.head;
                head.GetComponent<OneWayPlatform2D>().Configure();
                PrefabUtility.SaveAsPrefabAsset(root,ParkStartingHelperBuilder.PrefabPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        private static void ConfigureStreet()
        {
            var scene=EditorSceneManager.OpenScene(ProjectBuilder.Campaign[1]);
            if(GameObject.Find("Residential Street Artwork")!=null)throw new InvalidOperationException("Street already migrated.");
            Import("Assets/Art/ResidentialStreet/StreetRepeat.png",100,false);
            Import("Assets/Art/Reference/ResidentialStreetOriginal.png",100,false);
            Import("Assets/Art/ResidentialStreet/StreetSun.png",100,false);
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
            var artwork=new GameObject("Residential Street Artwork").transform;
            float cursor=-16;
            Piece("Park Exit Start",0,710,false);
            string pattern="ABBA BAAB".Replace(" ","");
            for(int i=0;i<50;i++)
            {
                char part=i<48?pattern[i%8]:(i==48?'A':'B');
                Piece("Residential Block "+i.ToString("00"),part=='A'?710:1165,part=='A'?1165:1772,false);
            }
            Piece("Alley End",1772,2172,false);
            Piece("Right House Tail 1",2000,2172,false);Piece("Right House Tail 2",2000,2172,false);
            var sun=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/ResidentialStreet/StreetSun.png");
            Render("Single Street Sun",sun,new Vector2(12,(532-(109+207)*.5f)*Scale),artwork,-19);
            floor.transform.position=new Vector3((-16+cursor)*.5f,-.5f,0);floor.GetComponent<BoxCollider2D>().size=new Vector2(cursor+16,1);
            for(int i=0;i<climbers.Length;i++)
            {
                var target=platforms.Where(p=>p.kind=="Fence").OrderBy(p=>Mathf.Abs((p.left+p.right)*.5f-(190+i*190))).First();
                climbers[i].transform.position=new Vector3((target.left+target.right)*.5f,1.1f,0);
                climbers[i].GetComponent<BoxCollider2D>().size=new Vector2(.45f,2.2f);
            }
            var ground=Object.FindObjectsByType<EnemyGroundMovement2D>().OrderBy(e=>e.transform.position.x).ToArray();
            for(int i=0;i<ground.Length;i++)
            {
                int section=i/4,index=i%4;float x=section*187.5f+new[]{42f,82f,128f,158f}[index];
                ground[i].transform.position=new Vector3(x,.42f,0);
                var patrol=ground[i].GetComponent<PatrolEnemy2D>();var data=new SerializedObject(patrol);
                float range=index==3?data.FindProperty("patrolDistance").floatValue:6.5f;
                data.FindProperty("useSpawnRelativeRange").boolValue=true;data.FindProperty("patrolDistance").floatValue=range;
                data.FindProperty("leftPoint").vector2Value=new Vector2(x-range/2,.42f);data.FindProperty("rightPoint").vector2Value=new Vector2(x+range/2,.42f);data.ApplyModifiedPropertiesWithoutUndo();
                Record(ground[i].transform);
            }
            int airIndex=0;foreach(var air in Object.FindObjectsByType<AirPatrolEnemy2D>().OrderBy(e=>e.transform.position.x))
            {air.transform.position=new Vector3(135+airIndex*187.5f,airIndex%2==0?3.8f:4.2f,0);Record(air.transform);airIndex++;}
            var checkpoints=Object.FindObjectsByType<Checkpoint2D>().OrderBy(c=>c.transform.position.x).ToArray();
            for(int i=0;i<checkpoints.Length;i++){checkpoints[i].transform.position=new Vector3(180+i*195,.6f,0);Record(checkpoints[i].transform);}
            var items=Object.FindObjectsByType<Collectible2D>().OrderBy(c=>c.transform.position.x).ToArray();int fish=0,milk=0,packet=0;
            foreach(var item in items)
            {
                var data=new SerializedObject(item);var shape=item.GetComponent<BoxCollider2D>();Physics2D.SyncTransforms();
                if(data.FindProperty("energyAmount").floatValue>0)Place(item,45+(packet+++.5f)*66,0);
                else if(data.FindProperty("healingLives").intValue>0)Place(item,20+(milk+++.5f)*710/19,0);
                else
                {
                    float wanted=18+(fish+.5f)*710/24;
                    if(fish++%2==0)
                    {
                        var target=platforms.Where(p=>p.right-p.left>1.1f&&p.left>8&&p.right<738&&p.kind!="Fence").OrderBy(p=>Mathf.Abs((p.left+p.right)*.5f-wanted)).First();
                        Place(item,(target.left+target.right)*.5f,target.top);
                    }
                    else Place(item,wanted,0);
                }
            }
            var flow=Object.FindAnyObjectByType<LevelFlowController>();var definition=new SerializedObject(flow.Definition);
            definition.FindProperty("title").stringValue="Rua Residencial";definition.ApplyModifiedPropertiesWithoutUndo();
            File.WriteAllText("Assets/Settings/ResidentialStreetLayout.json",JsonUtility.ToJson(new Layout{platforms=platforms.ToArray(),segments=segments.ToArray()},true));
            EditorSceneManager.SaveScene(scene);AssetDatabase.Refresh();

            void Piece(string name,int from,int to,bool original)
            {
                float start=cursor,width=(to-from)*Scale;
                Render(name,Sprite("Slice "+from+"-"+to,from,to,0,724,original),new Vector2(cursor+width/2,(532-362)*Scale),artwork,-20);
                Render(name+" Subsoil",Sprite("Soil "+from+"-"+to,from,to,692,724,false),new Vector2(cursor+width/2,-192*Scale-16*Scale),artwork,-20);
                segments.Add(new SegmentRecord{name=name,sourceLeft=from,sourceRight=to,left=start,right=start+width});
                Feature("Fountain",235,387,477);Feature("Bench",410,494,496);
                Feature("Small wall",200,236,454);Feature("Small wall",534,570,454);
                Feature("Mailbox",666,705,449);Feature("Fence",710,731,458);
                Feature("Yellow car hood",730,766,482);Feature("Yellow car roof",764,835,438);Feature("Yellow car trunk",842,879,482);
                Feature("Green bin",926,975,466);Feature("Blue bin",979,1020,469);Feature("Small wall",1047,1158,469);
                Feature("Wooden crate",1187,1247,478);Feature("Fence",1191,1273,456);
                Feature("Red car trunk",1274,1305,478);Feature("Red car roof",1297,1382,431);Feature("Red car hood",1380,1440,480);
                Feature("Fence",1450,1550,457);Feature("Blue car trunk",1616,1648,486);Feature("Blue car roof",1650,1711,453);Feature("Blue car hood",1711,1758,486);
                cursor+=width;
                void Feature(string kind,int left,int right,int top)
                {
                    int a=Math.Max(left,from),b=Math.Min(right,to);if(b-a<8)return;
                    float x0=start+(a-from)*Scale,x1=start+(b-from)*Scale,y=(532-top)*Scale;
                    var obj=new GameObject("Platform Street "+name+" / "+kind+" "+a);obj.transform.SetParent(geometry,false);obj.transform.position=new Vector3((x0+x1)/2,y-.06f,0);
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
        public static void RepairSun()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use isolated batchmode.");
            AssetDatabase.Refresh();Import("Assets/Art/ResidentialStreet/StreetSun.png",100,false);
            var scene=EditorSceneManager.OpenScene(ProjectBuilder.Campaign[1]);
            GameObject.Find("Single Street Sun").GetComponent<SpriteRenderer>().sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/ResidentialStreet/StreetSun.png");
            AssetDatabase.DeleteAsset(Segments+"/Single_Sun.asset");EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        }
        private static void Record(Object obj){if(PrefabUtility.IsPartOfPrefabInstance(obj))PrefabUtility.RecordPrefabInstancePropertyModifications(obj);}
        public static void RepairNames()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use isolated batchmode.");
            var scene=EditorSceneManager.OpenScene(ProjectBuilder.Campaign[1]);Physics2D.SyncTransforms();
            var data=JsonUtility.FromJson<Layout>(File.ReadAllText("Assets/Settings/ResidentialStreetLayout.json"));
            var shapes=Object.FindObjectsByType<BoxCollider2D>();
            foreach(var entry in data.platforms)
            {
                var shape=shapes.Single(c=>c.name==entry.name&&Mathf.Abs(c.bounds.min.x-entry.left)<.002f);
                shape.name=entry.name+" "+Mathf.RoundToInt(entry.sourceLeft);entry.name=shape.name;
            }
            File.WriteAllText("Assets/Settings/ResidentialStreetLayout.json",JsonUtility.ToJson(data,true));EditorSceneManager.SaveScene(scene);AssetDatabase.Refresh();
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
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(original?"Assets/Art/Reference/ResidentialStreetOriginal.png":"Assets/Art/ResidentialStreet/StreetRepeat.png");
            result=UnityEngine.Sprite.Create(texture,new Rect(from,724-bottom,to-from,bottom-top),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);result.name=name;AssetDatabase.CreateAsset(result,path);return result;
        }
        private static void Render(string name,Sprite sprite,Vector2 position,Transform parent,int order)
        {
            var obj=new GameObject(name);obj.transform.SetParent(parent,false);obj.transform.position=position;obj.transform.localScale=Vector3.one*(Scale*100);
            var renderer=obj.AddComponent<SpriteRenderer>();renderer.sprite=sprite;renderer.sharedMaterial=Material();renderer.sortingOrder=order;
        }
    }
}
