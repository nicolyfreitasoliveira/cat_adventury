using System;
using System.Linq;
using CatAdventure.Collectibles;
using CatAdventure.Core;
using CatAdventure.Levels;
using CatAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CatAdventure.EditorTools
{
    public static class CollectibleEnergyBuilder
    {
        public const string SachetPath="Assets/Prefabs/SachetCollectible.prefab";
        public static void Apply()
        {
            if(!Application.isBatchMode) throw new InvalidOperationException("Use an isolated batchmode project.");
            foreach(string name in new[]{"Fish","Milk","Sachet"})
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath(SpritePath(name));
                importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.spritePixelsPerUnit=name=="Fish"?134:name=="Milk"?510:360;
                importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.isReadable=true;
                importer.npotScale=TextureImporterNPOTScale.None;importer.wrapMode=TextureWrapMode.Clamp;
                var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
                settings.spriteAlignment=(int)SpriteAlignment.Center;settings.spritePivot=Vector2.one*.5f;
                settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.SaveAndReimport();
            }
            var player=PrefabUtility.LoadPrefabContents("Assets/Prefabs/SandboxPlayer.prefab");
            try
            {
                if(player.GetComponent<PlayerEnergy>()==null) player.AddComponent<PlayerEnergy>();
                PrefabUtility.SaveAsPrefabAsset(player,"Assets/Prefabs/SandboxPlayer.prefab");
            }
            finally { PrefabUtility.UnloadPrefabContents(player); }
            foreach(string name in new[]{"SandboxCollectible","SandboxHealingCollectible"})
            {
                string path="Assets/Prefabs/"+name+".prefab";var prefab=PrefabUtility.LoadPrefabContents(path);
                try { Configure(prefab);PrefabUtility.SaveAsPrefabAsset(prefab,path); }
                finally { PrefabUtility.UnloadPrefabContents(prefab); }
            }
            var sachet=new GameObject("SachetCollectible",typeof(SpriteRenderer),typeof(BoxCollider2D),typeof(Collectible2D));
            try
            {
                var data=new SerializedObject(sachet.GetComponent<Collectible2D>());
                data.FindProperty("points").intValue=0;data.FindProperty("itemCount").intValue=0;
                data.FindProperty("energyAmount").floatValue=50;data.ApplyModifiedPropertiesWithoutUndo();
                sachet.GetComponent<SpriteRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxCollectible.prefab").GetComponent<SpriteRenderer>().sharedMaterial;
                Configure(sachet);PrefabUtility.SaveAsPrefabAsset(sachet,SachetPath);
            }
            finally { Object.DestroyImmediate(sachet); }
            foreach(string path in new[]{SandboxSceneBuilder.ScenePath}.Concat(ProjectBuilder.Campaign))
            {
                var scene=EditorSceneManager.OpenScene(path);
                foreach(var item in Object.FindObjectsByType<Collectible2D>()) Configure(item.gameObject);
                ClearFishOverlaps();
                AddSachets(path==SandboxSceneBuilder.ScenePath?2:10);
                var audio=Object.FindAnyObjectByType<GameAudio>();
                if(audio!=null)
                {
                    var data=new SerializedObject(audio);var items=Object.FindObjectsByType<Collectible2D>();
                    var array=data.FindProperty("collectibles");array.arraySize=items.Length;
                    for(int i=0;i<items.Length;i++)array.GetArrayElementAtIndex(i).objectReferenceValue=items[i];
                    data.ApplyModifiedPropertiesWithoutUndo();
                }
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();Debug.Log("ENERGY_ITEMS_OK: sprites, energy, 10 sachets per campaign and 2 in Sandbox.");
        }
        public static string SpritePath(string name)=>"Assets/Sprites/Collectibles/"+name+".png";
        private static void ClearFishOverlaps()
        {
            var terrain=Object.FindObjectsByType<Collider2D>().Where(c=>!c.isTrigger&&c.attachedRigidbody==null).ToArray();
            foreach(var item in Object.FindObjectsByType<Collectible2D>())
            {
                var data=new SerializedObject(item);
                if(data.FindProperty("healingLives").intValue>0||data.FindProperty("energyAmount").floatValue>0)continue;
                var shape=item.GetComponent<BoxCollider2D>();
                for(int pass=0;pass<8;pass++)
                {
                    Physics2D.SyncTransforms();
                    var overlaps=terrain.Where(c=>shape.Distance(c).isValid&&shape.Distance(c).distance<-.005f).ToArray();
                    if(overlaps.Length==0)break;
                    var position=item.transform.position;
                    position.y=overlaps.Max(c=>c.bounds.max.y)+shape.bounds.extents.y+.1f;
                    item.transform.position=position;
                    if(PrefabUtility.IsPartOfPrefabInstance(item))PrefabUtility.RecordPrefabInstancePropertyModifications(item.transform);
                    if(pass==7)throw new InvalidOperationException("Could not clear terrain for "+item.name);
                }
            }
        }
        private static void Configure(GameObject item)
        {
            var data=new SerializedObject(item.GetComponent<Collectible2D>());
            bool energy=data.FindProperty("energyAmount").floatValue>0;
            bool heal=data.FindProperty("healingLives").intValue>0;
            string name=energy?"Sachet":heal?"Milk":"Fish";
            var visual=item.GetComponent<SpriteRenderer>();
            foreach(var child in item.GetComponentsInChildren<SpriteRenderer>())if(child!=visual)child.enabled=false;
            visual.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath(name));visual.color=Color.white;
            item.transform.localRotation=Quaternion.identity;
            var shape=item.GetComponent<BoxCollider2D>();shape.isTrigger=true;
            shape.size=new Vector2(visual.sprite.bounds.size.x*(heal?.9f:1f),visual.sprite.bounds.size.y);shape.offset=visual.sprite.bounds.center;
            if(PrefabUtility.IsPartOfPrefabInstance(item))
                foreach(var obj in new Object[]{item.transform,visual,shape})PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
        }
        private static void AddSachets(int count)
        {
            var group=GameObject.Find("Energy Pickups");
            var parent=group!=null?group.transform:new GameObject("Energy Pickups").transform;
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(SachetPath);
            var spawn=Object.FindAnyObjectByType<PlayerController2D>().transform.position;
            var exit=Object.FindAnyObjectByType<LevelExit2D>().transform.position;
            var terrain=Object.FindObjectsByType<Collider2D>().Where(c=>!c.isTrigger&&c.attachedRigidbody==null).ToArray();
            var pickups=Object.FindObjectsByType<Collectible2D>().Where(c=>new SerializedObject(c).FindProperty("energyAmount").floatValue<=0).Select(c=>c.transform.position).ToList();
            var floor=GameObject.Find("Park path floor")??GameObject.Find("Provisional floor");
            Physics2D.SyncTransforms();
            for(int i=1;i<=count;i++)
            {
                string itemName="Energy sache "+i.ToString("00");
                var previous=parent.Find(itemName);
                var item=previous!=null?previous.gameObject:(GameObject)PrefabUtility.InstantiatePrefab(prefab);item.name=itemName;
                item.transform.SetParent(parent,false);
                var shape=item.GetComponent<BoxCollider2D>();
                float desired=Mathf.Lerp(spawn.x,exit.x,i/(float)(count+1));Vector2 position=default;bool found=false;
                for(int step=0;step<97&&!found;step++)
                {
                    float x=desired+(step%2==0?1:-1)*((step+1)/2)*.5f;
                    if(x<spawn.x+1||x>exit.x-1)continue;
                    var ground=floor==null?terrain.Where(c=>c.bounds.min.x<x&&c.bounds.max.x>x&&c.bounds.max.y<spawn.y).OrderBy(c=>c.bounds.max.y).FirstOrDefault():floor.GetComponent<Collider2D>();
                    if(ground==null)continue;
                    float halfHeight=prefab.GetComponent<BoxCollider2D>().size.y*Mathf.Abs(prefab.transform.localScale.y)*.5f;
                    position=new Vector2(x,ground.bounds.max.y+halfHeight+.05f);
                    item.transform.position=position;Physics2D.SyncTransforms();
                    var bounds=shape.bounds;bounds.Expand(new Vector3(.2f,.02f,0));
                    bool blocked=terrain.Any(c=>c!=ground&&(shape.Distance(c).isValid&&shape.Distance(c).distance<.05f||OverlapsXY(bounds,c.bounds)||EnemyGroundMovement2D.IsOneWayTerrain(c)&&c.bounds.max.y<ground.bounds.max.y+2.5f&&c.bounds.min.x<bounds.max.x&&c.bounds.max.x>bounds.min.x));
                    bool nearby=pickups.Any(p=>Vector2.Distance(p,position)<1.2f);
                    bool danger=Object.FindObjectsByType<EnemyContact2D>().Any(e=>OverlapsXY(e.GetComponent<Collider2D>().bounds,bounds))||Object.FindObjectsByType<CatAdventure.Health.DamageSource2D>().Any(d=>d.GetComponent<Collider2D>()!=null&&OverlapsXY(d.GetComponent<Collider2D>().bounds,bounds));
                    found=!blocked&&!nearby&&!danger;
                }
                if(!found)throw new InvalidOperationException("No accessible ground for sachet "+i);
                item.transform.SetParent(parent,false);item.transform.position=position;
                PrefabUtility.RecordPrefabInstancePropertyModifications(item.transform);pickups.Add(position);
            }
        }
        private static bool OverlapsXY(Bounds a,Bounds b)=>a.min.x<b.max.x&&a.max.x>b.min.x&&a.min.y<b.max.y&&a.max.y>b.min.y;
    }
}
