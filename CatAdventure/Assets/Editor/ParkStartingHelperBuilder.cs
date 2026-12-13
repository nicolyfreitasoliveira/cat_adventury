using System;
using System.Linq;
using CatAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace CatAdventure.EditorTools
{
    public static class ParkStartingHelperBuilder
    {
        public const string PrefabPath="Assets/Prefabs/ParkStartingHelper.prefab";
        public const string InstanceName="Park Starting Helper";
        public static void Apply()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use an isolated batchmode project.");
            var scene=EditorSceneManager.OpenScene(ProjectBuilder.Campaign[0]);
            if(GameObject.Find(InstanceName)!=null)throw new InvalidOperationException("Helper already exists; refusing to duplicate it.");
            Physics2D.SyncTransforms();
            const float x=7.8f;
            var ground=Physics2D.RaycastAll(new Vector2(x,3),Vector2.down,5)
                .Where(h=>!h.collider.isTrigger&&h.collider.attachedRigidbody==null&&!EnemyGroundMovement2D.IsOneWayTerrain(h.collider))
                .OrderBy(h=>h.distance).First();
            var square=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/SandboxSquare.png");
            var material=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxPlayer.prefab").GetComponentInChildren<SpriteRenderer>().sharedMaterial;
            var root=new GameObject(InstanceName);
            try
            {
                var skin=new Color(.87f,.64f,.43f);var pants=new Color(.15f,.23f,.38f);var shirt=new Color(.28f,.63f,.65f);
                Part("Left shoe",-.23f,.15f,.36f,.3f,new Color(.19f,.12f,.13f));
                Part("Right shoe",.23f,.15f,.36f,.3f,new Color(.19f,.12f,.13f));
                Part("Left leg",-.23f,.8f,.3f,1.1f,pants);Part("Right leg",.23f,.8f,.3f,1.1f,pants);
                Part("Shirt",0,2.1f,.95f,1.5f,shirt);
                Part("Left arm",-.63f,2.15f,.26f,1.2f,shirt);Part("Right arm",.63f,2.15f,.26f,1.2f,shirt);
                Part("Left hand",-.63f,1.4f,.26f,.3f,skin);Part("Right hand",.63f,1.4f,.26f,.3f,skin);
                Part("Neck",0,2.94f,.3f,.25f,skin);Part("Face",0,3.35f,1.1f,.8f,skin);
                Part("Hair",0,3.725f,1.25f,.15f,new Color(.24f,.15f,.16f));
                Part("Left eye",-.2f,3.37f,.08f,.08f,Color.black);Part("Right eye",.2f,3.37f,.08f,.08f,Color.black);
                Part("Mouth",0,3.15f,.25f,.05f,new Color(.36f,.19f,.18f));
                var head=new GameObject("Helper Head Platform");head.transform.SetParent(root.transform,false);
                head.transform.localPosition=new Vector3(0,3.74f,0);
                head.AddComponent<BoxCollider2D>().size=new Vector2(1.25f,.12f);
                head.AddComponent<OneWayPlatform2D>().Configure();
                PrefabUtility.SaveAsPrefabAsset(root,PrefabPath);
            }
            finally { Object.DestroyImmediate(root); }
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
            instance.name=InstanceName;instance.transform.position=new Vector3(x,ground.point.y,0);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Debug.Log("PARK_HELPER_OK: position="+instance.transform.position+"; head top="+(ground.point.y+3.8f)+"; no runtime AI or body collision.");

            void Part(string name,float px,float py,float width,float height,Color color)
            {
                var part=new GameObject(name);part.transform.SetParent(root.transform,false);
                part.transform.localPosition=new Vector3(px,py,0);
                part.transform.localScale=new Vector3(width/square.bounds.size.x,height/square.bounds.size.y,1);
                var visual=part.AddComponent<SpriteRenderer>();visual.sprite=square;visual.sharedMaterial=material;visual.color=color;visual.sortingOrder=-1;
            }
        }
    }
}
