using System;
using System.Collections.Generic;
using TMPro;
using TrueDevLife.Audio;
using TrueDevLife.Core;
using TrueDevLife.Narrative;
using UnityEngine;

namespace TrueDevLife.UI
{
    public sealed partial class GameMenus
    {
        bool draftFullscreen;
        readonly List<Vector2Int> resolutions = new();
        int resolutionIndex;

        void ShowSettings()
        {
            Begin("CONFIGURAÇÕES", "PREFERÊNCIAS LOCAIS", RootBack);
            var first = UiKit.Button(page, "ÁUDIO", 270, 234, 580, 76, ShowAudio, true);
            UiKit.Button(page, "VÍDEO", 270, 338, 580, 76, ShowVideo);
            UiKit.Button(page, "DIÁLOGOS", 270, 442, 580, 76, ShowDialogueSettings);
            UiKit.Button(page, "ACESSIBILIDADE", 270, 546, 580, 76, ShowAccessibility);
            UiKit.Button(page, "VOLTAR", 270, 674, 580, 64, () => RootBack());
            Footer(); UiKit.Focus(first);
        }

        void ShowAudio()
        {
            Begin("ÁUDIO", "CONFIGURAÇÕES  /  MIXAGEM", ShowSettings);
            var musicValue = UiKit.Label(page, "", 865, 245, 150, 50, 32, UiKit.Cyan, TextAlignmentOptions.Right);
            UiKit.Label(page, "MÚSICA", 110, 245, 600, 50, 30);
            musicValue.text = Mathf.RoundToInt(GameSettings.MusicVolume * 100) + "%";
            var music = UiKit.Slider(page, 110, 316, 900, GameSettings.MusicVolume, value =>
            { GameSettings.SetMusic(value); musicValue.text = Mathf.RoundToInt(value * 100) + "%"; });
            UiKit.Label(page, "EFEITOS E AMBIÊNCIA", 110, 442, 700, 50, 30);
            var effectsValue = UiKit.Label(page, Mathf.RoundToInt(GameSettings.EffectsVolume * 100) + "%",
                865, 442, 150, 50, 32, UiKit.Cyan, TextAlignmentOptions.Right);
            float previewAt = 0f;
            UiKit.Slider(page, 110, 513, 900, GameSettings.EffectsVolume, value =>
            {
                GameSettings.SetEffects(value); effectsValue.text = Mathf.RoundToInt(value * 100) + "%";
                if (Time.unscaledTime < previewAt) return;
                GameAudio.Play(SoundCue.Collect, .7f); previewAt = Time.unscaledTime + .12f;
            });
            UiKit.Button(page, "VOLTAR", 350, 742, 420, 64, ShowSettings);
            Footer("SETAS: AJUSTAR O VOLUME      ESC: VOLTAR"); UiKit.Focus(music);
        }

        void ShowVideo()
        {
            resolutions.Clear();
            foreach (var r in Screen.resolutions)
            {
                var size = new Vector2Int(r.width, r.height);
                if (r.width >= 960 && r.height >= 540 && !resolutions.Contains(size)) resolutions.Add(size);
            }
            if (resolutions.Count == 0)
                resolutions.AddRange(new[] { new Vector2Int(1280,720), new Vector2Int(1600,900), new Vector2Int(1920,1080) });
            var current = new Vector2Int(Screen.width, Screen.height);
            if (!resolutions.Contains(current) && current.x >= 640 && current.y >= 360) resolutions.Add(current);
            resolutionIndex = Mathf.Max(0, resolutions.IndexOf(current));
            draftFullscreen = Screen.fullScreen;
            DrawVideo();
        }

        void DrawVideo()
        {
            Begin("VÍDEO", "CONFIGURAÇÕES  /  EXIBIÇÃO", ShowSettings);
            UiKit.Label(page, "MODO DE EXIBIÇÃO", 100, 258, 530, 65, 28);
            var mode = UiKit.Button(page, draftFullscreen ? "TELA CHEIA" : "JANELA", 620, 258, 400, 65,
                () => { draftFullscreen = !draftFullscreen; DrawVideo(); });
            UiKit.Label(page, "RESOLUÇÃO", 100, 390, 430, 65, 28);
            var resolution = resolutions[resolutionIndex];
            UiKit.Button(page, $"{resolution.x} x {resolution.y}", 620, 390, 400, 65,
                () => { resolutionIndex = (resolutionIndex + 1) % resolutions.Count; DrawVideo(); });
            UiKit.Label(page, "Use as setas para selecionar e Enter para alternar as opções.",
                100, 490, 920, 85, 25, UiKit.Muted, TextAlignmentOptions.Center);
            var status = UiKit.Label(page, "", 100, 583, 920, 70, 24, UiKit.Cyan, TextAlignmentOptions.Center);
            UiKit.Button(page, "APLICAR", 150, 706, 370, 72, () =>
            {
                var r = resolutions[resolutionIndex]; GameSettings.ApplyVideo(r.x, r.y, draftFullscreen);
#if UNITY_EDITOR
                status.text = "Preferência salva. Resolução e tela cheia são aplicadas na build.";
#else
                status.text = "Configuração aplicada e salva.";
#endif
            }, true);
            UiKit.Button(page, "VOLTAR", 600, 706, 370, 72, ShowSettings);
            Footer(); UiKit.Focus(mode);
        }

