using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TrueDevLife.Core
{
    public static class GameInput
    {
        const string PlayerKey = "TrueDevLife.Bindings.Player";
        const string MenuKey = "TrueDevLife.Bindings.Menu";
        public static event Action BindingsChanged;
        public static InputActionMap Menu { get; private set; }
        public static InputAction Pause => Menu?.FindAction("Pause");
        public static InputAction Advance => Menu?.FindAction("Advance");
        public static InputAction Skip => Menu?.FindAction("Skip");
        public static InputAction CinematicContinue => Menu?.FindAction("CinematicContinue");
        static int blockedThroughFrame = -1;
        public static bool IsSuppressed => Time.frameCount <= blockedThroughFrame;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Menu?.Dispose();
            Menu = null;
            blockedThroughFrame = -1;
            BindingsChanged = null;
        }

        public static void Initialize()
        {
            if (Menu != null) return;
            GameSettings.Initialize();
            Menu = new InputActionMap("GameMenus");
            var pause = Menu.AddAction("Pause", InputActionType.Button);
            pause.AddBinding("<Keyboard>/escape"); pause.AddBinding("<Gamepad>/start");
            var advance = Menu.AddAction("Advance", InputActionType.Button);
            advance.AddBinding("<Keyboard>/enter"); advance.AddBinding("<Gamepad>/buttonSouth");
            var skip = Menu.AddAction("Skip", InputActionType.Button);
            skip.AddBinding("<Keyboard>/tab"); skip.AddBinding("<Gamepad>/buttonNorth");
            var cinematicContinue = Menu.AddAction("CinematicContinue", InputActionType.Button);
            cinematicContinue.AddBinding("<Keyboard>/space");
            cinematicContinue.AddBinding("<Mouse>/leftButton");
            cinematicContinue.AddBinding("<Touchscreen>/primaryTouch/press");
            try
            {
                string player = PlayerPrefs.GetString(PlayerKey, "");
                string menu = PlayerPrefs.GetString(MenuKey, "");
                if (!string.IsNullOrEmpty(player) && InputSystem.actions != null)
                    InputSystem.actions.LoadBindingOverridesFromJson(player);
                if (!string.IsNullOrEmpty(menu)) Menu.LoadBindingOverridesFromJson(menu);
            }
            catch (ArgumentException exception)
            { Debug.LogWarning("Mapeamento salvo inválido; usando teclas disponíveis. " + exception.Message); }
            Menu.Enable();
        }

        public static void SuppressThisFrame() => blockedThroughFrame = Time.frameCount + 1;

        public static void SaveBindings()
        {
            if (InputSystem.actions != null)
                PlayerPrefs.SetString(PlayerKey, InputSystem.actions.SaveBindingOverridesAsJson());
            PlayerPrefs.SetString(MenuKey, Menu.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
            SuppressThisFrame();
            BindingsChanged?.Invoke();
        }

        public static void ResetBindings()
        {
            InputSystem.actions?.RemoveAllBindingOverrides();
            Menu.RemoveAllBindingOverrides();
            SaveBindings();
        }

        public static string Display(InputAction action, int index = 0)
        {
            if (action == null || index < 0) return "—";
            return action.bindings[index].effectivePath.ToLowerInvariant() switch
            {
                "<keyboard>/space" => "ESPAÇO", "<keyboard>/enter" => "ENTER", "<keyboard>/escape" => "ESC",
                "<keyboard>/leftarrow" => "SETA ESQ.", "<keyboard>/rightarrow" => "SETA DIR.",
                _ => action.GetBindingDisplayString(index).ToUpperInvariant()
            };
        }
    }
}
