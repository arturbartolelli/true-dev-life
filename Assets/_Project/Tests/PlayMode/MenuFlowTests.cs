using System.Collections;
using NUnit.Framework;
using TrueDevLife.Core;
using TrueDevLife.Player;
using TrueDevLife.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace TrueDevLife.Tests
{
    /// <summary>Testes de integração reais: executá-los na aba PlayMode do Unity Test Runner.</summary>
    public class MenuFlowTests
    {
        bool hadSave;
        string savedScene;
        [SetUp]
        public void RememberProgress()
        {
            hadSave = PlayerPrefs.HasKey(ProgressSave.SceneKey);
            savedScene = PlayerPrefs.GetString(ProgressSave.SceneKey);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
            yield return null;
            if (hadSave) PlayerPrefs.SetString(ProgressSave.SceneKey, savedScene);
            else PlayerPrefs.DeleteKey(ProgressSave.SceneKey);
            PlayerPrefs.Save();
            GameMenus.Ensure().ShowMainMenu();
        }

        [UnityTest]
        public IEnumerator PauseSettingsBack_KeepsClockFrozenUntilContinue()
        {
            SceneManager.LoadScene("Level1"); yield return null; yield return null;
            var timer = LevelTimer.Current;
            GameMenus.Ensure().ShowPause();
            float remaining = timer.TimeRemaining;
            Click("CONFIGURAÇÕES");
            Click("ÁUDIO");
            foreach (var slider in Object.FindObjectsByType<Slider>(FindObjectsSortMode.None))
            {
                slider.SetValueWithoutNotify(.5f);
                Canvas.ForceUpdateCanvases();
                float trackWidth = ((RectTransform)slider.fillRect.parent).rect.width;
                Assert.AreEqual(trackWidth / 2, slider.fillRect.rect.width, .1f,
                    "O preenchimento do slider deve caber na trilha.");
            }
            yield return new WaitForSecondsRealtime(.15f);
            Assert.AreEqual(remaining, timer.TimeRemaining, .001f);
            Click("VOLTAR"); Click("VOLTAR");
            Assert.AreEqual(0f, Time.timeScale);
            Click("CONTINUAR"); yield return null;
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(GameMenus.BlocksGameplay);
        }

        [UnityTest]
        public IEnumerator Completion_WaitsForContinue_AndIgnoresRepeatedPortalContact()
        {
            SceneManager.LoadScene("Level1"); yield return null; yield return null;
            LevelStatistics.RecordEnemy(); LevelStatistics.RecordEnemy();
            LevelFlow.CompleteLevel(); LevelFlow.CompleteLevel();
            yield return new WaitForSecondsRealtime(.1f);
            Assert.AreEqual("Level1", SceneManager.GetActiveScene().name);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.AreEqual(2, LevelStatistics.EnemiesDefeated);
            Assert.IsNotNull(GameObject.Find("FASE CONCLUÍDA!"));
            Click("CONTINUAR"); yield return null;
            Assert.AreEqual("Story_Estagio", SceneManager.GetActiveScene().name);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator Timeout_ShowsFailureThenReloadsUsingUnscaledTime()
        {
            SceneManager.LoadScene("Level1"); yield return null; yield return null;
            var original = LevelTimer.Current;
            LevelFlow.RestartLevel(RestartReason.Timeout);
            Assert.IsNotNull(GameObject.Find("TIMEOUT ERROR"));
            Assert.AreEqual(0f, Time.timeScale);
            yield return new WaitForSecondsRealtime(1.6f);
            Assert.AreEqual("Level1", SceneManager.GetActiveScene().name);
            Assert.AreNotSame(original, LevelTimer.Current);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator CreditsScene_DoesNotReplaceTheSavedCampaignScene()
        {
            SceneManager.LoadScene("FinalRun"); yield return null;
            SceneManager.LoadScene("Credits"); yield return null;
            Assert.AreEqual("FinalRun", GameSave.SavedScene);
            Assert.IsNotNull(GameObject.Find("RECURSOS E LICENÇAS"));
            Click("VOLTAR"); yield return null;
            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator FinalPortals_OpenBothEndings_AndContinueSkipsToCredits()
        {
            foreach (var (portalName, nextScene) in new[]
                { ("Portal CLT", "EndingBad"), ("Portal Fazenda", "EndingGood") })
            {
                SceneManager.LoadScene("FinalRun");
                yield return null;
                yield return null;
                var player = Object.FindAnyObjectByType<PlayerController>();
                var portal = GameObject.Find(portalName);
                var body = player.GetComponent<Rigidbody2D>();
                body.position = portal.transform.position;
                yield return new WaitForFixedUpdate();
                yield return null;
                yield return null;
                Assert.AreEqual(nextScene, SceneManager.GetActiveScene().name);

                yield return new WaitForSecondsRealtime(.4f);
                Click("CONTINUAR");
                yield return null;
                yield return null;
                Assert.AreEqual("Credits", SceneManager.GetActiveScene().name);
            }
        }

        [UnityTest]
        public IEnumerator TransitionBeforeFinalRun_ContinuesAutomatically()
        {
            SceneManager.LoadScene("Story_Escolha");
            yield return null;
            yield return new WaitForSecondsRealtime(10.15f);
            Assert.AreEqual("FinalRun", SceneManager.GetActiveScene().name);
        }

        static void Click(string name)
        {
            foreach (var button in Object.FindObjectsByType<Button>(FindObjectsSortMode.None))
                if (button.name == name && button.interactable) { button.onClick.Invoke(); return; }
            Assert.Fail("Botão ativo não encontrado: " + name);
        }
    }
}
