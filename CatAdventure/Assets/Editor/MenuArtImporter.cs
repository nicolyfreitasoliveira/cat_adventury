using System;
using UnityEditor;
using UnityEngine;

namespace CatAdventure.EditorTools
{
    public static class MenuArtImporter
    {
        public static void Apply()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use isolated batchmode.");
            foreach(string guid in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Resources/MenuArt"}))
            {
                string path=AssetDatabase.GUIDToAssetPath(guid);var importer=(TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.spritePixelsPerUnit=100;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;
                importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaIsTransparency=true;
                importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=2048;
                importer.spriteBorder=path.EndsWith("Button.png")?new Vector4(12,12,12,12):path.EndsWith("Panel.png")?new Vector4(20,20,20,20):Vector4.zero;
                var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
                settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.SaveAndReimport();
            }
            AssetDatabase.SaveAssets();Debug.Log("MENU_ART_OK: separate native-pixel UI sprites; no scenes or gameplay settings changed.");
        }
    }
}
