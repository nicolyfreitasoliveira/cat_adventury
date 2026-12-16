#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using CatAdventure.Core;
using CatAdventure.Levels;
using CatAdventure.Player;
using CatAdventure.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace CatAdventure.Tests
{
    public sealed class MenuPresentationTests
    {
        private InputTestContext input;private Keyboard keyboard;
        private static Button Button(string name)=>Object.FindObjectsByType<Button>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(b=>b.name==name);
        private static GameSession Session=>Object.FindAnyObjectByType<GameSession>();
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1;foreach(var old in Object.FindObjectsByType<GameSession>())Object.Destroy(old.gameObject);yield return null;
            input=new InputTestContext();keyboard=InputSystem.AddDevice<Keyboard>("Menu test keyboard");
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);
            var scene=SceneManager.GetActiveScene();
            if(scene.path.StartsWith("Assets/Scenes/"))
            {SceneManager.SetActiveScene(SceneManager.CreateScene("After menu "+Guid.NewGuid()));yield return SceneManager.UnloadSceneAsync(scene);}
            foreach(var old in Object.FindObjectsByType<GameSession>())Object.Destroy(old.gameObject);
            input?.Dispose();yield return null;
        }
        private static IEnumerator Load(string path)
        {yield return SceneManager.LoadSceneAsync("Assets/Scenes/"+path+".unity");yield return null;yield return null;}
        private IEnumerator Pause()
        {
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Escape));yield return null;yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
            Assert.That(Session.State,Is.EqualTo(SessionState.Paused));Assert.That(Time.timeScale,Is.Zero);
        }
        private static IEnumerator UntilScene(string name)
        {
            float deadline=Time.realtimeSinceStartup+15;
            while(SceneManager.GetActiveScene().name!=name&&Time.realtimeSinceStartup<deadline)yield return null;
            yield return null;yield return null;Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo(name));
        }
        [UnityTest] public IEnumerator MainMenuIsLayeredLocalizedAndAdventureButtonKeepsItsEvent()
        {
            yield return Load("MainMenu");
            Assert.That(Object.FindObjectsByType<Button>().Length,Is.EqualTo(6));
            Assert.That(Object.FindObjectsByType<Text>().Any(t=>t.text.Contains("Prototipo")||t.text.Contains("Protótipo")),Is.False);
            Assert.That(Button("Sandbox de mecanicas").GetComponentInChildren<Text>().text,Is.EqualTo("Sandbox de mecânicas"));
            Assert.That(Button("Musica +").GetComponentInChildren<Text>().text,Is.EqualTo("Música +"));
            Assert.That(GameObject.Find("CAT ADVENTURE title").GetComponent<Image>().sprite,Is.Not.Null);
            Assert.That(Object.FindObjectsByType<Image>().Count(i=>i.sprite!=null),Is.GreaterThan(10));
            var scaler=GameObject.Find("Main Menu Canvas").GetComponent<CanvasScaler>();Assert.That(scaler.referenceResolution,Is.EqualTo(new Vector2(1920,1080)));
            Button("Iniciar aventura").onClick.Invoke();yield return UntilScene("Level01_Neighborhood");
            Assert.That(Session.State,Is.EqualTo(SessionState.Playing));Assert.That(Session.Lives,Is.EqualTo(3));
        }
        [UnityTest] public IEnumerator SandboxPauseReturnsToMainMenu()
        {
            yield return Load("MainMenu");
            Button("Sandbox de mecanicas").onClick.Invoke();
            yield return UntilScene("Sandbox");
            yield return Pause();
            Button("Menu inicial").onClick.Invoke();
            yield return UntilScene("MainMenu");
            Assert.That(Session.State, Is.EqualTo(SessionState.Menu));
            Assert.That(Button("Iniciar aventura").interactable, Is.True);
        }
        [UnityTest] public IEnumerator MainMenuSandboxAndAllFourVolumeButtonsWork()
        {
            yield return Load("MainMenu");
            foreach(string name in new[]{"Musica +","Musica -","Efeitos +","Efeitos -"})
            {
                bool music=name.StartsWith("Musica");float before=music?Session.MusicVolume:Session.EffectsVolume;
                Button(name).onClick.Invoke();float value=music?Session.MusicVolume:Session.EffectsVolume;
                Assert.That(value,Is.EqualTo(before+(name.EndsWith("+")?.1f:-.1f)).Within(.001f));
                Assert.That(GameObject.Find("Main menu volume percentages").GetComponent<Text>().text,Does.Contain($"{value:P0}"));
            }
            Button("Sandbox de mecanicas").onClick.Invoke();yield return UntilScene("Sandbox");Assert.That(Session.State,Is.EqualTo(SessionState.Playing));
        }
        [UnityTest] public IEnumerator PauseReusesButtonsKeepsHudLiveAndResumesInAllPhases()
        {
            foreach(string scene in new[]{"Level01_Neighborhood","Level02_Park","Level03_Forest"})
            {
                yield return Load("Campaign/"+scene);Session.NewGame();yield return null;
                Session.Collect(30,3);var flow=Object.FindAnyObjectByType<LevelFlowController>();
                var resume=Button("Continuar");yield return Pause();Canvas.ForceUpdateCanvases();
                var pause=GameObject.Find("Pause Menu Canvas");Assert.That(pause,Is.Not.Null);
                Assert.That(pause.GetComponentsInChildren<Button>().Length,Is.EqualTo(7));Assert.That(Button("Continuar"),Is.SameAs(resume));
                Assert.That(Object.FindAnyObjectByType<PlayerController2D>().GetComponent<Rigidbody2D>().simulated,Is.False);
                Assert.That(GameObject.Find("Score HUD card").activeInHierarchy,Is.True);
                Assert.That(Object.FindObjectsByType<Text>().Any(t=>t.text=="Pontos: 30     Itens: 3"),Is.True);
                Assert.That(Object.FindObjectsByType<HeartGraphic>().Length,Is.EqualTo(3));
                Assert.That(GameObject.Find("Energy fill").activeInHierarchy,Is.True);
                foreach(string name in new[]{"Musica +","Musica -","Efeitos +","Efeitos -"})
                {
                    var audio=Object.FindAnyObjectByType<GameAudio>();bool music=name.StartsWith("Musica");float before=music?audio.MusicVolume:audio.EffectsVolume;
                    Button(name).onClick.Invoke();float value=music?audio.MusicVolume:audio.EffectsVolume;
                    Assert.That(value,Is.EqualTo(before+(name.EndsWith("+")?.1f:-.1f)).Within(.001f));
                    Assert.That(GameObject.Find("Pause volume percentages").GetComponent<Text>().text,Does.StartWith("Música:"));
                    Assert.That(GameObject.Find("Pause volume percentages").GetComponent<Text>().text,Does.Contain($"{value:P0}"));
                }
                resume.onClick.Invoke();yield return null;
                Assert.That(Session.State,Is.EqualTo(SessionState.Playing));Assert.That(Time.timeScale,Is.EqualTo(1));
                Assert.That(Object.FindAnyObjectByType<PlayerController2D>().GetComponent<Rigidbody2D>().simulated,Is.True);
                Assert.That(Button("Menu inicial").GetComponent<Image>().sprite,Is.Null,"Legacy appearance must be restored.");
            }
        }
        [UnityTest] public IEnumerator PauseRestartAndReturnToMainMenuKeepExistingFlowAndVolumes()
        {
            yield return Load("Campaign/Level02_Park");Session.NewGame();yield return null;
            yield return Pause();Button("Efeitos -").onClick.Invoke();float volume=Session.EffectsVolume;
            var old=Object.FindAnyObjectByType<LevelFlowController>();Button("Reiniciar fase").onClick.Invoke();
            float deadline=Time.realtimeSinceStartup+15;
            while((Object.FindAnyObjectByType<LevelFlowController>()==old||Object.FindAnyObjectByType<LevelFlowController>()==null)&&Time.realtimeSinceStartup<deadline)yield return null;
            yield return null;Assert.That(Object.FindAnyObjectByType<LevelFlowController>(),Is.Not.SameAs(old));
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("Level02_Park"));Assert.That(Session.EffectsVolume,Is.EqualTo(volume).Within(.001f));
            yield return Pause();Button("Menu inicial").onClick.Invoke();yield return UntilScene("MainMenu");
            Assert.That(Session.State,Is.EqualTo(SessionState.Menu));Assert.That(Session.EffectsVolume,Is.EqualTo(volume).Within(.001f));
        }
        [UnityTest] public IEnumerator LeavingPauseRestoresLegacyVictoryAndGameOverPresentation()
        {
            yield return Load("Campaign/Level03_Forest");Session.NewGame();yield return null;
            var menu=Button("Menu inicial");var rect=menu.GetComponent<RectTransform>();var size=rect.sizeDelta;var position=rect.anchoredPosition;
            var color=menu.GetComponent<Image>().color;var fontStyle=menu.GetComponentInChildren<Text>().fontStyle;
            yield return Pause();Session.SetState(SessionState.Victory);yield return null;
            Assert.That(rect.sizeDelta,Is.EqualTo(size));Assert.That(rect.anchoredPosition,Is.EqualTo(position));
            Assert.That(menu.GetComponent<Image>().sprite,Is.Null);Assert.That(menu.GetComponent<Image>().color,Is.EqualTo(color));
            Assert.That(menu.GetComponentInChildren<Text>().fontStyle,Is.EqualTo(fontStyle));
            Assert.That(Object.FindObjectsByType<Text>().Any(t=>t.text=="Lar, doce lar!\nVocê encontrou o caminho de volta para casa!"),Is.True);
            Assert.That(GameObject.Find("Pause Menu Canvas"),Is.Null);
            Session.SetState(SessionState.GameOver);yield return null;
            Assert.That(Object.FindObjectsByType<Text>().Any(t=>t.text=="Game Over"),Is.True);
            Assert.That(menu.GetComponent<Image>().sprite,Is.Null);Assert.That(Button("Musica +").GetComponentInChildren<Text>().text,Is.EqualTo("Musica +"));
        }
        [Test] public void MenuSpritesKeepPointFilteringAndSlicedBorders()
        {
            foreach(string name in new[]{"Sky","Title","GoldPaw","Paw","CloudLarge","CloudSmall","CloudHigh","CloudBank","Button","Panel"})
            {
                var sprite=MenuTheme.Sprite(name);Assert.That(sprite,Is.Not.Null,name);Assert.That(sprite.texture.filterMode,Is.EqualTo(FilterMode.Point));
                var importer=(UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(UnityEditor.AssetDatabase.GetAssetPath(sprite));
                Assert.That(importer.textureCompression,Is.EqualTo(UnityEditor.TextureImporterCompression.Uncompressed));Assert.That(importer.mipmapEnabled,Is.False);
                if(name=="Button"||name=="Panel")Assert.That(sprite.border.x,Is.GreaterThan(0));
            }
        }
        [UnityTest] public IEnumerator MenuViewportFitsFourCommonAspectRatiosWithoutStretching()
        {
            yield return Load("MainMenu");
            var bank=GameObject.Find("Bottom clouds").GetComponent<RectTransform>();
            Assert.That(bank.pivot,Is.EqualTo(new Vector2(.5f,0)));Assert.That(bank.anchorMin.y,Is.Zero);Assert.That(bank.anchorMax.y,Is.Zero);
            Assert.That(bank.GetComponent<AspectRatioFitter>().aspectMode,Is.EqualTo(AspectRatioFitter.AspectMode.WidthControlsHeight));
            var parent=new GameObject("Test viewport",typeof(RectTransform));
            foreach(var size in new[]{new Vector2(1920,1080),new Vector2(1280,720),new Vector2(1280,1024),new Vector2(2560,1080)})
            {
                parent.GetComponent<RectTransform>().sizeDelta=size;var layout=MenuTheme.Layout(parent.transform);
                layout.GetComponent<MenuViewport>().Fit();float scale=layout.localScale.x;
                Assert.That(layout.localScale.y,Is.EqualTo(scale));Assert.That(1920*scale,Is.LessThanOrEqualTo(size.x+.01f));Assert.That(1080*scale,Is.LessThanOrEqualTo(size.y+.01f));
                Object.DestroyImmediate(layout.gameObject);
            }
            Object.Destroy(parent);
        }
    }
}
#endif
