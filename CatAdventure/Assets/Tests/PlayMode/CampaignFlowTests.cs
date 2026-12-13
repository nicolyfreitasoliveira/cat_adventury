#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using CatAdventure.Core;
using CatAdventure.Levels;
using CatAdventure.Player;
using CatAdventure.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CatAdventure.Tests
{
    public sealed class CampaignFlowTests
    {
        private static readonly string[] Levels = {
            "Level01_Neighborhood", "Level02_Park", "Level03_Forest"
        };

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            foreach (var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            Time.timeScale = 1;
            yield return null;
            yield return SceneManager.LoadSceneAsync(MainMenuUI.ScenePath);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            var previous = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("After campaign test"));
            yield return SceneManager.UnloadSceneAsync(previous);
            foreach (var session in Object.FindObjectsByType<GameSession>()) Object.Destroy(session.gameObject);
            Time.timeScale = 1;
            yield return null;
        }

        private static IEnumerator Loaded(string name)
        {
            float deadline = Time.realtimeSinceStartup + 15;
            while (SceneManager.GetActiveScene().name != name)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline));
                yield return null;
            }
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator MainMenuCampaignCarriesScoreAndWinsOnlyAfterThirdExit()
        {
            Assert.That(Object.FindAnyObjectByType<GameSession>().State, Is.EqualTo(SessionState.Menu));
            Object.FindObjectsByType<Button>().Single(b => b.name == "Efeitos -").onClick.Invoke();
            Object.FindObjectsByType<Button>().Single(b => b.name == "Iniciar aventura").onClick.Invoke();
            yield return Loaded(Levels[0]);
            var session = Object.FindAnyObjectByType<GameSession>();
            Assert.That(Object.FindAnyObjectByType<GameAudio>().EffectsVolume, Is.EqualTo(.5f).Within(.01f));
            for (int i = 0; i < Levels.Length; i++)
            {
                var flow = Object.FindAnyObjectByType<LevelFlowController>();
                Assert.That(session.State, Is.EqualTo(SessionState.Playing));
                Assert.That(flow.Session, Is.SameAs(session));
                Assert.That(Object.FindObjectsByType<GameSession>().Length, Is.EqualTo(1));
                Assert.That(Object.FindObjectsByType<AirPatrolEnemy2D>().Length, Is.EqualTo(i == 0 ? 1 : 4));
                session.Collect(10, 1);
                flow.CompleteLevel();
                if (i < 2) yield return Loaded(Levels[i + 1]);
            }
            Assert.That(session.State, Is.EqualTo(SessionState.Victory));
            Assert.That(session.Score, Is.EqualTo(30));
            Object.FindAnyObjectByType<LevelFlowController>().ReturnToMenu();
            yield return Loaded("MainMenu");
            Assert.That(session.State, Is.EqualTo(SessionState.Menu));
        }

        [UnityTest]
        public IEnumerator SandboxEntryAndAirPatrolRemainFunctional()
        {
            Object.FindObjectsByType<Button>().Single(b => b.name == "Sandbox de mecanicas").onClick.Invoke();
            yield return Loaded("Sandbox");
            Assert.That(Object.FindAnyObjectByType<GameSession>().State, Is.EqualTo(SessionState.Playing));
            var bee = Object.FindAnyObjectByType<AirPatrolEnemy2D>();
            Vector3 initial = bee.transform.position;
            yield return new WaitForSeconds(.3f);
            Assert.That(bee.transform.position.x, Is.GreaterThan(initial.x));
            Assert.That(bee.transform.position.y, Is.EqualTo(initial.y).Within(.01f));
        }
    }
}
#endif
