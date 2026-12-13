using System;
using System.IO;
using System.Linq;
using System.Text;
using CatAdventure.Levels;
using CatAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CatAdventure.EditorTools
{
    public static class GroundEnemyAuthoring
    {
        public const float GroundHeight = .75f;

        [MenuItem("CatAdventure/Enemies/Ground campaign patrols")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var report = new StringBuilder();
            foreach (string path in ProjectBuilder.Campaign)
            {
                var scene = EditorSceneManager.OpenScene(path);
                int count = ConfigureCurrentScene();
                EditorSceneManager.SaveScene(scene);
                report.AppendLine(path + ": " + count + " ground enemies on floor; visible height/hitbox=" + GroundHeight);
            }
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory("../Validation");
            File.WriteAllText("../Validation/ground-enemy-migration.txt", report.ToString());
            EditorSceneManager.OpenScene(ProjectBuilder.Campaign[0]);
            Debug.Log("GROUND_ENEMIES_SETUP_OK\n" + report);
        }

        public static int ConfigureCurrentScene()
        {
            var floorObject = GameObject.Find("Park path floor") ?? GameObject.Find("Provisional floor");
            if (floorObject == null) throw new InvalidOperationException("Campaign floor was not found.");
            Physics2D.SyncTransforms();
            var floor = floorObject.GetComponent<BoxCollider2D>();
            float y = floor.bounds.max.y;
            float exitX = UnityEngine.Object.FindAnyObjectByType<LevelExit2D>().transform.position.x;
            var obstacles = UnityEngine.Object.FindObjectsByType<Collider2D>().Where(c => c != floor && !c.isTrigger &&
                !EnemyGroundMovement2D.IsOneWayTerrain(c) &&
                (c.attachedRigidbody == null || c.attachedRigidbody.bodyType == RigidbodyType2D.Static)).ToArray();
            var enemies = UnityEngine.Object.FindObjectsByType<EnemyGroundMovement2D>().OrderBy(e => e.transform.position.x).ToArray();
            foreach (var enemy in enemies)
            {
                if (enemy.GetComponent<AirPatrolEnemy2D>() != null) continue;
                FitProfile(enemy.gameObject);
                Physics2D.SyncTransforms();
                var hitbox = enemy.GetComponent<BoxCollider2D>();
                var patrol = enemy.GetComponent<PatrolEnemy2D>();
                var data = patrol == null ? null : new SerializedObject(patrol);
                float range = data == null ? 0 : data.FindProperty("patrolDistance").floatValue;
                float margin = hitbox.bounds.extents.x + range / 2 + .1f;
                float desired = enemy.transform.position.x;
                float x = FindClearFloor(desired, margin);
                enemy.transform.position = new Vector3(x, y - (hitbox.offset.y - hitbox.size.y / 2) * enemy.transform.lossyScale.y, enemy.transform.position.z);
                PrefabUtility.RecordPrefabInstancePropertyModifications(enemy.transform);
                PrefabUtility.RecordPrefabInstancePropertyModifications(hitbox);
                if (data != null)
                {
                    data.FindProperty("useSpawnRelativeRange").boolValue = true;
                    data.FindProperty("leftPoint").vector2Value = new Vector2(x - range / 2, enemy.transform.position.y);
                    data.FindProperty("rightPoint").vector2Value = new Vector2(x + range / 2, enemy.transform.position.y);
                    data.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            Physics2D.SyncTransforms();
            return enemies.Length;

            float FindClearFloor(float desired, float margin)
            {
                for (int step = 0; step <= 240; step++)
                foreach (float sign in step == 0 ? new[] { 1f } : new[] { 1f, -1f })
                {
                    float x = desired + step * .25f * sign;
                    if (x - margin < floor.bounds.min.x || x + margin > Mathf.Min(floor.bounds.max.x, exitX - 4)) continue;
                    if (obstacles.Any(c => c.bounds.max.y > y + .02f && c.bounds.min.y < y + GroundHeight &&
                        c.bounds.max.x > x - margin && c.bounds.min.x < x + margin)) continue;
                    return x;
                }
                throw new InvalidOperationException("No clear main-floor patrol near " + desired);
            }
        }

        private static void FitProfile(GameObject enemy)
        {
            var visual = enemy.GetComponent<SpriteRenderer>();
            if (visual == null || visual.sprite == null) throw new InvalidOperationException("Expected existing ground-enemy placeholder sprite.");
            var scale = enemy.transform.localScale;
            scale.y = GroundHeight / visual.sprite.bounds.size.y;
            enemy.transform.localScale = scale;
            var collider = enemy.GetComponent<BoxCollider2D>();
            collider.size = visual.sprite.bounds.size;
            collider.offset = visual.sprite.bounds.center;
            collider.isTrigger = true;
        }
    }
}
