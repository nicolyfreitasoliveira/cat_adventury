using System;
using System.IO;
using CatAdventure.CameraSystem;
using CatAdventure.Input;
using CatAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace CatAdventure.EditorTools
{
    public static class SandboxSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Sandbox/Sandbox.unity";
        private const string SquarePath = "Assets/Sprites/SandboxSquare.png";
        private const string MaterialPath = "Assets/Settings/SandboxPhysics.physicsMaterial2D";
        private const string PrefabPath = "Assets/Prefabs/SandboxPlayer.prefab";

        [MenuItem("CatAdventure/Sandbox/Create or Open")]
        public static void CreateOrOpen()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            Generate();
        }

        // Also callable with -executeMethod CatAdventure.EditorTools.SandboxSceneBuilder.Generate.
        public static void Generate()
        {
            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath);
                SandboxSystemsBuilder.Upgrade();
                ValidateScene();
                return;
            }

            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(
                "Assets/Settings/InputSystem_Actions.inputactions");
            if (actions == null)
                throw new InvalidOperationException("Existing Input System actions were not imported.");
            actions.FindAction("Player/Move", true);
            actions.FindAction("Player/Jump", true);
            actions.FindAction("Player/Sprint", true);

            Sprite square = LoadSquare();
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(MaterialPath);
            if (material == null)
            {
                material = new PhysicsMaterial2D("SandboxPhysics") { friction = 0f, bounciness = 0f };
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var geometry = new GameObject("Test Geometry").transform;
            CreateBlock("Ground Left", new Vector2(0f, -0.5f), new Vector2(18f, 1f), square, geometry);
            CreateBlock("Ground Right", new Vector2(16f, -0.5f), new Vector2(8f, 1f), square, geometry);
            CreateBlock("Platform Low", new Vector2(-1f, 1.2f), new Vector2(2.5f, 0.4f), square, geometry);
            CreateBlock("Platform High", new Vector2(2.5f, 2.8f), new Vector2(2.5f, 0.4f), square, geometry);
            CreateBlock("Climb Exit Platform", new Vector2(8f, 4f), new Vector2(2.7f, 0.4f), square, geometry);

            var climb = CreateVisual("Climb Area - W S", new Vector2(6f, 2.5f),
                new Vector2(1.2f, 6f), square, new Color(0.6f, 0.6f, 0.6f, 0.3f));
            climb.GetComponent<SpriteRenderer>().sortingOrder = -1;
            climb.AddComponent<ClimbArea2D>();
            climb.GetComponent<BoxCollider2D>().isTrigger = true;

            var player = new GameObject("Sandbox Player");
            player.transform.position = new Vector3(-5f, 1f, 0f);
            var visual = CreateVisual("Temporary Rectangle", Vector2.zero,
                new Vector2(0.8f, 1.4f), square, Color.white);
            visual.transform.SetParent(player.transform, false);
            player.AddComponent<PlayerController2D>();
            var capsule = player.GetComponent<CapsuleCollider2D>();
            capsule.size = new Vector2(0.8f, 1.4f);
            capsule.sharedMaterial = material;
            var body = player.GetComponent<Rigidbody2D>();
            body.mass = 1f;
            body.gravityScale = 3f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            SetReference(player.GetComponent<PlayerInputReader>(), "actions", actions);
            if (File.Exists(PrefabPath))
                throw new InvalidOperationException("SandboxPlayer prefab already exists; refusing to overwrite it.");
            PrefabUtility.SaveAsPrefabAssetAndConnect(player, PrefabPath, InteractionMode.AutomatedAction);

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = player.transform.position + new Vector3(0f, 1.5f, -10f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.12f, 0.12f, 0.12f);
            cameraObject.AddComponent<AudioListener>();
            SetReference(cameraObject.AddComponent<CameraFollow2D>(), "target", player.transform);

            // The default Sprite material is unlit: no lighting or art assets are required.
            EditorSceneManager.SaveScene(scene, ScenePath);
            SandboxSystemsBuilder.Upgrade();
            AssetDatabase.SaveAssets();
            ValidateScene();
            Debug.Log("Sandbox generated and saved at " + ScenePath);
        }

        private static GameObject CreateVisual(string name, Vector2 position, Vector2 size,
            Sprite sprite, Color color)
        {
            var item = new GameObject(name);
            item.transform.position = position;
            item.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = item.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            return item;
        }

        private static void CreateBlock(string name, Vector2 position, Vector2 size,
            Sprite square, Transform parent)
        {
            var block = CreateVisual(name, position, size, square, new Color(0.4f, 0.4f, 0.4f));
            block.transform.SetParent(parent, true);
            block.AddComponent<BoxCollider2D>();
        }

        private static Sprite LoadSquare()
        {
            if (!File.Exists(SquarePath))
            {
                var texture = new Texture2D(16, 16, TextureFormat.RGBA32, false);
                var pixels = new Color[256];
                Array.Fill(pixels, Color.white);
                texture.SetPixels(pixels);
                texture.Apply();
                File.WriteAllBytes(SquarePath, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(SquarePath);
            }
            var importer = (TextureImporter)AssetImporter.GetAtPath(SquarePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(SquarePath);
        }

        private static void SetReference(UnityEngine.Object component, string property, UnityEngine.Object value)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty(property).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void ValidateScene()
        {
            var player = UnityEngine.Object.FindAnyObjectByType<PlayerController2D>();
            var camera = UnityEngine.Object.FindAnyObjectByType<CameraFollow2D>();
            var climb = UnityEngine.Object.FindAnyObjectByType<ClimbArea2D>();
            if (player == null || camera == null || climb == null || !climb.GetComponent<BoxCollider2D>().isTrigger)
                throw new InvalidOperationException("Sandbox is missing required objects or climb trigger.");
            if ((player.GetComponent<Rigidbody2D>().constraints & RigidbodyConstraints2D.FreezeRotation) == 0)
                throw new InvalidOperationException("Player rotation is not frozen.");
            if (new SerializedObject(player.GetComponent<PlayerInputReader>()).FindProperty("actions").objectReferenceValue == null)
                throw new InvalidOperationException("Input asset is not assigned.");
            if (new SerializedObject(camera).FindProperty("target").objectReferenceValue != player.transform)
                throw new InvalidOperationException("Camera target is not assigned.");
            Debug.Log("Sandbox serialized configuration validated (not a gameplay test).");
        }
    }
}
