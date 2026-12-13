using System.IO;
using System.Linq;
using CatAdventure.CameraSystem;
using CatAdventure.Collectibles;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Levels;
using CatAdventure.Player;
using CatAdventure.UI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CatAdventure.EditorTools
{
    public static class SandboxSystemsBuilder
    {
        // Augment the existing scene once, preserving its geometry and all existing GUIDs.
        public static void Upgrade()
        {
            if (Object.FindAnyObjectByType<LevelFlowController>() != null)
            {
                SandboxCombatBuilder.Upgrade();
                return;
            }
            var player = Object.FindAnyObjectByType<PlayerController2D>();
            var follow = Object.FindAnyObjectByType<CameraFollow2D>();
            var square = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/SandboxSquare.png");
            var playerAnimator = Controller("Assets/Animations/SandboxPlayer.controller", true);
            var enemyAnimator = Controller("Assets/Animations/SandboxEnemy.controller", false);

            // Update the reusable player prefab in place; its .meta and GUID remain unchanged.
            const string playerPath = "Assets/Prefabs/SandboxPlayer.prefab";
            var contents = PrefabUtility.LoadPrefabContents(playerPath);
            try
            {
                Ref(contents.GetComponent<CatAdventure.Input.PlayerInputReader>(), "actions",
                    AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>("Assets/Settings/InputSystem_Actions.inputactions"));
                if (contents.GetComponent<PlayerLifeController>() == null) contents.AddComponent<PlayerLifeController>();
                var presenter = contents.GetComponent<PlayerAnimationPresenter>();
                if (presenter == null) presenter = contents.AddComponent<PlayerAnimationPresenter>();
                var animator = contents.GetComponent<Animator>();
                if (animator == null) animator = contents.AddComponent<Animator>();
                animator.runtimeAnimatorController = playerAnimator;
                Ref(presenter, "animator", animator);
                PrefabUtility.SaveAsPrefabAsset(contents, playerPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(contents); }
            Ref(player.GetComponent<CatAdventure.Input.PlayerInputReader>(), "actions",
                AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>("Assets/Settings/InputSystem_Actions.inputactions"));
            // The scene instance receives new components after the prefab asset is imported.
            var life = player.GetComponent<PlayerLifeController>();
            if (life == null) life = player.gameObject.AddComponent<PlayerLifeController>();
            var sceneAnimator = player.GetComponent<Animator>();
            if (sceneAnimator == null) sceneAnimator = player.gameObject.AddComponent<Animator>();
            sceneAnimator.runtimeAnimatorController = playerAnimator;
            var scenePresenter = player.GetComponent<PlayerAnimationPresenter>();
            if (scenePresenter == null) scenePresenter = player.gameObject.AddComponent<PlayerAnimationPresenter>();
            Ref(scenePresenter, "animator", sceneAnimator);

            var root = new GameObject("Sandbox Systems");
            var spawn = new GameObject("Initial Spawn");
            spawn.transform.SetParent(root.transform);
            spawn.transform.position = player.transform.position;
            var flow = root.AddComponent<LevelFlowController>();
            Ref(flow, "player", life);
            Ref(flow, "initialSpawn", spawn.transform);
            Ref(flow, "followCamera", follow);

            var hazard = Box("Damage obstacle", new Vector2(3.7f, 0.25f), new Vector2(1f, 0.5f), square, root.transform);
            hazard.AddComponent<DamageSource2D>();
            SavePrefab(hazard, "SandboxHazard");
            var fall = Box("Fall damage zone", new Vector2(4f, -4f), new Vector2(55f, 1f), square, root.transform);
            fall.AddComponent<DamageSource2D>();
            var checkpoint = Box("Checkpoint", new Vector2(7.5f, 0.6f), new Vector2(0.35f, 1.2f), square, root.transform);
            checkpoint.AddComponent<Checkpoint2D>();
            SavePrefab(checkpoint, "SandboxCheckpoint");
            var collectibles = new Collectible2D[5];
            Vector2[] positions = { new Vector2(-2f, 0.9f), new Vector2(-1f, 2.1f), new Vector2(2.5f, 3.7f), new Vector2(8f, 5f), new Vector2(16f, 2f) };
            for (int i = 0; i < collectibles.Length; i++)
            {
                var item = Box("Collectible " + (i + 1), positions[i], new Vector2(0.35f, 0.35f), square, root.transform);
                item.transform.rotation = Quaternion.Euler(0, 0, 45);
                collectibles[i] = item.AddComponent<Collectible2D>();
                if (i == 0) SavePrefab(item, "SandboxCollectible");
            }
            var enemy = Box("Patrol Enemy", new Vector2(14f, 0.6f), new Vector2(0.8f, 1.2f), square, root.transform);
            var body = enemy.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            enemy.AddComponent<DamageSource2D>();
            var patrol = enemy.AddComponent<PatrolEnemy2D>();
            var animatorEnemy = enemy.AddComponent<Animator>();
            animatorEnemy.runtimeAnimatorController = enemyAnimator;
            Ref(patrol, "animator", animatorEnemy);
            SavePrefab(enemy, "SandboxEnemy");
            var exit = Box("Level Exit", new Vector2(19f, 1f), new Vector2(0.7f, 2f), square, root.transform);
            Ref(exit.AddComponent<LevelExit2D>(), "flow", flow);

            var audio = root.AddComponent<GameAudio>();
            var music = root.AddComponent<AudioSource>();
            var effects = root.AddComponent<AudioSource>();
            music.playOnAwake = effects.playOnAwake = false;
            Ref(audio, "musicSource", music);
            Ref(audio, "effectsSource", effects);
            Ref(audio, "player", player);
            Ref(audio, "life", life);
            var audioData = new SerializedObject(audio);
            var items = audioData.FindProperty("collectibles");
            items.arraySize = collectibles.Length;
            for (int i = 0; i < collectibles.Length; i++) items.GetArrayElementAtIndex(i).objectReferenceValue = collectibles[i];
            audioData.ApplyModifiedPropertiesWithoutUndo();
            Ref(audio, "jump", Tone("Jump", 660, 0.10f));
            Ref(audio, "damage", Tone("Damage", 180, 0.12f));
            Ref(audio, "collect", Tone("Collect", 990, 0.12f));
            Ref(audio, "death", Tone("Death", 110, 0.20f));
            var ui = root.AddComponent<SessionUI>();
            Ref(ui, "flow", flow);
            Ref(ui, "audioService", audio);
            // Sandbox is the runnable entry point. Preserve other existing build entries.
            var scenes = EditorBuildSettings.scenes.Where(s => s.path != SandboxSceneBuilder.ScenePath).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(SandboxSceneBuilder.ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            SandboxCombatBuilder.Upgrade();
            Debug.Log("Sandbox systems generated: life, checkpoints, items, patrol, exit, audio, UI and build entry.");
        }

        private static GameObject Box(string name, Vector2 position, Vector2 size, Sprite sprite, Transform parent)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent);
            item.transform.position = position;
            item.transform.localScale = new Vector3(size.x, size.y, 1);
            var visual = item.AddComponent<SpriteRenderer>();
            visual.sprite = sprite;
            visual.color = new Color(0.7f, 0.7f, 0.7f);
            item.AddComponent<BoxCollider2D>().isTrigger = true;
            return item;
        }
        private static void SavePrefab(GameObject item, string name)
        {
            string path = "Assets/Prefabs/" + name + ".prefab";
            if (!File.Exists(path)) PrefabUtility.SaveAsPrefabAssetAndConnect(item, path, InteractionMode.AutomatedAction);
        }
        private static AnimatorController Controller(string path, bool player)
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller != null) return controller;
            controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.layers[0].stateMachine.AddState("Placeholder");
            if (player)
            {
                controller.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
                foreach (string name in new[] { "Grounded", "Running", "Climbing", "Hurt" }) controller.AddParameter(name, AnimatorControllerParameterType.Bool);
                foreach (string name in new[] { "Jump", "Damage", "Death" }) controller.AddParameter(name, AnimatorControllerParameterType.Trigger);
            }
            return controller;
        }
        private static AudioClip Tone(string name, float frequency, float duration)
        {
            string path = "Assets/Audio/SFX/Sandbox" + name + ".wav";
            if (!File.Exists(path))
            {
                const int rate = 22050;
                int count = Mathf.CeilToInt(rate * duration);
                using (var writer = new BinaryWriter(File.Create(path)))
                {
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + count * 2);
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16);
                    writer.Write((short)1); writer.Write((short)1); writer.Write(rate); writer.Write(rate * 2);
                    writer.Write((short)2); writer.Write((short)16);
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(count * 2);
                    for (int i = 0; i < count; i++)
                    {
                        float envelope = Mathf.Min(1f, i / (rate * 0.005f)) * (1f - (float)i / count);
                        writer.Write((short)(Mathf.Sin(2f * Mathf.PI * frequency * i / rate) * envelope * 6000));
                    }
                }
                AssetDatabase.ImportAsset(path);
            }
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
        private static void Ref(Object component, string property, Object value)
        {
            var data = new SerializedObject(component);
            data.FindProperty(property).objectReferenceValue = value;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
