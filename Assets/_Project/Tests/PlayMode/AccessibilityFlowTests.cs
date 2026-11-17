using System.Collections;
using System.Collections.Generic;
using TMPro;
using NUnit.Framework;
using TrueDevLife.Core;
using TrueDevLife.UI;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace TrueDevLife.Tests
{
    public class AccessibilityFlowTests
    {
        bool oldPalette, oldTicks, hadProgress;
        string oldProgress;
        readonly Dictionary<string, int?> saved = new();

        [UnitySetUp]
        public IEnumerator Setup()
        {
            hadProgress = PlayerPrefs.HasKey(ProgressSave.SceneKey);
            oldProgress = PlayerPrefs.GetString(ProgressSave.SceneKey);
            GameSettings.Initialize();
            oldPalette = GameSettings.ColorblindPalette;
            oldTicks = GameSettings.FinalTicks;
            foreach (var key in new[] { "ColorblindPalette", "FinalTicks" })
            {
                string name = "TrueDevLife.Settings." + key;
                saved[name] = PlayerPrefs.HasKey(name) ? PlayerPrefs.GetInt(name) : (int?)null;
            }
            GameSettings.SetColorblindPalette(false);
            SceneManager.LoadScene("MainMenu"); yield return null; yield return null;
            GameMenus.Ensure().ShowMainMenu(); yield return null;
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            GameSettings.SetColorblindPalette(oldPalette);
            GameSettings.SetFinalTicks(oldTicks);
            foreach (var item in saved)
                if (item.Value.HasValue) PlayerPrefs.SetInt(item.Key, item.Value.Value);
                else PlayerPrefs.DeleteKey(item.Key);
            PlayerPrefs.Save();
            Time.timeScale = 1;
            SceneManager.LoadScene("MainMenu"); yield return null;
            if (hadProgress) PlayerPrefs.SetString(ProgressSave.SceneKey, oldProgress);
            else PlayerPrefs.DeleteKey(ProgressSave.SceneKey);
            PlayerPrefs.Save();
        }

        [UnityTest]
        public IEnumerator Palette_ChangesWorldVolumeAndExistingPanels_AndRestores()
        {
            SceneManager.LoadScene("Level1"); yield return null; yield return null;
            var panels = Object.FindObjectsByType<PixelPanel>(FindObjectsSortMode.None);
            Assert.IsNotEmpty(panels);
            Color original = panels[0].Fill;
            var filter = Camera.main.GetComponent<AccessibilityColorFilter>();
            Assert.NotNull(filter);
            var volume = filter.GetComponentInChildren<Volume>();
            Assert.NotNull(volume);
            GameSettings.SetColorblindPalette(true); yield return null;
            Assert.AreEqual(1, volume.weight);
            Assert.IsTrue(Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing);
            Assert.AreNotEqual(original, panels[0].Fill);
            Assert.IsTrue(volume.sharedProfile.TryGet<ChannelMixer>(out _));
            GameSettings.SetColorblindPalette(false); yield return null;
            Assert.AreEqual(0, volume.weight);
            Assert.AreEqual(original, panels[0].Fill);
        }

        [UnityTest]
        public IEnumerator Ticks_AreOnlyInAccessibility_AndSaveTheirPreference()
        {
            yield return Activate("CONFIGURAÇÕES"); yield return Activate("ÁUDIO");
            foreach (var button in Object.FindObjectsByType<Button>(FindObjectsSortMode.None))
                Assert.IsFalse(button.name.Contains("TIQUE-TAQUE"));
            yield return Activate("VOLTAR"); yield return Activate("ACESSIBILIDADE");
            Assert.IsFalse(HasText("CLIQUES DO MOUSE"));
            yield return Activate("MAIS OPÇÕES");
            var title = GameObject.Find("ACESSIBILIDADE").transform;
            // Os dois toggles são filhos diretos da página: diálogo e relógio.
            Button ticks = null;
            foreach (var button in title.GetComponentsInChildren<Button>())
                if (button.name == "ATIVADO" || button.name == "DESATIVADO")
                    if (ticks == null || button.GetComponent<RectTransform>().anchoredPosition.y <
                        ticks.GetComponent<RectTransform>().anchoredPosition.y) ticks = button;
            Assert.NotNull(ticks);
            bool before = GameSettings.FinalTicks;
            yield return Activate(ticks);
            Assert.AreEqual(!before, GameSettings.FinalTicks);
            Assert.AreEqual(before ? 0 : 1, PlayerPrefs.GetInt("TrueDevLife.Settings.FinalTicks"));
        }

        IEnumerator Activate(string name) => Activate(FindButton(name));
        IEnumerator Activate(Button button)
        {
            Assert.NotNull(button);
            button.onClick.Invoke();
            yield return null;
        }

        static bool HasText(string value)
        {
            foreach (var text in Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None))
                if (text.text == value) return true;
            return false;
        }

        static Button FindButton(string name)
        {
            foreach (var button in Object.FindObjectsByType<Button>(FindObjectsSortMode.None))
                if (button.name == name && button.interactable) return button;
            return null;
        }
    }
}
