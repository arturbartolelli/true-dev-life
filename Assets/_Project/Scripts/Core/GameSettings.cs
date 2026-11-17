using System;
using UnityEngine;

namespace TrueDevLife.Core
{
    /// <summary>Preferências independentes do progresso da campanha.</summary>
    public static class GameSettings
    {
        const string Prefix = "TrueDevLife.Settings.";
        public static event Action Changed;
        public static float MusicVolume { get; private set; }
        public static float EffectsVolume { get; private set; }
        public static float TextSpeed { get; private set; }
        public static bool ConfirmationIcons { get; private set; }
        public static bool AllowDialogueSkip { get; private set; }
        public static bool ColorblindPalette { get; private set; }
        public static bool HighContrast { get; private set; }
        public static bool InstantText { get; private set; }
        public static bool DialogueBeeps { get; private set; }
        public static bool FinalTicks { get; private set; }
        static bool initialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { initialized = false; Changed = null; }

        public static void Initialize()
        {
            if (initialized) return;
            initialized = true;
            MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(Prefix + "Music", .55f));
            EffectsVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(Prefix + "Effects", .7f));
            TextSpeed = Mathf.Clamp(PlayerPrefs.GetFloat(Prefix + "TextSpeed", 1f), .25f, 3f);
            ConfirmationIcons = PlayerPrefs.GetInt(Prefix + "Icons", 1) != 0;
            AllowDialogueSkip = PlayerPrefs.GetInt(Prefix + "Skip", 1) != 0;
            ColorblindPalette = PlayerPrefs.GetInt(Prefix + "ColorblindPalette", 0) != 0;
            HighContrast = PlayerPrefs.GetInt(Prefix + "HighContrast", 0) != 0;
            InstantText = PlayerPrefs.GetInt(Prefix + "InstantText", 0) != 0;
            DialogueBeeps = PlayerPrefs.GetInt(Prefix + "DialogueBeeps", 1) != 0;
            FinalTicks = PlayerPrefs.GetInt(Prefix + "FinalTicks", 1) != 0;
            if (PlayerPrefs.HasKey(Prefix + "Width"))
                ApplyVideo(PlayerPrefs.GetInt(Prefix + "Width", 1280),
                    PlayerPrefs.GetInt(Prefix + "Height", 720),
                    PlayerPrefs.GetInt(Prefix + "Fullscreen", 1) != 0, false);
        }

        public static void SetMusic(float value) { MusicVolume = Mathf.Clamp01(value); Save(); }
        public static void SetEffects(float value) { EffectsVolume = Mathf.Clamp01(value); Save(); }
        public static void SetTextSpeed(float value) { TextSpeed = Mathf.Clamp(value, .25f, 3f); Save(); }
        public static void SetIcons(bool value) { ConfirmationIcons = value; Save(); }
        public static void SetDialogueSkip(bool value) { AllowDialogueSkip = value; Save(); }
        public static void SetColorblindPalette(bool value) { ColorblindPalette = value; Save(); }
        public static void SetHighContrast(bool value) { HighContrast = value; Save(); }
        public static void SetInstantText(bool value) { InstantText = value; Save(); }
        public static void SetDialogueBeeps(bool value) { DialogueBeeps = value; Save(); }
        public static void SetFinalTicks(bool value) { FinalTicks = value; Save(); }

        public static void ApplyVideo(int width, int height, bool fullscreen, bool save = true)
        {
            if (width < 640 || height < 360) return;
#if !UNITY_EDITOR
            Screen.SetResolution(width, height, fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
#endif
            if (!save) return;
            PlayerPrefs.SetInt(Prefix + "Width", width);
            PlayerPrefs.SetInt(Prefix + "Height", height);
            PlayerPrefs.SetInt(Prefix + "Fullscreen", fullscreen ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        static void Save()
        {
            PlayerPrefs.SetFloat(Prefix + "Music", MusicVolume);
            PlayerPrefs.SetFloat(Prefix + "Effects", EffectsVolume);
            PlayerPrefs.SetFloat(Prefix + "TextSpeed", TextSpeed);
            PlayerPrefs.SetInt(Prefix + "Icons", ConfirmationIcons ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "Skip", AllowDialogueSkip ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "ColorblindPalette", ColorblindPalette ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "HighContrast", HighContrast ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "InstantText", InstantText ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "DialogueBeeps", DialogueBeeps ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "FinalTicks", FinalTicks ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }
}
