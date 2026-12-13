using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CatAdventure.CameraSystem;
using CatAdventure.Levels;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CatAdventure.EditorTools
{
    public static class FinalizationBuilder
    {
        public static void ConfigureCameras()
        {
            RequireBatch();
            for(int i=1;i<3;i++)
            {
                var scene=EditorSceneManager.OpenScene(ProjectBuilder.Campaign[i]);
                var camera=UnityEngine.Object.FindAnyObjectByType<CameraFollow2D>();
                var flow=new SerializedObject(UnityEngine.Object.FindAnyObjectByType<LevelFlowController>());
                var spawn=(Transform)flow.FindProperty("initialSpawn").objectReferenceValue;
                var data=new SerializedObject(camera);
                data.FindProperty("lockVertical").boolValue=true;
                data.FindProperty("fixedVerticalPosition").floatValue=spawn.position.y+data.FindProperty("offset").vector3Value.y;
                data.ApplyModifiedPropertiesWithoutUndo();EditorSceneManager.SaveScene(scene);
            }
            AuditReferences();AssetDatabase.SaveAssets();Debug.Log("FINAL_CAMERAS_OK");
        }
        public static void AuditReferences()
        {
            RequireBatch();int files=0;
            foreach(string path in AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/")))
            {
                if(!new[]{".unity",".prefab",".asset",".mat",".controller",".anim"}.Contains(Path.GetExtension(path)))continue;
                string text=File.ReadAllText(path);files++;
                foreach(Match match in Regex.Matches(text,@"guid: ([a-f0-9]{32})"))
                {
                    string guid=match.Groups[1].Value;
                    if(guid.StartsWith("0000000000000000"))continue;
                    if(string.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(guid)))throw new InvalidOperationException("Missing GUID in "+path+": "+guid);
                }
            }
            foreach(var entry in EditorBuildSettings.scenes.Where(s=>s.enabled))
            {
                var scene=EditorSceneManager.OpenScene(entry.path);
                foreach(var obj in scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)))
                    if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(obj.gameObject)>0)throw new InvalidOperationException("Missing script: "+entry.path+" / "+obj.name);
            }
            Debug.Log("FINAL_REFERENCES_OK: "+files+" serialized assets; all build scenes inspected.");
        }
        public static void BuildWindows()
        {
            RequireBatch();AuditReferences();
            string root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
            Directory.CreateDirectory(Path.Combine(root,"Validation"));
            string destination=Path.Combine(root,"00-Build-Windows","CatAdventure.exe");
            if(File.Exists(destination))throw new InvalidOperationException("Refusing to overwrite an existing final executable.");
            Directory.CreateDirectory(Path.GetDirectoryName(destination));
            EditorUserBuildSettings.development=false;EditorUserBuildSettings.allowDebugging=false;
            EditorUserBuildSettings.connectProfiler=false;EditorUserBuildSettings.buildWithDeepProfilingSupport=false;
            var options=new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
                locationPathName=destination,target=BuildTarget.StandaloneWindows64,
                options=BuildOptions.CompressWithLz4HC|BuildOptions.StrictMode};
            var report=BuildPipeline.BuildPlayer(options);var summary=report.summary;
            if(summary.result!=BuildResult.Succeeded||(summary.options&BuildOptions.Development)!=0)
                throw new InvalidOperationException("Production build failed: "+summary.result+"; errors="+summary.totalErrors);
            File.WriteAllText(Path.Combine(root,"Validation/FinalBuild.json"),JsonUtility.ToJson(new BuildInfo{
                platform=summary.platform.ToString(),development=false,result=summary.result.ToString(),
                errors=summary.totalErrors,warnings=summary.totalWarnings,totalBytes=summary.totalSize,
                seconds=summary.totalTime.TotalSeconds,compression="LZ4HC",backend="Mono"},true));
            Debug.Log("FINAL_WINDOWS_BUILD_OK: "+summary.totalSize+" bytes");
        }
        [Serializable] private class BuildInfo{public string platform,result,compression,backend;public bool development;public int errors,warnings;public ulong totalBytes;public double seconds;}
        private static void RequireBatch(){if(!Application.isBatchMode)throw new InvalidOperationException("Use isolated batchmode.");}
    }
}
