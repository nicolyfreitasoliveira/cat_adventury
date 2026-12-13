using System;
using System.Linq;
using CatAdventure.Collectibles;
using CatAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace CatAdventure.EditorTools
{
    public static class FinalReadabilityBuilder
    {
        public static void Apply()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use isolated batchmode.");
            EditorSceneManager.OpenScene(ProjectBuilder.Campaign[0]);
            if(Object.FindObjectsByType<PatrolEnemy2D>().Any(p=>new SerializedObject(p).FindProperty("patrolDistance").floatValue>=5.5f))
                throw new InvalidOperationException("Readability migration already applied; refusing cumulative scaling.");
            foreach(var pair in new[]{("Fish",134),("Milk",510),("Sachet",360)})
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/Sprites/Collectibles/"+pair.Item1+".png");
                importer.spritePixelsPerUnit=pair.Item2;importer.SaveAndReimport();
            }
            foreach(string name in new[]{"SandboxCollectible","SandboxHealingCollectible","SachetCollectible"})
            {
                string path="Assets/Prefabs/"+name+".prefab";var prefab=PrefabUtility.LoadPrefabContents(path);
                try { FitItem(prefab.GetComponent<Collectible2D>());PrefabUtility.SaveAsPrefabAsset(prefab,path); }
                finally { PrefabUtility.UnloadPrefabContents(prefab); }
            }
            foreach(string path in new[]{SandboxSceneBuilder.ScenePath}.Concat(ProjectBuilder.Campaign))
            {
                var scene=EditorSceneManager.OpenScene(path);
                foreach(var item in Object.FindObjectsByType<Collectible2D>())FitItem(item);
                ResolveFishClearance();
                ResolvePacketClearance();
                foreach(var enemy in Object.FindObjectsByType<EnemyContact2D>())
                {
                    var shape=enemy.GetComponent<BoxCollider2D>();Physics2D.SyncTransforms();float feet=shape.bounds.min.y;
                    var scale=enemy.transform.localScale;scale.x*=1.12f;scale.y*=1.12f;enemy.transform.localScale=scale;
                    Physics2D.SyncTransforms();
                    if(enemy.GetComponent<AirPatrolEnemy2D>()==null)
                        enemy.transform.position+=Vector3.up*(feet-shape.bounds.min.y);
                    var visual=enemy.GetComponent<EnemyAppearance>().Visual;
                    bool air=enemy.GetComponent<AirPatrolEnemy2D>()!=null;
                    Physics2D.SyncTransforms();float artScale=shape.bounds.size.y/(air?1.96f:1.56f);
                    visual.transform.localScale=new Vector3(artScale/Mathf.Abs(scale.x),artScale/Mathf.Abs(scale.y),1);
                    visual.transform.localPosition=new Vector3(shape.offset.x,shape.offset.y-shape.size.y/2,0);
                    if(PrefabUtility.IsPartOfPrefabInstance(enemy))
                        foreach(var target in new Object[]{enemy.transform,visual.transform})PrefabUtility.RecordPrefabInstancePropertyModifications(target);
                }
                if(path==ProjectBuilder.Campaign[0])WidenParkPatrols();
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();Debug.Log("READABILITY_OK: item PPU 134/510/360; enemies +12%; park patrols 5.5; speeds and terrain unchanged.");
        }
        private static void FitItem(Collectible2D item)
        {
            var shape=item.GetComponent<BoxCollider2D>();var sprite=item.GetComponent<SpriteRenderer>().sprite;
            shape.size=new Vector2(sprite.bounds.size.x*(sprite.name=="Milk"?.9f:1f),sprite.bounds.size.y);shape.offset=sprite.bounds.center;
            if(PrefabUtility.IsPartOfPrefabInstance(shape))PrefabUtility.RecordPrefabInstancePropertyModifications(shape);
        }
        public static void RepairEnergyClearance()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use isolated batchmode.");
            foreach(string path in new[]{SandboxSceneBuilder.ScenePath}.Concat(ProjectBuilder.Campaign))
            {
                var scene=EditorSceneManager.OpenScene(path);ResolvePacketClearance();EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();Debug.Log("PACKET_CLEARANCE_OK: .05 above supporting solid floor; no other object moved.");
        }
        public static void RepairMilkHitboxes()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use isolated batchmode.");
            var prefab=PrefabUtility.LoadPrefabContents("Assets/Prefabs/SandboxHealingCollectible.prefab");
            try { FitItem(prefab.GetComponent<Collectible2D>());PrefabUtility.SaveAsPrefabAsset(prefab,"Assets/Prefabs/SandboxHealingCollectible.prefab"); }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
            foreach(string path in new[]{SandboxSceneBuilder.ScenePath}.Concat(ProjectBuilder.Campaign))
            {
                var scene=EditorSceneManager.OpenScene(path);
                foreach(var item in Object.FindObjectsByType<Collectible2D>())FitItem(item);
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();Debug.Log("MILK_HITBOX_OK: 5% lateral inset per side; original healing positions preserved.");
        }
        public static void RepairFishClearance()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use isolated batchmode.");
            foreach(string path in new[]{SandboxSceneBuilder.ScenePath}.Concat(ProjectBuilder.Campaign))
            {
                var scene=EditorSceneManager.OpenScene(path);ResolveFishClearance();EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();Debug.Log("FISH_CLEARANCE_OK: only score pickups nudged away from terrain edges.");
        }
        private static void ResolveFishClearance()
        {
            var terrain=Object.FindObjectsByType<Collider2D>().Where(c=>!c.isTrigger&&c.attachedRigidbody==null).ToArray();
            foreach(var item in Object.FindObjectsByType<Collectible2D>())
            {
                var data=new SerializedObject(item);
                if(data.FindProperty("healingLives").intValue>0||data.FindProperty("energyAmount").floatValue>0)continue;
                var shape=item.GetComponent<BoxCollider2D>();
                for(int attempt=0;attempt<12;attempt++)
                {
                    Physics2D.SyncTransforms();
                    var obstacle=terrain.FirstOrDefault(t=>shape.Distance(t).isValid&&shape.Distance(t).distance<.01f);
                    if(obstacle==null)break;
                    var position=item.transform.position;var box=shape.bounds;var target=obstacle.bounds;
                    if(attempt<6&&box.center.x<target.min.x)position.x-=Mathf.Max(.01f,box.max.x-target.min.x+.05f);
                    else if(attempt<6&&box.center.x>target.max.x)position.x+=Mathf.Max(.01f,target.max.x-box.min.x+.05f);
                    else position.y+=Mathf.Max(.01f,target.max.y-box.min.y+.05f);
                    item.transform.position=position;
                    if(PrefabUtility.IsPartOfPrefabInstance(item))PrefabUtility.RecordPrefabInstancePropertyModifications(item.transform);
                    if(attempt==11)throw new InvalidOperationException("Could not clear score pickup "+item.name);
                }
            }
        }
        private static void ResolvePacketClearance()
        {
            Physics2D.SyncTransforms();
            var terrain=Object.FindObjectsByType<Collider2D>().Where(c=>!c.isTrigger&&c.attachedRigidbody==null&&!EnemyGroundMovement2D.IsOneWayTerrain(c)).ToArray();
            foreach(var item in Object.FindObjectsByType<Collectible2D>())
            {
                if(new SerializedObject(item).FindProperty("energyAmount").floatValue<=0)continue;
                var shape=item.GetComponent<BoxCollider2D>();var point=item.transform.position;
                var floor=terrain.Where(c=>c.bounds.min.x<point.x&&c.bounds.max.x>point.x&&c.bounds.max.y<point.y).OrderByDescending(c=>c.bounds.max.y).First();
                if(shape.bounds.min.y<floor.bounds.max.y+.05f)
                {
                    point.y=floor.bounds.max.y+shape.bounds.extents.y+.05f;item.transform.position=point;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(item.transform);
                }
            }
        }
        private static void WidenParkPatrols()
        {
            Physics2D.SyncTransforms();var floor=GameObject.Find("Park path floor").GetComponent<Collider2D>();
            var terrain=Object.FindObjectsByType<Collider2D>().Where(c=>c!=floor&&!c.isTrigger&&c.attachedRigidbody==null&&!EnemyGroundMovement2D.IsOneWayTerrain(c)).ToArray();
            foreach(var patrol in Object.FindObjectsByType<PatrolEnemy2D>())
            {
                var shape=patrol.GetComponent<BoxCollider2D>();float original=patrol.transform.position.x;
                const float range=5.5f;float margin=range/2+shape.bounds.extents.x+.18f;bool found=false;
                for(int step=0;step<=160&&!found;step++)
                {
                    float x=original+(step%2==0?1:-1)*((step+1)/2)*.25f;
                    if(x-margin<floor.bounds.min.x||x+margin>floor.bounds.max.x-4)continue;
                    if(terrain.Any(c=>c.bounds.max.y>floor.bounds.max.y+.05f&&c.bounds.min.y<floor.bounds.max.y+shape.bounds.size.y&&c.bounds.min.x<x+margin&&c.bounds.max.x>x-margin))continue;
                    patrol.transform.position=new Vector3(x,patrol.transform.position.y,patrol.transform.position.z);
                    var data=new SerializedObject(patrol);data.FindProperty("patrolDistance").floatValue=range;data.FindProperty("useSpawnRelativeRange").boolValue=true;
                    data.FindProperty("leftPoint").vector2Value=new Vector2(x-range/2,patrol.transform.position.y);
                    data.FindProperty("rightPoint").vector2Value=new Vector2(x+range/2,patrol.transform.position.y);data.ApplyModifiedPropertiesWithoutUndo();
                    PrefabUtility.RecordPrefabInstancePropertyModifications(patrol.transform);found=true;
                }
                if(!found)throw new InvalidOperationException("No clear patrol lane: "+patrol.name);
            }
        }
    }
}
