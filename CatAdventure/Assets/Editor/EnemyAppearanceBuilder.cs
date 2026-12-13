using System;
using System.Linq;
using CatAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CatAdventure.EditorTools
{
    public static class EnemyAppearanceBuilder
    {
        public static readonly string[] Poses = { "Dog_Idle", "Dog_Walk", "Dog_Defeated", "Pigeon_Fly", "Pigeon_Defeated" };
        public static void Apply()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Run this migration in an isolated batchmode project.");
            foreach (var name in Poses)
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(Path(name));
                importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100; importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed; importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true; importer.isReadable = true;
                importer.npotScale = TextureImporterNPOTScale.None; importer.wrapMode = TextureWrapMode.Clamp;
                var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)SpriteAlignment.Custom; settings.spritePivot = new Vector2(.5f,16f/256);
                settings.spriteMeshType = SpriteMeshType.FullRect; importer.SetTextureSettings(settings); importer.SaveAndReimport();
            }
            int count=0;
            foreach (string path in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Prefabs"}).Select(AssetDatabase.GUIDToAssetPath))
            {
                var prefab = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    if(prefab.GetComponent<EnemyContact2D>()==null) continue;
                    Configure(prefab);
                    PrefabUtility.SaveAsPrefabAsset(prefab,path); count++;
                }
                finally { PrefabUtility.UnloadPrefabContents(prefab); }
            }
            foreach (string scenePath in new[] { SandboxSceneBuilder.ScenePath }.Concat(ProjectBuilder.Campaign))
            {
                var scene = EditorSceneManager.OpenScene(scenePath); bool changed=false;
                foreach (var enemy in UnityEngine.Object.FindObjectsByType<EnemyContact2D>())
                    if(enemy.GetComponent<EnemyAppearance>()==null) { Configure(enemy.gameObject); changed=true; }
                if(changed) EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets(); Debug.Log("ENEMY_APPEARANCE_OK: "+count+" prefabs; five poses; physics unchanged.");
        }
        private static void Configure(GameObject prefab)
        {
                    var rootVisual=prefab.GetComponent<SpriteRenderer>();
                    bool aerial=prefab.GetComponent<AirPatrolEnemy2D>()!=null;
                    var child=prefab.transform.Find("Enemy Visual");
                    if(child==null) { child=new GameObject("Enemy Visual").transform; child.SetParent(prefab.transform,false); }
                    var visual=child.GetComponent<SpriteRenderer>();
                    if(visual==null) visual=child.gameObject.AddComponent<SpriteRenderer>();
                    visual.sharedMaterial=rootVisual.sharedMaterial; visual.sortingOrder=rootVisual.sortingOrder;
                    visual.color=Color.white; rootVisual.enabled=false;
                    visual.sprite=Sprite(aerial?"Pigeon_Fly":"Dog_Idle");
                    var shape=prefab.GetComponent<BoxCollider2D>();
                    float scale=shape.size.y*Mathf.Abs(prefab.transform.localScale.y)/(aerial?1.96f:1.56f);
                    child.localScale=new Vector3(scale/Mathf.Abs(prefab.transform.localScale.x),scale/Mathf.Abs(prefab.transform.localScale.y),1);
                    child.localPosition=new Vector3(shape.offset.x,shape.offset.y-shape.size.y/2,0);
                    var appearance=prefab.GetComponent<EnemyAppearance>();
                    if(appearance==null) appearance=prefab.AddComponent<EnemyAppearance>();
                    var data=new SerializedObject(appearance);
                    data.FindProperty("visual").objectReferenceValue=visual;
                    data.FindProperty("idle").objectReferenceValue=Sprite(aerial?"Pigeon_Fly":"Dog_Idle");
                    data.FindProperty("moving").objectReferenceValue=Sprite(aerial?"Pigeon_Fly":"Dog_Walk");
                    data.FindProperty("defeated").objectReferenceValue=Sprite(aerial?"Pigeon_Defeated":"Dog_Defeated");
                    data.FindProperty("aerial").boolValue=aerial; data.ApplyModifiedPropertiesWithoutUndo();
        }
        public static string Path(string name)=>"Assets/Sprites/Enemies/"+name+".png";
        private static Sprite Sprite(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>(Path(name));
    }
}
