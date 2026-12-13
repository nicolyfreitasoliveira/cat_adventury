using System.IO;
using CatAdventure.Collectibles;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Levels;
using CatAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CatAdventure.EditorTools
{
    public static class SandboxCombatBuilder
    {
        // An additive, one-time upgrade of the existing Sandbox, not a scene rebuild.
        public static void Upgrade()
        {
            if (GameObject.Find("Combat Examples") != null) return;
            var flow = Object.FindAnyObjectByType<LevelFlowController>();
            var square = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/SandboxSquare.png");
            var animator = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/SandboxEnemy.controller");
            var root = new GameObject("Combat Examples");
            var patrol = Object.FindAnyObjectByType<PatrolEnemy2D>();

            // Keep the existing patrol prefab path/GUID and its serialized tuning.
            const string patrolPath = "Assets/Prefabs/SandboxEnemy.prefab";
            var contents = PrefabUtility.LoadPrefabContents(patrolPath);
            try
            {
                ConfigureEnemy(contents, new Color(1f, 0.65f, 0.15f));
                PrefabUtility.SaveAsPrefabAsset(contents, patrolPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(contents); }
            ConfigureEnemy(patrol.gameObject, new Color(1f, 0.65f, 0.15f));

            var stationary = Box("Static Enemy", new Vector2(-7f, 0.6f), new Vector2(0.9f, 1.2f), square, root.transform);
            ConfigureEnemy(stationary, new Color(0.85f, 0.3f, 0.75f));
            stationary.AddComponent<Animator>().runtimeAnimatorController = animator;
            SaveNewPrefab(stationary, "SandboxStaticEnemy");

            var ground = Box("Chase test ground", new Vector2(27.5f, -0.5f), new Vector2(15f, 1f), square, root.transform);
            ground.GetComponent<BoxCollider2D>().isTrigger = false;
            ground.GetComponent<SpriteRenderer>().color = new Color(0.4f, 0.4f, 0.4f);
            var chaser = Box("Chase Enemy", new Vector2(27f, 0.6f), new Vector2(0.9f, 1.2f), square, root.transform);
            ConfigureEnemy(chaser, new Color(1f, 0.25f, 0.25f));
            chaser.AddComponent<EnemyGroundMovement2D>();
            var chase = chaser.AddComponent<ChaseEnemy2D>();
            var chaseAnimator = chaser.AddComponent<Animator>();
            chaseAnimator.runtimeAnimatorController = animator;
            Reference(chase, "animator", chaseAnimator);
            SaveNewPrefab(chaser, "SandboxChaseEnemy");

            CreateHeal("Healing collectible 1", new Vector2(-4f, 0.4f), square, root.transform);
            CreateHeal("Healing collectible 2", new Vector2(22f, 0.4f), square, root.transform);

            var hazard = GameObject.Find("Damage obstacle");
            hazard.GetComponent<SpriteRenderer>().color = new Color(0.85f, 0.15f, 0.2f);
            var fall = GameObject.Find("Fall damage zone");
            SetBool(fall.GetComponent<DamageSource2D>(), "returnToCheckpoint", true);
            fall.transform.localScale = new Vector3(75, 1, 1);
            fall.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0.2f, 0.2f, 0.35f);
            var checkpoint = Object.FindAnyObjectByType<Checkpoint2D>();
            checkpoint.GetComponent<SpriteRenderer>().color = new Color(0.25f, 0.65f, 1f);
            Object.FindAnyObjectByType<LevelExit2D>().transform.position = new Vector3(33f, 1f, 0);
            var flowData = new SerializedObject(flow);
            flowData.FindProperty("cameraBounds").rectValue = new Rect(-12, -6, 50, 18);
            flowData.ApplyModifiedPropertiesWithoutUndo();

            var audio = Object.FindAnyObjectByType<GameAudio>();
            var data = new SerializedObject(audio);
            var allCollectibles = Object.FindObjectsByType<Collectible2D>();
            var array = data.FindProperty("collectibles");
            array.arraySize = allCollectibles.Length;
            for (int i = 0; i < allCollectibles.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = allCollectibles[i];
            var enemies = Object.FindObjectsByType<EnemyContact2D>();
            array = data.FindProperty("enemies");
            array.arraySize = enemies.Length;
            for (int i = 0; i < enemies.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = enemies[i];
            data.FindProperty("enemyDefeat").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/SandboxCollect.wav");
            data.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            Debug.Log("Sandbox combat upgraded: three enemy behaviours, healing, void respawn and heart HUD.");
        }

        private static void ConfigureEnemy(GameObject enemy, Color color)
        {
            var oldDamage = enemy.GetComponent<DamageSource2D>();
            if (oldDamage != null) Object.DestroyImmediate(oldDamage);
            if (enemy.GetComponent<Rigidbody2D>() == null) enemy.AddComponent<Rigidbody2D>();
            var body = enemy.GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            enemy.GetComponent<BoxCollider2D>().isTrigger = true;
            if (enemy.GetComponent<EnemyContact2D>() == null) enemy.AddComponent<EnemyContact2D>();
            if (enemy.GetComponent<PatrolEnemy2D>() != null && enemy.GetComponent<EnemyGroundMovement2D>() == null)
                enemy.AddComponent<EnemyGroundMovement2D>();
            enemy.GetComponent<SpriteRenderer>().color = color;
        }

        private static void CreateHeal(string name, Vector2 position, Sprite square, Transform parent)
        {
            var item = Box(name, position, new Vector2(0.55f, 0.55f), square, parent);
            item.GetComponent<SpriteRenderer>().color = new Color(0.25f, 1f, 0.4f);
            var pickup = item.AddComponent<Collectible2D>();
            var data = new SerializedObject(pickup);
            data.FindProperty("points").intValue = 0;
            data.FindProperty("itemCount").intValue = 0;
            data.FindProperty("healingLives").intValue = 1;
            data.ApplyModifiedPropertiesWithoutUndo();
            // Two perpendicular rectangles distinguish healing from diamond score items.
            item.GetComponent<SpriteRenderer>().enabled = false;
            foreach (Vector2 scale in new[] { new Vector2(0.35f, 1f), new Vector2(1f, 0.35f) })
            {
                var arm = new GameObject("Healing cross");
                arm.transform.SetParent(item.transform, false);
                arm.transform.localScale = scale;
                var visual = arm.AddComponent<SpriteRenderer>();
                visual.sprite = square;
                visual.color = new Color(0.25f, 1f, 0.4f);
            }
            SaveNewPrefab(item, "SandboxHealingCollectible");
        }
        private static GameObject Box(string name, Vector2 position, Vector2 size, Sprite square, Transform parent)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent);
            item.transform.position = position;
            item.transform.localScale = new Vector3(size.x, size.y, 1);
            item.AddComponent<SpriteRenderer>().sprite = square;
            item.AddComponent<BoxCollider2D>().isTrigger = true;
            return item;
        }
        private static void SaveNewPrefab(GameObject item, string name)
        {
            string path = "Assets/Prefabs/" + name + ".prefab";
            if (!File.Exists(path)) PrefabUtility.SaveAsPrefabAssetAndConnect(item, path, InteractionMode.AutomatedAction);
        }
        private static void SetBool(Object component, string property, bool value)
        {
            var data = new SerializedObject(component);
            data.FindProperty(property).boolValue = value;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void Reference(Object component, string property, Object value)
        {
            var data = new SerializedObject(component);
            data.FindProperty(property).objectReferenceValue = value;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
