using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CatAdventure.CameraSystem;
using CatAdventure.Collectibles;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Levels;
using CatAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace CatAdventure.EditorTools
{
    // Scene composition only. Movement, damage, rewards and progression are unchanged.
    public static class CampaignExpansionBuilder
    {
        public const float PixelScale = .018f;
        public const int MiddleRepeats = 45;
        public const float ParkWidth = (700 + MiddleRepeats * 880 + 592) * PixelScale;
        public const float ParkExit = (700 + MiddleRepeats * 880 + 470) * PixelScale;
        private const string ArtPath = "Assets/Art/Park/ParkClean.png";
        private const string SegmentFolder = "Assets/Settings/ParkSegments";
        private static Transform route, geometry;
        private static Sprite square;
        private static readonly List<BoxCollider2D> surfaces = new List<BoxCollider2D>();

        [MenuItem("CatAdventure/Campaign/Apply expanded routes and park")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            square = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/SandboxSquare.png");
            var textureImporter = (TextureImporter)AssetImporter.GetAtPath(ArtPath);
            textureImporter.textureType = TextureImporterType.Sprite;
            textureImporter.spriteImportMode = SpriteImportMode.Single;
            textureImporter.spritePixelsPerUnit = 100;
            textureImporter.filterMode = FilterMode.Point;
            textureImporter.textureCompression = TextureImporterCompression.Uncompressed;
            textureImporter.mipmapEnabled = false;
            textureImporter.npotScale = TextureImporterNPOTScale.None;
            textureImporter.wrapMode = TextureWrapMode.Clamp;
            textureImporter.maxTextureSize = 4096;
            textureImporter.SaveAndReimport();
            Directory.CreateDirectory(SegmentFolder);
            AssetDatabase.Refresh();
            for (int phase = 0; phase < 3; phase++)
            {
                Scene scene = EditorSceneManager.OpenScene(ProjectBuilder.Campaign[phase]);
                Compose(phase);
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ProjectBuilder.Campaign[0]);
            Debug.Log("CAT_EXPANSION_OK: saved three expanded scenes; Sandbox and runtime systems preserved.");
        }

        private static void Compose(int phase)
        {
            var player = Object.FindAnyObjectByType<PlayerController2D>();
            var follow = Object.FindAnyObjectByType<CameraFollow2D>();
            var flow = Object.FindAnyObjectByType<LevelFlowController>();
            var flowData = new SerializedObject(flow);
            var spawn = (Transform)flowData.FindProperty("initialSpawn").objectReferenceValue;
            // Preserve the existing player, camera, session UI, audio and flow object.
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                if (root != player.gameObject && root != follow.gameObject && root != flow.gameObject)
                    Object.DestroyImmediate(root);
            foreach (Transform child in flow.transform.Cast<Transform>().ToArray())
                if (child != spawn) Object.DestroyImmediate(child.gameObject);
            route = new GameObject("Expanded Route").transform;
            geometry = Child("Geometry", route);
            surfaces.Clear();
            float exit = phase == 0 ? ParkExit : phase == 1 ? 750 : 790;
            if (phase == 0) Park();
            else ProvisionalTerrain(phase, exit);
            Vector3 start = phase == 0 ? new Vector3(220 * PixelScale, (568 - 238) * PixelScale + .72f) : new Vector3(0, .72f);
            spawn.position = player.transform.position = start;
            var bounds = phase == 0 ? new Rect(.005f, -156 * PixelScale + .005f, ParkWidth - .01f, 724 * PixelScale - .01f)
                : new Rect(-12, -6, exit + 26, 20);
            flowData.FindProperty("cameraBounds").rectValue = bounds;
            flowData.ApplyModifiedPropertiesWithoutUndo();
            follow.GetComponent<Camera>().orthographicSize = 6.5f;
            var cameraData = new SerializedObject(follow);
            cameraData.FindProperty("offset").vector3Value = new Vector3(2, 4.2f, -10);
            cameraData.FindProperty("smoothTime").floatValue = .18f;
            cameraData.ApplyModifiedPropertiesWithoutUndo();
            follow.ConfigureBounds(bounds);
            var definition = new SerializedObject(flow.Definition);
            definition.FindProperty("title").stringValue = phase == 0 ? "Parque" : $"Fase {phase + 1} (provisoria)";
            definition.ApplyModifiedPropertiesWithoutUndo();

            // Four encounter sections, three checkpoints and frequent recovery.
            var pickups = Child("Pickups", route);
            var enemies = Child("Enemies", route);
            var checkpoints = Child("Checkpoints", route);
            float length = exit - start.x;
            for (int section = 0; section < 4; section++)
            {
                float left = start.x + length * section / 4;
                float span = length / 4;
                for (int i = 0; i < 6; i++)
                {
                    float x = left + span * (i + 1) / 7;
                    var item = Instance("SandboxCollectible", $"Score {section + 1}.{i + 1}", pickups, new Vector2(x, Surface(x) + .9f));
                    // Same existing geometric appearance and ten-point reward.
                    Set(item.GetComponent<Collectible2D>(), "points", 10);
                }
                for (int i = 0; i < (phase == 0 ? 3 : 4); i++)
                {
                    float x = left + span * (phase == 0 ? .20f + .3f * i : .24f + .24f * i);
                    if (phase > 0) x = GroundRecoveryX(x);
                    Instance("SandboxHealingCollectible", $"Recovery {section + 1}.{i + 1}", pickups, new Vector2(x, Surface(x) + .4f));
                }
                if (section > 0)
                {
                    float x = left;
                    Instance("SandboxCheckpoint", $"Checkpoint {section}", checkpoints, new Vector2(x, Surface(x) + .6f));
                    float recoveryX = phase == 0 ? x + 4 : GroundRecoveryX(x + 4);
                    Instance("SandboxHealingCollectible", $"Checkpoint recovery {section}", pickups, new Vector2(recoveryX, Surface(recoveryX) + .4f));
                }
                for (int i = 0; i < 2 + phase; i++)
                {
                    float x = left + span * (.32f + .13f * i);
                    string prefab = phase == 0 || i % 2 == 0 ? "SandboxEnemy" : "DogFast";
                    var enemy = Instance(prefab, $"Ground patrol {section + 1}.{i + 1}", enemies, new Vector2(x, Surface(x) + .6f));
                    var patrol = enemy.GetComponent<PatrolEnemy2D>();
                    Set(patrol, "useSpawnRelativeRange", true);
                    Set(patrol, "patrolDistance", phase == 0 ? 1.4f : 3 + phase);
                }
                if (phase > 0 || section == 2)
                {
                    float x = left + span * .72f;
                    Instance("Bee", $"Air patrol {section + 1}", enemies, new Vector2(x, Surface(x) + 2.6f));
                }
                if (phase > 0)
                {
                    float x = left + span * .85f;
                    Instance("Hedgehog", $"Short patrol {section + 1}", enemies, new Vector2(x, Surface(x) + .6f));
                    Instance("SandboxHazard", $"Damage obstacle {section + 1}", route, new Vector2(x + 8, Surface(x + 8) + .25f));
                }
            }
            var fall = Box("Fall damage zone", (exit + start.x) * .5f, -6, exit - start.x + 40, 1, false);
            fall.GetComponent<BoxCollider2D>().isTrigger = true;
            Set(fall.AddComponent<DamageSource2D>(), "returnToCheckpoint", true);
            var end = Box("Level Exit", exit, .95f, .6f, 1.9f, phase != 0);
            end.GetComponent<BoxCollider2D>().isTrigger = true;
            var exitData = new SerializedObject(end.AddComponent<LevelExit2D>());
            exitData.FindProperty("flow").objectReferenceValue = flow;
            exitData.ApplyModifiedPropertiesWithoutUndo();
            RebindAudio();
            OneWayPlatformAuthoring.ConfigureScene();
            GroundEnemyAuthoring.ConfigureCurrentScene();
        }

        private static void Park()
        {
            var artwork = Child("Park Artwork", route);
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtPath);
            if (texture.width != 2172 || texture.height != 724) throw new InvalidOperationException("Park geometry requires the original 2172 x 724 framing.");
            float cursor = 0;
            Segment("Tree Start", 0, 700, false);
            for (int i = 0; i < MiddleRepeats; i++) Segment("Park Middle " + i.ToString("00"), 700, 880, i % 2 == 1);
            Segment("Gate End", 1580, 592, false);
            // Ground is on the visible walking path, just above the grass lip.
            Box("Park path floor", ParkWidth / 2, -1.4f, ParkWidth, 2.8f, false);
            var branch = new GameObject("Starting tree branch"); branch.transform.SetParent(geometry, false);
            var polygon = branch.AddComponent<PolygonCollider2D>();
            polygon.points = new[] { P(145, 258), P(220, 238), P(285, 224), P(350, 204), P(355, 216), P(285, 240), P(220, 254), P(145, 275) };
            var trunk = new GameObject("Starting tree trunk"); trunk.transform.SetParent(geometry, false);
            trunk.AddComponent<PolygonCollider2D>().points = new[] { P(0, 568), P(195, 568), P(135, 510), P(88, 405), P(105, 300), P(150, 250), P(90, 225), P(0, 310) };

            void Segment(string name, int sourceX, int width, bool mirror)
            {
                string path = SegmentFolder + "/" + (sourceX == 0 ? "Start" : sourceX == 700 ? "Middle" : "End") + ".asset";
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite == null)
                {
                    sprite = Sprite.Create(texture, new Rect(sourceX, 0, width, 724), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect);
                    AssetDatabase.CreateAsset(sprite, path);
                }
                var item = new GameObject(name); item.transform.SetParent(artwork, false);
                item.transform.position = new Vector3(cursor + width * PixelScale * .5f, (568 - 362) * PixelScale, 5);
                item.transform.localScale = Vector3.one * (100 * PixelScale);
                var renderer = item.AddComponent<SpriteRenderer>(); renderer.sprite = sprite; renderer.flipX = mirror; renderer.sortingOrder = -1000;
                // Pixel rectangles describing only visibly solid gameplay surfaces.
                SurfaceRect("Low grass block", 330, 500, 490, 565);
                SurfaceRect("Wooden crate", 562, 675, 484, 565);
                SurfaceRect("Step grass block", 680, 801, 462, 565);
                SurfaceRect("High grass block", 800, 958, 405, 565);
                SurfaceRect("Low central block", 960, 1094, 521, 724);
                SurfaceRect("Fountain base", 1164, 1393, 514, 566);
                SurfaceRect("Bench seat", 1435, 1574, 517, 530);
                SurfaceRect("Right high block", 1608, 1814, 405, 565);
                SurfaceRect("Gate step", 1814, 1932, 484, 566);
                cursor += width * PixelScale;

                void SurfaceRect(string label, float x0, float x1, float top, float bottom)
                {
                    float a = Mathf.Max(x0, sourceX), b = Mathf.Min(x1, sourceX + width);
                    if (b <= a) return;
                    float localA = mirror ? sourceX + width - b : a - sourceX;
                    float localB = mirror ? sourceX + width - a : b - sourceX;
                    Box(name + " / " + label, cursor + (localA + localB) * .5f * PixelScale,
                        (568 - (top + bottom) * .5f) * PixelScale, (b - a) * PixelScale, (bottom - top) * PixelScale, false);
                }
            }
        }

        private static Vector2 P(float x, float y) => new Vector2(x, 568 - y) * PixelScale;
        private static void ProvisionalTerrain(int phase, float exit)
        {
            Box("Provisional floor", (exit + 2) / 2, -.5f, exit + 22, 1, true);
            for (float x = 20; x < exit - 15; x += phase == 1 ? 36 : 28)
            {
                Box("Low obstacle " + x, x, .55f, 2.5f, 1.1f, true);
                Box("Platform " + x, x + 4, 1.9f, 3, .35f, true);
                if (phase == 2) Box("Upper platform " + x, x + 7, 3.2f, 2.5f, .35f, true);
            }
            for (int i = 1; i <= 3; i++)
            {
                float x = exit * i / 4 + 12;
                var ladder = Box("Climb area " + i, x, 2, .45f, 4, true);
                ladder.GetComponentInChildren<SpriteRenderer>().color = new Color(.6f, .4f, .2f, .6f);
                ladder.GetComponent<BoxCollider2D>().isTrigger = true;
                ladder.AddComponent<ClimbArea2D>();
            }
        }

        private static GameObject Box(string name, float x, float y, float width, float height, bool visible)
        {
            var item = new GameObject(name); item.transform.SetParent(geometry, false); item.transform.position = new Vector3(x, y);
            var collider = item.AddComponent<BoxCollider2D>(); collider.size = new Vector2(width, height);
            surfaces.Add(collider);
            if (visible)
            {
                var visual = new GameObject("Provisional visual"); visual.transform.SetParent(item.transform, false);
                visual.transform.localScale = new Vector3(width, height, 1);
                visual.AddComponent<SpriteRenderer>().sprite = square;
                visual.GetComponent<SpriteRenderer>().color = new Color(.4f, .4f, .4f);
            }
            return item;
        }
        private static float Surface(float x)
        {
            float top = 0;
            foreach (var collider in surfaces)
                if (!collider.isTrigger && x >= collider.transform.position.x - collider.size.x / 2 && x <= collider.transform.position.x + collider.size.x / 2)
                    top = Mathf.Max(top, collider.transform.position.y + collider.size.y / 2);
            return top;
        }
        private static float GroundRecoveryX(float requested)
        {
            // Keep recovery beyond take-off/landing zones, rather than inside
            // a narrow floor gap between two optional platforms.
            for (float x = requested; x < requested + 36; x += .25f)
                if (Surface(x - 3.5f) < .05f && Surface(x - 1.75f) < .05f && Surface(x) < .05f &&
                    Surface(x + 1.75f) < .05f && Surface(x + 3.5f) < .05f) return x;
            throw new InvalidOperationException("No reachable floor for recovery near " + requested);
        }
        private static GameObject Instance(string prefab, string name, Transform parent, Vector2 position)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + prefab + ".prefab");
            if (asset == null) throw new InvalidOperationException("Missing existing prefab: " + prefab);
            var item = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            item.name = name; item.transform.SetParent(parent, true); item.transform.position = position;
            return item;
        }
        private static Transform Child(string name, Transform parent)
        {
            var child = new GameObject(name).transform; child.SetParent(parent, false); return child;
        }
        private static void Set(Object component, string field, object value)
        {
            var data = new SerializedObject(component); var property = data.FindProperty(field);
            if (value is bool b) property.boolValue = b;
            else if (value is int i) property.intValue = i;
            else property.floatValue = Convert.ToSingle(value);
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void RebindAudio()
        {
            var data = new SerializedObject(Object.FindAnyObjectByType<GameAudio>());
            Assign("collectibles", Object.FindObjectsByType<Collectible2D>());
            Assign("enemies", Object.FindObjectsByType<EnemyContact2D>());
            data.ApplyModifiedPropertiesWithoutUndo();
            void Assign(string name, Object[] objects)
            {
                var array = data.FindProperty(name); array.arraySize = objects.Length;
                for (int i = 0; i < objects.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = objects[i];
            }
        }
    }
}
