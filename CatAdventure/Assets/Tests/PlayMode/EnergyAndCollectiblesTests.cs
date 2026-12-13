#if UNITY_EDITOR
using System.Collections;
using CatAdventure.Core;
using CatAdventure.Health;
using CatAdventure.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CatAdventure.Tests
{
    public sealed class EnergyAndCollectiblesTests
    {
        private GameObject rig, player;
        private PlayerEnergy energy;
        private PlayerLifeController life;
        private GameSession session;
        private Keyboard keyboard;
        private InputTestContext input;
        [UnitySetUp]
        public IEnumerator Setup()
        {
            Time.timeScale=1;
            foreach(var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            yield return null;
            input=new InputTestContext();
            rig = new GameObject("Energy test arena");
            session = new GameObject("Energy test session").AddComponent<GameSession>(); session.NewGame();
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxPlayer.prefab");
            player = Object.Instantiate(prefab, new Vector3(-100, 0.72f, 0), Quaternion.identity, rig.transform);
            energy = player.GetComponent<PlayerEnergy>(); Assert.That(energy, Is.Not.Null);
            life = player.GetComponent<PlayerLifeController>(); life.Initialize(session, new Vector2(-100, 0.72f));
            var floor = new GameObject("Energy test floor"); floor.transform.SetParent(rig.transform);
            floor.transform.position = new Vector3(-100, -0.5f, 0); floor.AddComponent<BoxCollider2D>().size = new Vector2(200, 1);
            keyboard = InputSystem.AddDevice<Keyboard>("Energy test keyboard");
            yield return Keys(); yield return new WaitForSeconds(0.12f);
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            Object.Destroy(rig); if(session!=null) Object.Destroy(session.gameObject);
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(scene.path.StartsWith("Assets/Scenes/"))
            {
                UnityEngine.SceneManagement.SceneManager.SetActiveScene(UnityEngine.SceneManagement.SceneManager.CreateScene("After energy test "+System.Guid.NewGuid().ToString("N")));
                yield return UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(scene);
            }
            foreach(var old in Object.FindObjectsByType<GameSession>())Object.Destroy(old.gameObject);
            input?.Dispose(); Time.timeScale = 1; yield return null;
        }
        private IEnumerator Keys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            yield return null; yield return new WaitForFixedUpdate(); yield return null;
            yield return new WaitForFixedUpdate(); yield return null;
        }
        private static void Float(Object target, string field, float value)
        {
            var data = new UnityEditor.SerializedObject(target); data.FindProperty(field).floatValue = value; data.ApplyModifiedPropertiesWithoutUndo();
        }
        [Test]
        public void RatesClampAndExhaustionHasRecoveryThreshold()
        {
            Assert.That(energy.Current, Is.EqualTo(100));
            energy.Tick(2, true); Assert.That(energy.Current, Is.EqualTo(60));
            energy.Tick(100, true); Assert.That(energy.Current, Is.Zero); Assert.That(energy.CanSprint, Is.False);
            energy.Tick(1, false); Assert.That(energy.Current, Is.EqualTo(8)); Assert.That(energy.CanSprint, Is.False);
            energy.Tick(1.5f, false); Assert.That(energy.Current, Is.EqualTo(20)); Assert.That(energy.CanSprint, Is.True);
            energy.Tick(100, false); Assert.That(energy.Current, Is.EqualTo(100));
        }
        [Test]
        public void RecoveryPickupAmountClampsAndRejectsInvalidValues()
        {
            Assert.That(energy.Restore(40), Is.False);
            energy.Tick(4, true); Assert.That(energy.Current, Is.EqualTo(20));
            Assert.That(energy.Restore(40), Is.True); Assert.That(energy.Current, Is.EqualTo(60));
            Assert.That(energy.Restore(500), Is.True); Assert.That(energy.Current, Is.EqualTo(100));
            Assert.That(energy.Restore(-1), Is.False); Assert.That(energy.Restore(float.NaN), Is.False);
            energy.Tick(-1, true); energy.Tick(float.NaN, true); Assert.That(energy.Current, Is.EqualTo(100));
        }
        [UnityTest]
        public IEnumerator EmptyEnergyStillAllowsWalkAndJumpWhileShiftHeld()
        {
            Float(energy, "sprintCostPerSecond", 1000); Float(energy, "recoveryPerSecond", 0);
            yield return Keys(Key.D, Key.LeftShift); yield return new WaitForSeconds(0.25f);
            Assert.That(energy.Current, Is.Zero);
            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity.x, Is.EqualTo(5).Within(0.1f));
            Assert.That(player.GetComponent<PlayerController2D>().IsRunning, Is.False);
            yield return Keys(Key.D, Key.LeftShift, Key.Space);
            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity.y, Is.GreaterThan(0));
        }
        [UnityTest]
        public IEnumerator RunningDrainsWalkingAndStandingRecoverPauseFreezes()
        {
            yield return Keys(Key.D, Key.LeftShift); yield return new WaitForSeconds(0.3f);
            float drained = energy.Current; Assert.That(drained, Is.LessThan(98));
            yield return Keys(Key.D); yield return new WaitForSeconds(0.2f);
            Assert.That(energy.Current, Is.GreaterThan(drained));
            yield return Keys(); float walking = energy.Current; yield return new WaitForSeconds(0.2f);
            Assert.That(energy.Current, Is.GreaterThan(walking));
            session.SetState(SessionState.Paused); float paused = energy.Current;
            yield return new WaitForSecondsRealtime(0.15f); Assert.That(energy.Current, Is.EqualTo(paused));
            session.SetState(SessionState.Playing);
        }
        [UnityTest]
        public IEnumerator SachetWaitsAtFullThenRestoresOnceWithoutScore()
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SachetCollectible.prefab");
            var item = Object.Instantiate(prefab, player.transform.position, Quaternion.identity, rig.transform);
            yield return new WaitForSeconds(0.12f); Assert.That(item.activeSelf, Is.True);
            energy.Tick(3, true); yield return new WaitForSeconds(0.12f);
            Assert.That(item.activeSelf, Is.False); Assert.That(energy.Current, Is.GreaterThanOrEqualTo(90));
            float recovered = energy.Current; yield return new WaitForSeconds(0.1f);
            Assert.That(energy.Current - recovered, Is.LessThan(2));
            Assert.That(session.Score, Is.Zero); Assert.That(session.Items, Is.Zero);
        }
        [UnityTest]
        public IEnumerator MilkHealsOneAndNeverExceedsThree()
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxHealingCollectible.prefab");
            var item = Object.Instantiate(prefab, player.transform.position, Quaternion.identity, rig.transform);
            yield return new WaitForSeconds(0.12f); Assert.That(item.activeSelf, Is.True);
            life.TakeDamage(new Vector2(-101, 0)); player.GetComponent<PlayerController2D>().Teleport(new Vector2(-100, 0.72f));
            yield return new WaitForSeconds(0.15f);
            Assert.That(session.Lives, Is.EqualTo(3)); Assert.That(item.activeSelf, Is.False);
            Assert.That(session.Heal(1), Is.False); Assert.That(session.Score, Is.Zero);
        }

        [UnityTest]
        public IEnumerator FishAwardsTenAndOneItemOnlyOnce()
        {
            var item=Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxCollectible.prefab"),player.transform.position,Quaternion.identity,rig.transform);
            yield return new WaitForSeconds(.15f);
            Assert.That(item.activeSelf,Is.False);Assert.That(session.Score,Is.EqualTo(10));Assert.That(session.Items,Is.EqualTo(1));
            yield return new WaitForSeconds(.1f);Assert.That(session.Score,Is.EqualTo(10));
        }
        [UnityTest]
        public IEnumerator ShiftWithoutHorizontalMotionAndClimbingRecoverEnergy()
        {
            energy.Tick(2,true);float before=energy.Current;
            yield return Keys(Key.LeftShift);yield return new WaitForSeconds(.15f);
            Assert.That(energy.Current,Is.GreaterThan(before));Assert.That(player.GetComponent<PlayerController2D>().IsRunning,Is.False);
            var ladder=new GameObject("Energy climb test");ladder.transform.SetParent(rig.transform);ladder.transform.position=player.transform.position;
            var shape=ladder.AddComponent<BoxCollider2D>();shape.size=new Vector2(2,12);shape.isTrigger=true;ladder.AddComponent<ClimbArea2D>();
            before=energy.Current;yield return Keys(Key.W,Key.LeftShift);yield return new WaitForSeconds(.15f);
            Assert.That(player.GetComponent<PlayerController2D>().IsClimbing,Is.True);
            Assert.That(energy.Current,Is.GreaterThan(before));
        }
        [UnityTest]
        public IEnumerator RespawnPreservesEnergyAndConsumedSachetStaysConsumed()
        {
            energy.Tick(4,true);
            var item=Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SachetCollectible.prefab"),player.transform.position,Quaternion.identity,rig.transform);
            yield return new WaitForSeconds(.12f);Assert.That(item.activeSelf,Is.False);
            float before=energy.Current;Assert.That(life.TakeDamage(player.transform.position+Vector3.left,true),Is.True);
            Assert.That(energy.Current,Is.EqualTo(before));Assert.That(item.activeSelf,Is.False);
            Assert.That(session.Score,Is.Zero);Assert.That(session.Items,Is.Zero);
        }
        [UnityTest]
        public IEnumerator HudEnergyBarTracksResourceAndKeepsThreeHearts()
        {
            var canvas=new GameObject("Energy test canvas",typeof(RectTransform),typeof(Canvas));canvas.transform.SetParent(rig.transform);
            var textObject=new GameObject("Score",typeof(RectTransform),typeof(UnityEngine.UI.Text));textObject.transform.SetParent(canvas.transform,false);
            var text=textObject.GetComponent<UnityEngine.UI.Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var hud=rig.AddComponent<CatAdventure.UI.HUDPresenter>();hud.Bind(session,text,null,null,energy);
            energy.Tick(2,true);
            var fill=canvas.transform.Find("Energy HUD card/Energy track/Energy fill").GetComponent<UnityEngine.UI.Image>();
            Assert.That(fill.rectTransform.anchorMax.x,Is.EqualTo(.6f).Within(.001f));
            var label=canvas.transform.Find("Energy HUD card/Energy label").GetComponent<UnityEngine.UI.Text>();
            Assert.That(label.text,Does.Contain("60 / 100"));
            Assert.That(canvas.GetComponentsInChildren<CatAdventure.UI.HeartGraphic>().Length,Is.EqualTo(3));
            Assert.That(text.text,Does.Contain("Pontos: 0"));yield return null;
        }
        [UnityTest]
        public IEnumerator DefinitiveSpritesAreTransparentPointFilteredAndMilkContainsOpaqueMilk()
        {
            foreach(string name in new[]{"Fish","Milk","Sachet"})
            {
                string path="Assets/Sprites/Collectibles/"+name+".png";
                var sprite=UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);Assert.That(sprite,Is.Not.Null);
                var importer=(UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path);
                Assert.That(importer.filterMode,Is.EqualTo(FilterMode.Point));Assert.That(importer.textureCompression,Is.EqualTo(UnityEditor.TextureImporterCompression.Uncompressed));
                Assert.That(importer.mipmapEnabled,Is.False);Assert.That(sprite.texture.GetPixels32()[0].a,Is.Zero);
            }
            var milk=UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Collectibles/Milk.png").texture;
            var center=milk.GetPixels32()[132*milk.width+154];
            Assert.That(center.a,Is.EqualTo(255),"The milk inside the bowl must not be transparent");
            Assert.That(center.r,Is.GreaterThan(220));Assert.That(center.g,Is.GreaterThan(220));Assert.That(center.b,Is.GreaterThan(220));
            foreach(string name in new[]{"SandboxCollectible","SandboxHealingCollectible","SachetCollectible"})
            {
                var item=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/"+name+".prefab");
                var shape=item.GetComponent<BoxCollider2D>();var visual=item.GetComponent<SpriteRenderer>();
                var expected=(Vector2)visual.sprite.bounds.size;if(visual.sprite.name=="Milk")expected.x*=.9f;
                Assert.That(shape.size,Is.EqualTo(expected));Assert.That(shape.offset,Is.EqualTo((Vector2)visual.sprite.bounds.center));
                Assert.That(item.transform.localRotation,Is.EqualTo(Quaternion.identity));Assert.That(visual.color,Is.EqualTo(Color.white));
            }
            yield return null;
        }
        [UnityTest]
        public IEnumerator AllScenesHaveEnergyAndAccessibleSachetsWithoutAlteringHealingPositions()
        {
            foreach(string name in new[]{"Sandbox/Sandbox","Campaign/Level01_Neighborhood","Campaign/Level02_Park","Campaign/Level03_Forest"})
            {
                yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Assets/Scenes/"+name+".unity");yield return new WaitForSeconds(.15f);
                var resource=Object.FindAnyObjectByType<PlayerEnergy>();Assert.That(resource,Is.Not.Null);Assert.That(resource.Maximum,Is.EqualTo(100));
                int packets=0,fish=0,milk=0;
                foreach(var item in Object.FindObjectsByType<CatAdventure.Collectibles.Collectible2D>())
                {
                    var data=new UnityEditor.SerializedObject(item);
                    var visual=item.GetComponent<SpriteRenderer>();var shape=item.GetComponent<BoxCollider2D>();
                    bool sachet=data.FindProperty("energyAmount").floatValue>0,heal=data.FindProperty("healingLives").intValue>0;
                    Assert.That(visual.sprite.name,Is.EqualTo(sachet?"Sachet":heal?"Milk":"Fish"));
                    var expectedSize=(Vector2)visual.bounds.size;if(heal)expectedSize.x*=.9f;
                    Assert.That(Vector2.Distance(shape.bounds.size,expectedSize),Is.LessThan(.005f),item.name+" visual/hitbox dimensions in XY");
                    Assert.That(Vector2.Distance(shape.bounds.center,visual.bounds.center),Is.LessThan(.005f),item.name+" visual/hitbox center in XY");
                    foreach(var terrain in Object.FindObjectsByType<Collider2D>())
                        if(!terrain.isTrigger&&terrain.attachedRigidbody==null)
                        {
                            var distance=shape.Distance(terrain);
                            Assert.That(distance.isValid&&distance.distance<-.005f,Is.False,item.name+" is inside "+terrain.name+"; distance="+distance.distance+" item="+shape.bounds+" terrain="+terrain.bounds);
                        }
                    if(sachet)
                    {
                        packets++;Assert.That(data.FindProperty("energyAmount").floatValue,Is.EqualTo(50));
                        Assert.That(data.FindProperty("points").intValue,Is.Zero);Assert.That(data.FindProperty("itemCount").intValue,Is.Zero);
                        foreach(var terrain in Object.FindObjectsByType<Collider2D>())
                            if(!terrain.isTrigger&&terrain.attachedRigidbody==null)
                                Assert.That(shape.bounds.Intersects(terrain.bounds),Is.False,item.name+" overlaps "+terrain.name);
                        // Explicit terrain scan avoids the pickup's own trigger in the raycast.
                        bool supported=false;
                        foreach(var terrain in Object.FindObjectsByType<Collider2D>())
                            if(!terrain.isTrigger&&terrain.attachedRigidbody==null&&terrain.bounds.min.x<item.transform.position.x&&terrain.bounds.max.x>item.transform.position.x&&terrain.bounds.max.y<shape.bounds.min.y&&shape.bounds.min.y-terrain.bounds.max.y<.15f)supported=true;
                        Assert.That(supported,Is.True,item.name+" must sit just above accessible ground");
                    }
                    else if(heal)milk++;else {fish++;Assert.That(data.FindProperty("points").intValue,Is.EqualTo(10));}
                }
                Assert.That(packets,Is.EqualTo(name.StartsWith("Campaign")?10:2));Assert.That(fish,Is.GreaterThan(0));Assert.That(milk,Is.GreaterThan(0));
                Assert.That(GameObject.Find("Energy HUD card"),Is.Not.Null);
            }
        }
    }
}
#endif
