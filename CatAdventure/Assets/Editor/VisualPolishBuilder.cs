using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CatAdventure.EditorTools
{
    public static class VisualPolishBuilder
    {
        [Serializable] public class Slice {public string name,path;public int width;}
        [Serializable] public class Manifest {public Slice[] segments;}
        public static void Apply()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Isolated batchmode only.");
            var checkpoint=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxCheckpoint.prefab");
            checkpoint.GetComponent<SpriteRenderer>().enabled=false;
            PrefabUtility.SavePrefabAsset(checkpoint);
            var scene=EditorSceneManager.OpenScene(ProjectBuilder.Campaign[2]);
            var root=GameObject.Find("Homeward Artwork").transform;
            const string folder="Assets/Settings/HomewardSeamlessSprites";
            Directory.CreateDirectory(folder);AssetDatabase.Refresh();
            var manifest=JsonUtility.FromJson<Manifest>(File.ReadAllText("Assets/Art/HomewardSeamless/Manifest.json"));
            for(int i=0;i<manifest.segments.Length;i++)
            {
                var slice=manifest.segments[i];var importer=(TextureImporter)AssetImporter.GetAtPath(slice.path);
                importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.spritePixelsPerUnit=100;importer.filterMode=FilterMode.Point;
                importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;
                importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=2048;importer.isReadable=true;
                importer.SaveAndReimport();var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(slice.path);
                root.Find(slice.name).GetComponent<SpriteRenderer>().sprite=Make("Segment"+i,0,724);
                var soil=Make("Soil"+i,0,32);
                for(int row=0;row<3;row++)root.Find(slice.name+" Subsoil "+row).GetComponent<SpriteRenderer>().sprite=soil;
                Sprite Make(string name,int bottom,int height)
                {
                    var sprite=Sprite.Create(texture,new Rect(0,bottom,slice.width,height),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
                    sprite.name=name;AssetDatabase.CreateAsset(sprite,folder+"/"+name+".asset");return sprite;
                }
            }
            EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Debug.Log("VISUAL_POLISH_OK: sprite references only; all gameplay objects preserved.");
        }
    }
}