        void ShowDialogueSettings()
        {
            Begin("DIÁLOGOS", "CONFIGURAÇÕES  /  LEITURA", ShowSettings);
            UiKit.Label(page, "VELOCIDADE DO TEXTO", 100, 232, 920, 60, 30);
            var valueLabel = UiKit.Label(page, GameSettings.TextSpeed.ToString("0.00") + "x", 800, 232, 220, 60, 30,
                UiKit.Cyan, TextAlignmentOptions.Right);
            var sample = UiKit.Label(page, "Compilando uma nova jornada, uma linha de cada vez.",
                120, 460, 880, 140, 32, null, TextAlignmentOptions.Center);
            var speed = UiKit.Slider(page, 110, 318, 900, (GameSettings.TextSpeed - .25f) / 2.75f, v =>
            {
                GameSettings.SetTextSpeed(.25f + v * 2.75f);
                DialogueBox.TextSpeedMultiplier = GameSettings.TextSpeed;
                valueLabel.text = GameSettings.TextSpeed.ToString("0.00") + "x";
                if (dialoguePreview != null) StopCoroutine(dialoguePreview);
                dialoguePreview = StartCoroutine(PreviewText(sample));
            });
            UiKit.Label(page, "LENTO", 110, 380, 300, 40, 21, UiKit.Muted);
            UiKit.Label(page, "RÁPIDO", 710, 380, 300, 40, 21, UiKit.Muted, TextAlignmentOptions.Right);
            UiKit.Button(page, GameSettings.InstantText ? "TEXTO INSTANTÂNEO: SIM" : "TEXTO INSTANTÂNEO: NÃO",
                110, 601, 430, 60, () => { GameSettings.SetInstantText(!GameSettings.InstantText); ShowDialogueSettings(); });
            UiKit.Button(page, GameSettings.DialogueBeeps ? "BIPES: LIGADOS" : "BIPES: DESLIGADOS",
                560, 601, 450, 60, () => { GameSettings.SetDialogueBeeps(!GameSettings.DialogueBeeps); ShowDialogueSettings(); });
            UiKit.Button(page, "VOLTAR", 350, 742, 420, 64, ShowSettings);
            Footer(); UiKit.Focus(speed);
            if (dialoguePreview != null) StopCoroutine(dialoguePreview);
            dialoguePreview = StartCoroutine(PreviewText(sample));
        }

        Coroutine dialoguePreview;
        System.Collections.IEnumerator PreviewText(TextMeshProUGUI label)
        {
            label.ForceMeshUpdate();
            if (GameSettings.InstantText) { label.maxVisibleCharacters = int.MaxValue; yield break; }
            float n = 0f; int length = label.textInfo.characterCount;
            while (label != null && label.gameObject.activeInHierarchy && n < length)
            {
                n += Time.unscaledDeltaTime * 40 * GameSettings.TextSpeed;
                label.maxVisibleCharacters = (int)n;
                yield return null;
            }
        }

        void ShowAccessibility() => ShowAccessibilityPage(0);

        void ShowAccessibilityPage(int index)
        {
            Begin("ACESSIBILIDADE", index == 0 ? "CONFIGURAÇÕES / VISUAL E NAVEGAÇÃO" : "CONFIGURAÇÕES / CONFORTO", ShowSettings);
            if (index == 0)
            {
                SettingToggle("PALETA AZUL / LARANJA", "Altera cenário, personagens, painéis e resultados; mantém [OK] / [X].",
                    255, GameSettings.ColorblindPalette, GameSettings.SetColorblindPalette, () => ShowAccessibilityPage(0));
                SettingToggle("ALTO CONTRASTE", "Escurece os painéis e destaca textos e bordas.",
                    445, GameSettings.HighContrast, GameSettings.SetHighContrast, () => ShowAccessibilityPage(0));
                var next = UiKit.Button(page, "MAIS OPÇÕES", 120, 744, 450, 65, () => ShowAccessibilityPage(1), true);
                UiKit.Button(page, "VOLTAR", 620, 744, 380, 65, ShowSettings);
                Footer("SETAS / ENTER: NAVEGAR     ESC: VOLTAR"); UiKit.Focus(next);
            }
            else
            {
                SettingToggle("PULAR DIÁLOGOS", "Permite usar a tecla de pular nas cenas narrativas.",
                    224, GameSettings.AllowDialogueSkip, GameSettings.SetDialogueSkip, () => ShowAccessibilityPage(1));
                SettingToggle("TIQUE-TAQUE FINAL", "Som dos últimos 10 segundos. O relógio continua visível.",
                    385, GameSettings.FinalTicks, GameSettings.SetFinalTicks, () => ShowAccessibilityPage(1));
                UiKit.Label(page, "Use setas e Enter para navegar. O foco e [OK] / [X] permanecem visíveis.",
                    100, 532, 920, 100, 26, UiKit.Muted, TextAlignmentOptions.Center);
                var controls = UiKit.Button(page, "REMAPEAR TECLAS", 120, 657, 460, 65, ShowControls, true);
                UiKit.Button(page, "VOLTAR", 620, 657, 380, 65, () => ShowAccessibilityPage(0));
                Footer("TEXTO INSTANTÂNEO E BIPES: CONFIGURAÇÕES / DIÁLOGOS"); UiKit.Focus(controls);
            }
        }

        void SettingToggle(string title, string hint, float y, bool value, Action<bool> setter, Action refresh)
        {
            UiKit.Label(page, title, 100, y, 650, 50, 27);
            UiKit.Label(page, hint, 100, y + 55, 920, 60, 22, UiKit.Muted);
            UiKit.Button(page, value ? "ATIVADO" : "DESATIVADO", 770, y - 2, 260, 58,
                () => { setter(!value); refresh(); }, value);
        }
    }
}
