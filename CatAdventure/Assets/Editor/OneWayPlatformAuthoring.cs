using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using CatAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CatAdventure.EditorTools
{
    public static class OneWayPlatformAuthoring
    {
        [MenuItem("CatAdventure/Platforms/Apply one-way collisions")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var report = new StringBuilder();
            foreach (string path in new[] { SandboxSceneBuilder.ScenePath }.Concat(ProjectBuilder.Campaign))
            {
                var scene = EditorSceneManager.OpenScene(path);
                string before = LayoutSignature();
                int count = ConfigureScene();
                if (before != LayoutSignature()) throw new InvalidOperationException("Layout changed: " + path);
                EditorSceneManager.SaveScene(scene);
                report.AppendLine(path + ": " + count + " one-way platforms; layout/camera/art signature " + before);
            }
            Directory.CreateDirectory("../Validation");
            File.WriteAllText("../Validation/one-way-migration.txt", report.ToString());
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ProjectBuilder.Campaign[0]);
            Debug.Log("ONE_WAY_SETUP_OK\n" + report);
        }

        public static int ConfigureScene()
        {
            int count = 0;
            foreach (var collider in UnityEngine.Object.FindObjectsByType<Collider2D>())
            {
                if (collider.isTrigger || !IsTarget(collider.name)) continue;
                var platform = collider.GetComponent<OneWayPlatform2D>();
                if (platform == null) platform = collider.gameObject.AddComponent<OneWayPlatform2D>();
                platform.Configure();
                count++;
            }
            return count;
        }

        private static bool IsTarget(string name) => name.Contains("Bench seat") || name.Contains("Fountain base") ||
            name.Contains("Wooden crate") || name == "Starting tree branch" || name.StartsWith("Platform ") ||
            name.StartsWith("Upper platform ") || name == "Climb Exit Platform";

        // Capture existing transforms, rendering, physics shapes and camera/flow
        // configuration. Adding effectors must not change any of these values.
        private static string LayoutSignature()
        {
            var values = new StringBuilder();
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects().OrderBy(g => g.name))
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                values.Append(t.name).Append(EditorJsonUtility.ToJson(t));
                foreach (var c in t.GetComponents<Component>())
                {
                    if (c is SpriteRenderer || c is Camera || (c != null &&
                        (c.GetType().Name == "CameraFollow2D" || c.GetType().Name == "LevelFlowController")))
                        values.Append(EditorJsonUtility.ToJson(c));
                    if (c is BoxCollider2D box) values.Append(box.size).Append(box.offset);
                    if (c is PolygonCollider2D polygon) foreach (var point in polygon.points) values.Append(point);
                }
            }
            using (var hash = SHA256.Create())
                return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(values.ToString()))).Replace("-", "");
        }
    }
}
