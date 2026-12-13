#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Levels;
using CatAdventure.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace CatAdventure.Tests
{
    public sealed class VisualPolishTests
    {
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1;
            var old=SceneManager.GetActiveScene();
            if(old.path.StartsWith("Assets/Scenes/"))
            {
                SceneManager.SetActiveScene(SceneManager.CreateScene("After visual polish "+Guid.NewGuid()));
                yield return SceneManager.UnloadSceneAsync(old);
            }
            foreach(var session in Object.FindObjectsByType<GameSession>())Object.Destroy(session.gameObject);
            yield return null;
        }
        [UnityTest] public IEnumerator AllCheckpointMarkersStayInvisibleBeforeAndAfterActivationAndRespawn()
        {
            foreach(string path in new[]{"Campaign/Level01_Neighborhood","Campaign/Level02_Park","Campaign/Level03_Forest","Sandbox/Sandbox"})
            {
                foreach(var old in Object.FindObjectsByType<GameSession>())Object.Destroy(old.gameObject);yield return null;
                yield return SceneManager.LoadSceneAsync("Assets/Scenes/"+path+".unity");
                var session=Object.FindAnyObjectByType<GameSession>();session.NewGame();yield return null;
                var player=Object.FindAnyObjectByType<PlayerController2D>();var life=player.GetComponent<PlayerLifeController>();
                foreach(var checkpoint in Object.FindObjectsByType<Checkpoint2D>())
                {
                    var marker=checkpoint.GetComponent<SpriteRenderer>();Assert.That(marker.enabled,Is.False);
                    Assert.That(checkpoint.enabled&&checkpoint.GetComponent<Collider2D>().enabled&&checkpoint.GetComponent<Collider2D>().isTrigger,Is.True);
                    player.Teleport(checkpoint.transform.position);Physics2D.SyncTransforms();yield return new WaitForSeconds(.12f);
                    var offset=new UnityEditor.SerializedObject(checkpoint).FindProperty("spawnOffset").vector2Value;
                    Assert.That(Vector2.Distance(life.RespawnPoint,(Vector2)checkpoint.transform.position+offset),Is.LessThan(.02f));
                    Assert.That(marker.color,Is.EqualTo(Color.white),"Activation still executes its original logic.");
                    Assert.That(marker.enabled,Is.False,"Activation must never reveal the renderer.");
                }
                var expected=life.RespawnPoint;
                if(life.IsInvulnerable)yield return new WaitForSeconds(life.InvulnerabilitySeconds+.05f);
                int previousLives=session.Lives;
                Assert.That(life.TakeDamage(player.transform.position,true),Is.True,path);
                Assert.That(session.Lives,Is.EqualTo(previousLives-1),path);
                Assert.That(player.transform.position.x,Is.EqualTo(expected.x).Within(.02f));
                Assert.That(Object.FindObjectsByType<Checkpoint2D>().All(c=>!c.GetComponent<SpriteRenderer>().enabled),Is.True);
            }
        }
        [UnityTest] public IEnumerator PanoramaUsesPointFilteredNativeSizeSlicesWithoutChangingTransforms()
        {
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/Campaign/Level03_Forest.unity");yield return null;
            var root=GameObject.Find("Homeward Artwork");
            foreach(var renderer in root.GetComponentsInChildren<SpriteRenderer>())
            {
                var path=UnityEditor.AssetDatabase.GetAssetPath(renderer.sprite.texture);
                Assert.That(path,Does.StartWith("Assets/Art/HomewardSeamless/"));
                Assert.That(renderer.sprite.pixelsPerUnit,Is.EqualTo(100));
                Assert.That(renderer.sprite.texture.filterMode,Is.EqualTo(FilterMode.Point));
                Assert.That(((UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path)).textureCompression,Is.EqualTo(UnityEditor.TextureImporterCompression.Uncompressed));
                Assert.That(renderer.transform.localScale.x,Is.EqualTo(renderer.transform.localScale.y));
                Assert.That(renderer.GetComponent<Collider2D>(),Is.Null);
            }
        }
    }
}
#endif
