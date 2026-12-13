using System;
using System.IO;
using System.Linq;
using CatAdventure.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CatAdventure.EditorTools
{
    public static class CatAppearanceBuilder
    {
        public static readonly string[] Poses = { "Idle", "Walk", "Run", "Jump", "Land", "Fall", "Hurt", "Die" };
        public const string DefinitionPath = "Assets/Settings/OrangeCat.asset";
        private const string ControllerPath = "Assets/Animations/SandboxPlayer.controller";
        [MenuItem("CatAdventure/Player/Apply orange cat poses")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory("Assets/Animations/OrangeCat");
            AssetDatabase.Refresh();
            NormalizePoseScale();
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            BuildController(controller);
            var definition = AssetDatabase.LoadAssetAtPath<CharacterDefinition>(DefinitionPath);
            if (definition == null)
            {
                definition = ScriptableObject.CreateInstance<CharacterDefinition>();
                AssetDatabase.CreateAsset(definition, DefinitionPath);
            }
            var config = new SerializedObject(definition);
            config.FindProperty("displayName").stringValue = "Gatinho";
            config.FindProperty("controller").objectReferenceValue = controller;
            config.FindProperty("idle").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath("Idle"));
            config.FindProperty("visualScale").vector3Value = Vector3.one;
            config.FindProperty("feetOffset").vector3Value = new Vector3(0, -.7f, 0);
            config.ApplyModifiedPropertiesWithoutUndo();
            var prefab = PrefabUtility.LoadPrefabContents("Assets/Prefabs/SandboxPlayer.prefab");
            try { ConfigurePlayer(prefab, definition); PrefabUtility.SaveAsPrefabAsset(prefab, "Assets/Prefabs/SandboxPlayer.prefab"); }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
            foreach (string path in new[] { SandboxSceneBuilder.ScenePath }.Concat(ProjectBuilder.Campaign))
            {
                var scene = EditorSceneManager.OpenScene(path);
                ConfigurePlayer(UnityEngine.Object.FindAnyObjectByType<PlayerController2D>().gameObject, definition);
                EditorSceneManager.SaveScene(scene);
            }
            // Level definitions deliberately retain their gameplay configuration.
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ProjectBuilder.Campaign[0]);
            Debug.Log("CAT_APPEARANCE_OK: eight poses, nine states, normalized pose PPU, scale 1; collider and movement unchanged.");
        }
        // The sheet uses different drawing scales. Correct import density uniformly;
        // do not resize PNG pixels or animate a transform to compensate.
        public static float PosePixelsPerUnit(string pose) => pose switch
        {
            "Run" => 92f,
            "Jump" => 80f,
            "Fall" => 80f,
            "Land" => 86f,
            "Hurt" => 86f,
            _ => 100f
        };
        public static void NormalizePoseScale()
        {
            foreach (string pose in Poses)
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(SpritePath(pose));
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = PosePixelsPerUnit(pose);
                var textureSettings = new TextureImporterSettings();
                importer.ReadTextureSettings(textureSettings);
                textureSettings.spriteAlignment = (int)SpriteAlignment.Custom;
                textureSettings.spritePivot = new Vector2(.5f, 16f / 256);
                textureSettings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(textureSettings);
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.isReadable = true;
                importer.SaveAndReimport();
            }
            AssetDatabase.SaveAssets();
            Debug.Log("CAT_POSE_SCALE_OK: Idle/Walk/Die 100; Run 92; Jump/Fall 80; Land/Hurt 86 PPU. PNGs and transforms unchanged.");
        }
        public static string SpritePath(string pose) => "Assets/Sprites/OrangeCat/Cat_" + pose + ".png";

        private static void ConfigurePlayer(GameObject player, CharacterDefinition definition)
        {
            var appearance = player.GetComponent<CharacterAppearance>();
            if (appearance == null) appearance = player.AddComponent<CharacterAppearance>();
            var data = new SerializedObject(appearance);
            data.FindProperty("definition").objectReferenceValue = definition;
            data.ApplyModifiedPropertiesWithoutUndo();
            appearance.Apply(definition);
            var visual = player.transform.Find("Character Visual").GetComponent<SpriteRenderer>();
            visual.color = Color.white;
            player.GetComponent<Animator>().applyRootMotion = false;
            player.GetComponent<Animator>().updateMode = AnimatorUpdateMode.UnscaledTime;
            player.GetComponent<Animator>().cullingMode = AnimatorCullingMode.AlwaysAnimate;
            var presenter = new SerializedObject(player.GetComponent<PlayerAnimationPresenter>());
            presenter.FindProperty("visual").objectReferenceValue = visual;
            presenter.FindProperty("animator").objectReferenceValue = player.GetComponent<Animator>();
            presenter.ApplyModifiedPropertiesWithoutUndo();
            if (PrefabUtility.IsPartOfPrefabInstance(player))
            {
                foreach (var item in new UnityEngine.Object[] { visual, visual.transform, appearance, player.GetComponent<Animator>(), player.GetComponent<PlayerAnimationPresenter>() })
                    PrefabUtility.RecordPrefabInstancePropertyModifications(item);
            }
        }

        private static void BuildController(AnimatorController controller)
        {
            var machine = controller.layers[0].stateMachine;
            foreach (var transition in machine.anyStateTransitions.ToArray()) machine.RemoveAnyStateTransition(transition);
            foreach (var state in machine.states.ToArray()) machine.RemoveState(state.state);
            foreach (string name in new[] { "Dead", "Landing" })
                if (!controller.parameters.Any(p => p.name == name)) controller.AddParameter(name, AnimatorControllerParameterType.Bool);
            foreach (string pose in Poses)
            {
                string path = "Assets/Animations/OrangeCat/" + pose + ".anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, path); }
                clip.frameRate = 12;
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath(pose));
                AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("Character Visual", typeof(SpriteRenderer), "m_Sprite"),
                    new[] { new ObjectReferenceKeyframe { time = 0, value = sprite }, new ObjectReferenceKeyframe { time = 1f / 12, value = sprite } });
                var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = true; AnimationUtility.SetAnimationClipSettings(clip, settings);
                var state = machine.AddState(pose); state.motion = clip; state.writeDefaultValues = false;
                if (pose == "Idle") machine.defaultState = state;
            }
            var climb = machine.AddState("Climb"); climb.motion = machine.states.Single(s => s.state.name == "Idle").state.motion; climb.writeDefaultValues = false;
            Add("Die", ("Dead", true));
            Add("Hurt", ("Dead", false), ("Hurt", true));
            Add("Climb", ("Dead", false), ("Hurt", false), ("Climbing", true));
            Add("Land", ("Dead", false), ("Hurt", false), ("Climbing", false), ("Grounded", true), ("Landing", true));
            var jump = Add("Jump", ("Dead", false), ("Hurt", false), ("Climbing", false), ("Grounded", false));
            jump.AddCondition(AnimatorConditionMode.Greater, -.1f, "VerticalSpeed");
            var fall = Add("Fall", ("Dead", false), ("Hurt", false), ("Climbing", false), ("Grounded", false));
            fall.AddCondition(AnimatorConditionMode.Less, -.1f, "VerticalSpeed");
            var run = Add("Run", ("Dead", false), ("Hurt", false), ("Climbing", false), ("Grounded", true), ("Landing", false), ("Running", true));
            run.AddCondition(AnimatorConditionMode.Greater, .1f, "Speed");
            var walk = Add("Walk", ("Dead", false), ("Hurt", false), ("Climbing", false), ("Grounded", true), ("Landing", false), ("Running", false));
            walk.AddCondition(AnimatorConditionMode.Greater, .1f, "Speed");
            var idle = Add("Idle", ("Dead", false), ("Hurt", false), ("Climbing", false), ("Grounded", true), ("Landing", false));
            idle.AddCondition(AnimatorConditionMode.Less, .1f, "Speed");
            EditorUtility.SetDirty(controller);

            AnimatorStateTransition Add(string state, params (string name, bool value)[] conditions)
            {
                var target = machine.states.Single(s => s.state.name == state).state;
                var transition = machine.AddAnyStateTransition(target);
                transition.duration = 0; transition.hasExitTime = false; transition.canTransitionToSelf = false;
                foreach (var condition in conditions) transition.AddCondition(condition.value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, condition.name);
                return transition;
            }
        }
    }
}
