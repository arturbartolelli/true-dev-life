using System.Collections;
using NUnit.Framework;
using TrueDevLife.Core;
using TrueDevLife.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace TrueDevLife.Tests
{
    public class RebindFlowTests
    {
        Keyboard keyboard;
        string assetOverrides, menuOverrides, storedPlayer, storedMenu;
        bool hadPlayer, hadMenu;
        bool hadSave;
        string savedScene;
        const string PlayerKey = "TrueDevLife.Bindings.Player";
        const string MenuKey = "TrueDevLife.Bindings.Menu";

        [UnitySetUp]
        public IEnumerator Setup()
        {
            hadSave = PlayerPrefs.HasKey(ProgressSave.SceneKey);
            savedScene = PlayerPrefs.GetString(ProgressSave.SceneKey);
            SceneManager.LoadScene("MainMenu"); yield return null; yield return null;
            GameInput.Initialize();
            assetOverrides = InputSystem.actions.SaveBindingOverridesAsJson();
            menuOverrides = GameInput.Menu.SaveBindingOverridesAsJson();
            hadPlayer = PlayerPrefs.HasKey(PlayerKey); hadMenu = PlayerPrefs.HasKey(MenuKey);
            storedPlayer = PlayerPrefs.GetString(PlayerKey); storedMenu = PlayerPrefs.GetString(MenuKey);
            GameInput.ResetBindings();
            keyboard = InputSystem.AddDevice<Keyboard>();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            // Fecha qualquer captura pendente antes de restaurar o asset.
            SceneManager.LoadScene("Level1"); yield return null;
            InputSystem.actions.LoadBindingOverridesFromJson(assetOverrides);
            GameInput.Menu.LoadBindingOverridesFromJson(menuOverrides);
            if (hadPlayer) PlayerPrefs.SetString(PlayerKey, storedPlayer); else PlayerPrefs.DeleteKey(PlayerKey);
            if (hadMenu) PlayerPrefs.SetString(MenuKey, storedMenu); else PlayerPrefs.DeleteKey(MenuKey);
            PlayerPrefs.Save();
            if (keyboard != null) InputSystem.RemoveDevice(keyboard);
            SceneManager.LoadScene("MainMenu"); yield return null;
            if (hadSave) PlayerPrefs.SetString(ProgressSave.SceneKey, savedScene);
            else PlayerPrefs.DeleteKey(ProgressSave.SceneKey);
            PlayerPrefs.Save();
            GameMenus.Ensure().ShowMainMenu();
        }

        [UnityTest]
        public IEnumerator JumpRebind_PersistsTheCapturedKey_AndRejectsDuplicate()
        {
            Click("CONTROLES"); Click("ESPAÇO");
            yield return null; yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.V));
            yield return new WaitForSecondsRealtime(.25f);
            var jump = InputSystem.actions.FindAction("Player/Jump", true);
            Assert.AreEqual("<keyboard>/v", jump.bindings[0].effectivePath.ToLowerInvariant());
            Assert.IsTrue(PlayerPrefs.GetString(PlayerKey).ToLowerInvariant().Contains("<keyboard>/v"));

            InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return null;
            Click("V"); yield return null; yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.A));
            yield return new WaitForSecondsRealtime(.25f);
            Assert.AreEqual("<keyboard>/v", jump.bindings[0].effectivePath.ToLowerInvariant(),
                "A já movimenta para a esquerda; o remapeamento anterior deve ser mantido.");
        }

        static void Click(string name)
        {
            foreach (var button in Object.FindObjectsByType<Button>(FindObjectsSortMode.None))
                if (button.name == name && button.interactable) { button.onClick.Invoke(); return; }
            Assert.Fail("Botão ativo não encontrado: " + name);
        }
    }
}
