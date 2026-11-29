using System;
using System.Collections;
using TMPro;
using TrueDevLife.Audio;
using TrueDevLife.Core;
using TrueDevLife.Narrative;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TrueDevLife.UI
{
    /// <summary>Menus compartilhados pela entrada, pausa e encerramento; não exigem wiring no Inspector.</summary>
    public sealed partial class GameMenus : MonoBehaviour
    {
        static GameMenus instance;
        Canvas canvas;
        RectTransform overlay;
        RectTransform page;
        Action back;
        bool fromPause;
        bool terminalScreen;
        Coroutine restartRoutine;
        public static bool BlocksGameplay => instance != null && instance.overlay != null && instance.overlay.gameObject.activeSelf;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => instance = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            GameSettings.Initialize(); GameInput.Initialize(); GameAudio.Ensure(); Ensure();
        }

        public static GameMenus Ensure()
        {
            if (instance != null) return instance;
            return new GameObject("Game Menus").AddComponent<GameMenus>();
        }

        void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this; DontDestroyOnLoad(gameObject);
            canvas = UiKit.Canvas(transform, "Menus Canvas", 500);
            UiKit.EnsureEvents();
            overlay = UiKit.Rect(canvas.transform, "Screen Overlay", 0, 0, 0, 0);
            UiKit.Stretch(overlay);
            var dim = overlay.gameObject.AddComponent<Image>(); dim.color = new Color(.005f,.01f,.035f,.9f);
            overlay.gameObject.SetActive(false);
            SceneManager.sceneLoaded += OnLoaded;
        }

        void OnDestroy()
        {
            CancelRebind();
            SceneManager.sceneLoaded -= OnLoaded;
            if (instance == this) instance = null;
        }

        void OnLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single) return;
            CancelRebind();
            terminalScreen = false;
            UiKit.EnsureEvents();
            if (scene.name == "MainMenu") ShowMainMenu();
            else if (scene.name == "Credits") { fromPause = false; ShowCredits(); }
            else Hide();
        }

        void Update()
        {
            // O cursor nunca é escondido por uma preferência de acessibilidade.
            if (!Cursor.visible) Cursor.visible = true;
            if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None;
            if (page != null && BlocksGameplay)
            {
                var area = ((RectTransform)canvas.transform).rect.size;
                float scale = Mathf.Min(1f, Mathf.Min((area.x - 40) / page.sizeDelta.x, (area.y - 40) / page.sizeDelta.y));
                page.localScale = Vector3.one * Mathf.Max(.1f, scale);
            }
            if (rebind != null || terminalScreen || GameInput.IsSuppressed) return;
            bool cancel = Keyboard.current?.escapeKey.wasPressedThisFrame == true ||
                Gamepad.current?.buttonEast.wasPressedThisFrame == true;
            bool pause = GameInput.Pause?.WasPressedThisFrame() == true;
            if (!cancel && !pause) return;
            string scene = SceneManager.GetActiveScene().name;
            if (BlocksGameplay) { GameAudio.Play(SoundCue.Back, .6f); back?.Invoke(); }
            else if (scene != "MainMenu" && scene != "Credits" &&
                !scene.StartsWith("Story_", StringComparison.Ordinal) &&
                scene != "EndingBad" && scene != "EndingGood") ShowPause();
        }

        RectTransform Begin(string title, string eyebrow, Action onBack, bool wide = false)
        {
            UiKit.EnsureEvents();
            overlay.gameObject.SetActive(true);
            if (page != null) { page.gameObject.SetActive(false); Destroy(page.gameObject); }
            page = UiKit.Rect(overlay, title, 0, 0, wide ? 1300 : 1120, 900);
            page.anchorMin = page.anchorMax = page.pivot = new Vector2(.5f,.5f);
            page.anchoredPosition = Vector2.zero;
            var frame = page.gameObject.AddComponent<PixelPanel>();
            frame.raycastTarget = false;
            frame.Border = UiKit.Blue; frame.Thickness = 4; frame.Cut = 22;
            UiKit.Label(page, eyebrow, 52, 28, 950, 35, 19, UiKit.Cyan);
            UiKit.Label(page, title, 52, 78, wide ? 1196 : 1016, 75, 48);
            UiKit.Block(page, 52, 170, wide ? 1196 : 1016, 2, UiKit.Blue);
            back = onBack;
            GameInput.SuppressThisFrame();
            return page;
        }

        void Footer(string text = "SETAS / WASD: NAVEGAR      ENTER: CONFIRMAR      ESC: VOLTAR") =>
            UiKit.Label(page, text, 52, 846, page.sizeDelta.x - 104, 30, 17, UiKit.Muted,
                TextAlignmentOptions.Center);

        void Hide()
        {
            CancelRebind();
            overlay.gameObject.SetActive(false); back = null;
            Time.timeScale = 1f;
            GameInput.SuppressThisFrame();
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }

        Action RootBack => fromPause ? ShowPause : ShowMainMenu;

        public void ShowMainMenu()
        {
            fromPause = false; terminalScreen = false; Time.timeScale = 1f;
            Begin("", "", null, true);
            UiKit.Backdrop(page);
            var outline = UiKit.Panel(page, "Menu border", 0, 0, 1300, 900);
            outline.Fill = Color.clear; outline.Thickness = 4; outline.Cut = 22;
            UiKit.Label(page, "UNIFOR  /  PLATAFORMA 2D", 60, 56, 570, 36, 19, UiKit.Cyan);
            UiKit.Label(page, "TRUE\nDEV LIFE", 60, 126, 540, 230, 88);
            UiKit.Label(page, "DA PRIMEIRA LINHA\nAO ÚLTIMO DEPLOY.", 62, 448, 510, 70, 23, UiKit.Muted);
            UiKit.Label(page, "INICIAR SESSÃO", 696, 138, 490, 44, 28, UiKit.Cyan);
            var play = UiKit.Button(page, "JOGAR", 674, 210, 548, 66, () =>
            {
                if (GameSave.CanContinue)
                    Confirm("COMEÇAR DE NOVO?", "O progresso salvo será substituído. As configurações serão mantidas.",
                        () => { Hide(); GameSave.NewGame(); }, ShowMainMenu);
                else { Hide(); GameSave.NewGame(); }
            }, true);
            var resume = UiKit.Button(page, "CONTINUAR", 674, 292, 548, 66, () => { Hide(); GameSave.Continue(); });
            resume.interactable = GameSave.CanContinue;
            UiKit.Button(page, "CONFIGURAÇÕES", 674, 374, 548, 66, ShowSettings);
            UiKit.Button(page, "CONTROLES", 674, 456, 548, 66, ShowControls);
            UiKit.Button(page, "CRÉDITOS", 674, 538, 548, 66, ShowCredits);
            UiKit.Button(page, "SAIR", 674, 620, 548, 66, () => Confirm("ENCERRAR SESSÃO?",
                "Seu progresso já está salvo.", Quit, ShowMainMenu));
            UiKit.Label(page, GameSave.CanContinue ? "SALVO: " + FriendlyScene(GameSave.SavedScene) : "UMA NOVA JORNADA ESPERA POR VOCÊ.",
                676, 718, 544, 64, 19, UiKit.Muted);
            Footer(); UiKit.Focus(GameSave.CanContinue ? resume : play);
        }

        public void ShowPause()
        {
            if (LevelFlow.IsTransitioning) return;
            fromPause = true; Time.timeScale = 0f;
            Begin("PAUSADO", "SESSÃO EM ESPERA", Hide);
            var resume = UiKit.Button(page, "CONTINUAR", 270, 228, 580, 72, Hide, true);
            UiKit.Button(page, "REINICIAR FASE", 270, 324, 580, 72, () =>
                Confirm("REINICIAR ESTA FASE?", "Os blocos e o tempo voltarão ao início desta tentativa.",
                    LevelFlow.RestartLevel, ShowPause));
            UiKit.Button(page, "CONFIGURAÇÕES", 270, 420, 580, 72, ShowSettings);
            UiKit.Button(page, "CONTROLES", 270, 516, 580, 72, ShowControls);
            UiKit.Button(page, "MENU INICIAL", 270, 612, 580, 72, () =>
                Confirm("VOLTAR AO MENU?", "A fase atual está salva, mas esta tentativa será reiniciada ao continuar.",
                    GoToMain, ShowPause));
            Footer(); UiKit.Focus(resume);
        }

        void Confirm(string title, string message, Action yes, Action no)
        {
            Begin(title, "CONFIRMAÇÃO", no);
            UiKit.Label(page, "[ ? ]", 80, 230, 960, 100, 64,
                UiKit.Cyan, TextAlignmentOptions.Center);
            UiKit.Label(page, message, 140, 365, 840, 130, 30, null, TextAlignmentOptions.Center);
            var cancel = UiKit.Button(page, "CANCELAR", 140, 600, 380, 72, () => no());
            UiKit.Button(page, "CONFIRMAR", 600, 600, 380, 72, () => yes(), true);
            Footer(); UiKit.Focus(cancel);
        }

        public void ShowResults(float seconds, int enemies, Action next)
        {
            Time.timeScale = 0f; terminalScreen = true;
            Begin("FASE CONCLUÍDA!", "COMPILAÇÃO BEM-SUCEDIDA", null);
            GameAudio.Play(SoundCue.Complete);
            UiKit.Label(page, "[ OK ]", 80, 218, 960, 110, 70,
                UiKit.Cyan, TextAlignmentOptions.Center);
            UiKit.Label(page, "TEMPO RESTANTE", 128, 384, 570, 64, 27, UiKit.Muted);
            UiKit.Label(page, FormatTime(seconds), 740, 384, 250, 64, 44, UiKit.Cyan, TextAlignmentOptions.Right);
            UiKit.Label(page, "INIMIGOS DERROTADOS", 128, 480, 620, 64, 27, UiKit.Muted);
            UiKit.Label(page, enemies.ToString("00"), 740, 480, 250, 64, 44, null, TextAlignmentOptions.Right);
            var button = UiKit.Button(page, "CONTINUAR", 270, 650, 580, 76, () =>
            {
                terminalScreen = false; Hide(); next();
            }, true);
            Footer("CÓDIGO COMPILADO. PRÓXIMA ETAPA LIBERADA.");
            UiKit.Focus(button);
        }

        public void ShowRestart(RestartReason reason, Action reload)
        {
            Time.timeScale = 0f; terminalScreen = true;
            string title = reason == RestartReason.Timeout ? "TIMEOUT ERROR" :
                reason == RestartReason.Damage ? "RUNTIME ERROR" : "RECOMPILANDO...";
            Begin(title, "UMA NOVA TENTATIVA", null);
            string message = reason == RestartReason.Timeout ? "O prazo venceu. O café não fez milagre." :
                reason == RestartReason.Damage ? "Exceção não tratada: desenvolvedor encontrou um bug." :
                "Limpando o console e organizando as ideias.";
            UiKit.Label(page, message, 120, 300, 880, 150, 34, null, TextAlignmentOptions.Center);
            UiKit.Label(page, "REINICIANDO A FASE", 120, 535, 880, 80, 30, UiKit.Red, TextAlignmentOptions.Center);
            Footer("OS BLOCOS E O RELÓGIO VOLTARÃO AO ESTADO INICIAL.");
            GameAudio.Play(reason == RestartReason.Manual ? SoundCue.Back : SoundCue.Damage);
            if (restartRoutine != null) StopCoroutine(restartRoutine);
            restartRoutine = StartCoroutine(RestartAfter(reload));
            UiKit.Focus(null);
        }

        IEnumerator RestartAfter(Action reload)
        {
            yield return new WaitForSecondsRealtime(1.3f);
            restartRoutine = null; terminalScreen = false; Hide(); reload();
        }

        void ShowCredits()
        {
            Begin("CRÉDITOS", "TRUE DEV LIFE  /  EQUIPE", CreditsBack);
            UiKit.Label(page, "Um jogo sobre código, carreira e caminhos inesperados.", 80, 202, 960, 62, 24,
                UiKit.Muted, TextAlignmentOptions.Center);
            string[] team = { "ARTUR LIMA SANTOS BARTOLELLI RESENDE", "GUSTAVO FURTADO DE HOLANDA BASTOS", "VITOR VARGAS CARDOSO", "JOÃO VÍTOR MAIA" };
            for (int i = 0; i < team.Length; i++)
                UiKit.Label(page, team[i], 90, 312 + i * 78, 940, 56, 27, null, TextAlignmentOptions.Center);
            var resources = UiKit.Button(page, "RECURSOS E LICENÇAS", 120, 688, 510, 68, ShowResourceCredits);
            UiKit.Button(page, "VOLTAR", 680, 688, 320, 68, CreditsBack);
            Footer(); UiKit.Focus(resources);
        }

        void ShowResourceCredits()
        {
            Begin("RECURSOS E LICENÇAS", "CRÉDITOS  /  ÁUDIO E TIPOGRAFIA", ShowCredits);
            string content = "MÚSICA\nHydroGene — High Quality 8-bit / Chiptune Musics\nCC0 • hydrogene.itch.io/high-quality-8-bit-musics\n\n" +
                "EFEITOS SONOROS\nKenney — Interface Sounds\nCC0 • kenney.nl/assets/interface-sounds\n\n" +
                "AMBIÊNCIA\nkai_audio — Computer Hum (440742)\nPixabay Content License • pixabay.com\n\n" +
                "TIPOGRAFIA\nInter — SIL Open Font License 1.1\nLiberation Sans — SIL Open Font License 1.1\n\n" +
                "Arte, cenários e roteiro: recursos já presentes no projeto da equipe.\nA relação completa das faixas está em Docs/AUDIO_E_LICENCAS.md.";
            var viewport = UiKit.Rect(page, "Credits viewport", 80, 205, 960, 530);
            viewport.gameObject.AddComponent<RectMask2D>();
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            var text = UiKit.Label(viewport, content, 0, 0, 920, 860, 25);
            text.overflowMode = TextOverflowModes.Overflow;
            scroll.viewport = viewport; scroll.content = text.rectTransform;
            scroll.horizontal = false; scroll.vertical = true; scroll.scrollSensitivity = 34;
            // Uma superfície transparente recebe a rolagem também nas áreas vazias do texto.
            var hit = viewport.gameObject.AddComponent<Image>(); hit.color = Color.clear;
            UiKit.Button(page, "ROLAR PARA CIMA", 80, 758, 300, 56,
                () => scroll.verticalNormalizedPosition = Mathf.Min(1, scroll.verticalNormalizedPosition + .3f));
            UiKit.Button(page, "ROLAR PARA BAIXO", 410, 758, 300, 56,
                () => scroll.verticalNormalizedPosition = Mathf.Max(0, scroll.verticalNormalizedPosition - .3f));
            var close = UiKit.Button(page, "VOLTAR", 740, 758, 300, 56, ShowCredits);
            Footer(); UiKit.Focus(close);
        }

        void CreditsBack()
        {
            if (SceneManager.GetActiveScene().name == "Credits") GoToMain(); else ShowMainMenu();
        }

        void GoToMain() { Hide(); SceneManager.LoadScene("MainMenu"); }
        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public static string FormatTime(float seconds)
        { int n = Mathf.CeilToInt(Mathf.Max(0, seconds)); return $"{n / 60:00}:{n % 60:00}"; }

        public static string FriendlyScene(string scene) => scene switch
        {
            "Level1" => "FASE 1 · UNIVERSIDADE", "Level2" => "FASE 2 · ESTÁGIO",
            "Level3" => "FASE 3 · JÚNIOR", "Level4" => "FASE 4 · PLENO", "Level5" => "FASE 5 · SÊNIOR",
            "FinalRun" => "ESCOLHA FINAL", "Story_Prologo" => "PRÓLOGO",
            _ => scene?.Replace("Story_", "INTERLÚDIO · ").ToUpperInvariant() ?? ""
        };
    }
}
