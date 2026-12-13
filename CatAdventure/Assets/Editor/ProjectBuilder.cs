using System.IO;
using System.Linq;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Levels;
using CatAdventure.Player;
using CatAdventure.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace CatAdventure.EditorTools
{
    public static class ProjectBuilder
    {
        public static readonly string[] Campaign = {
            "Assets/Scenes/Campaign/Level01_Neighborhood.unity",
            "Assets/Scenes/Campaign/Level02_Park.unity",
            "Assets/Scenes/Campaign/Level03_Forest.unity"
        };

        [MenuItem("CatAdventure/Setup/Create missing project content")]
        public static void Generate()
        {
            PlayerSettings.companyName = "Nicoly";
            PlayerSettings.productName = "CatAdventure";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            EditorSettings.serializationMode = SerializationMode.ForceText;
            EditorSettings.defaultBehaviorMode = EditorBehaviorMode.Mode2D;
            ConfigureRenderer();
            if (!File.Exists(SandboxSceneBuilder.ScenePath))
            {
                SandboxSceneBuilder.Generate();
            }
            else EditorSceneManager.OpenScene(SandboxSceneBuilder.ScenePath);
            if (GameObject.Find("Rope (placeholder)") == null) ConfigureSandbox();
            SandboxSceneBuilder.ValidateScene();
            for (int i = 0; i < Campaign.Length; i++)
            {
                if (File.Exists(Campaign[i])) continue;
                EditorSceneManager.OpenScene(SandboxSceneBuilder.ScenePath);
                var flow = Object.FindAnyObjectByType<LevelFlowController>();
                var data = new SerializedObject(flow);
                var sequence = data.FindProperty("levelScenes");
                sequence.arraySize = Campaign.Length;
                for (int j = 0; j < Campaign.Length; j++) sequence.GetArrayElementAtIndex(j).stringValue = Campaign[j];
                data.FindProperty("menuScene").stringValue = MainMenuUI.ScenePath;
                var definition = ScriptableObject.CreateInstance<LevelDefinition>();
                var config = new SerializedObject(definition);
                config.FindProperty("title").stringValue = Path.GetFileNameWithoutExtension(Campaign[i]) + " (provisorio)";
                config.FindProperty("requiredItems").intValue = 0;
                config.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(definition, $"Assets/Settings/Level0{i + 1}.asset");
                data.FindProperty("definition").objectReferenceValue = definition;
                data.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), Campaign[i], true);
            }
            if (!File.Exists(MainMenuUI.ScenePath))
            {
                var menu = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                new GameObject("Cat Adventure Main Menu").AddComponent<MainMenuUI>();
                EditorSceneManager.SaveScene(menu, MainMenuUI.ScenePath);
            }
            EditorBuildSettings.scenes = new[] { MainMenuUI.ScenePath, SandboxSceneBuilder.ScenePath }
                .Concat(Campaign).Select(p => new EditorBuildSettingsScene(p, true)).ToArray();
            EditorSceneManager.OpenScene(MainMenuUI.ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("CAT_ADVENTURE_SETUP_OK: five scenes, independent assets and URP 2D configured.");
        }

        private static void ConfigureRenderer()
        {
            const string path = "Assets/Settings/CatAdventureURP.asset";
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (pipeline == null)
            {
                var renderer = ScriptableObject.CreateInstance<Renderer2DData>();
                AssetDatabase.CreateAsset(renderer, "Assets/Settings/CatAdventureRenderer2D.asset");
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline, path);
            }
            GraphicsSettings.defaultRenderPipeline = pipeline;
            int quality = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }
            QualitySettings.SetQualityLevel(quality, false);
        }

        private static void ConfigureSandbox()
        {
            var player = Object.FindAnyObjectByType<PlayerController2D>();
            ConfigurePlayer(player.gameObject);
            var prefab = PrefabUtility.LoadPrefabContents("Assets/Prefabs/SandboxPlayer.prefab");
            try
            {
                ConfigurePlayer(prefab);
                PrefabUtility.SaveAsPrefabAsset(prefab, "Assets/Prefabs/SandboxPlayer.prefab");
            }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
            var square = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/SandboxSquare.png");
            Object.FindAnyObjectByType<PatrolEnemy2D>().name = "Dog Slow (placeholder)";
            // Fast dog, short-range hedgehog and flying bee: neutral geometric test agents.
            AddEnemy("Dog Fast (placeholder)", new Vector2(23, .6f), 3.5f, 5, false, square);
            AddEnemy("Hedgehog (placeholder)", new Vector2(30, .6f), .7f, 1.2f, false, square);
            AddEnemy("Bee (placeholder)", new Vector2(16, 3.2f), 2, 4, true, square);
            var rope = new GameObject("Rope (placeholder)");
            rope.transform.position = new Vector3(20, 2.5f);
            rope.transform.localScale = new Vector3(.25f, 5, 1);
            rope.AddComponent<SpriteRenderer>().sprite = square;
            rope.GetComponent<SpriteRenderer>().color = new Color(.6f, .4f, .2f);
            rope.AddComponent<BoxCollider2D>().isTrigger = true;
            rope.AddComponent<ClimbArea2D>();
            var audio = Object.FindAnyObjectByType<GameAudio>();
            var data = new SerializedObject(audio);
            var enemies = Object.FindObjectsByType<EnemyContact2D>();
            var array = data.FindProperty("enemies"); array.arraySize = enemies.Length;
            for (int i = 0; i < enemies.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = enemies[i];
            data.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        }

        private static void ConfigurePlayer(GameObject player)
        {
            var input = new SerializedObject(player.GetComponent<CatAdventure.Input.PlayerInputReader>());
            input.FindProperty("actions").objectReferenceValue = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>("Assets/Settings/InputSystem_Actions.inputactions");
            input.ApplyModifiedPropertiesWithoutUndo();
            var visual = player.GetComponentInChildren<SpriteRenderer>();
            visual.name = "Character Visual";
            visual.color = new Color(1, .48f, .12f);
            visual.sortingOrder = 10;
            var data = new SerializedObject(player.GetComponent<PlayerAnimationPresenter>());
            data.FindProperty("visual").objectReferenceValue = visual;
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddEnemy(string name, Vector2 position, float speed, float distance, bool air, Sprite square)
        {
            var enemy = new GameObject(name);
            enemy.transform.position = position;
            enemy.transform.localScale = new Vector3(.8f, air ? .65f : 1.2f, 1);
            enemy.AddComponent<SpriteRenderer>().sprite = square;
            enemy.GetComponent<SpriteRenderer>().color = air ? Color.yellow : new Color(.7f, .4f, .25f);
            enemy.AddComponent<BoxCollider2D>().isTrigger = true;
            enemy.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            enemy.AddComponent<EnemyContact2D>();
            Component movement = air ? (Component)enemy.AddComponent<AirPatrolEnemy2D>() : enemy.AddComponent<PatrolEnemy2D>();
            var data = new SerializedObject(movement);
            data.FindProperty("speed").floatValue = speed;
            data.FindProperty("patrolDistance").floatValue = distance;
            if (!air) data.FindProperty("useSpawnRelativeRange").boolValue = true;
            data.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(enemy, "Assets/Prefabs/" + (air ? "Bee" : speed > 1 ? "DogFast" : "Hedgehog") + ".prefab");
        }
    }
}
