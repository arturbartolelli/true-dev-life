using System.Collections;
using System.Collections.Generic;
using TMPro;
using TrueDevLife.Code;
using TrueDevLife.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TrueDevLife.UI
{
    /// <summary>
    /// Cria o HUD da fase em runtime. Isso mantém o mesmo comportamento em todas as fases
    /// sem exigir uma cópia de Canvas em cada cena.
    /// </summary>
    public sealed class LevelHud : MonoBehaviour
    {
        static readonly Color PanelColor = new(0.03f, 0.08f, 0.20f, 0.94f);
        static readonly Color Blue = new(0.10f, 0.42f, 0.95f, 1f);
        static readonly Color Cyan = new(0.05f, 0.90f, 1f, 1f);
        static readonly Color EmptyLine = new(0.28f, 0.32f, 0.40f, 1f);

        Canvas canvas;
        GameObject pauseOverlay;
        GameObject codePanel;
        TextMeshProUGUI timerLabel;
        TextMeshProUGUI bonusLabel;
        TextMeshProUGUI counterLabel;
        readonly List<TextMeshProUGUI> codeLines = new();
        bool paused;

        // RuntimeInitializeOnLoadMethod roda uma vez só, na primeira cena do jogo. Para o HUD aparecer
        // também nas fases carregadas depois (menu -> fase, fase -> fase), escuta cada carregamento de cena.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
            InstallIn(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        }

        static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode) =>
            InstallIn(scene);

        static void InstallIn(UnityEngine.SceneManagement.Scene scene)
        {
            if (FindFirstObjectByType<LevelTimer>() == null || FindFirstObjectByType<LevelHud>() != null)
                return;

            var root = new GameObject("Level HUD");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root, scene);
            root.AddComponent<LevelHud>();
        }

        void Awake()
        {
            BuildCanvas();
            BuildHud();
            BuildPauseMenu();
        }

        void Start()
        {
            var timer = LevelTimer.Current;
            var code = LevelCodeManager.Current;
            if (timer != null)
            {
                timer.TimeAdded += OnTimeAdded;
                timer.TimeUp += RefreshTimer;
            }
            if (code != null)
            {
                code.BlockCollected += OnBlockCollected;
                BuildCodePanel(code.Sequence.LineCount);
            }
            else
            {
                // Fase sem código (corrida final): só o temporizador fica na tela.
                codePanel.SetActive(false);
            }
            RefreshTimer();
            RefreshCounter();
        }

        void OnDestroy()
        {
            if (LevelTimer.Current != null)
            {
                LevelTimer.Current.TimeAdded -= OnTimeAdded;
                LevelTimer.Current.TimeUp -= RefreshTimer;
            }
            if (LevelCodeManager.Current != null)
                LevelCodeManager.Current.BlockCollected -= OnBlockCollected;
            Time.timeScale = 1f;
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                TogglePause();
            RefreshTimer();
        }

        void BuildCanvas()
        {
            canvas = new GameObject("HUD Canvas").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvas.gameObject.AddComponent<GraphicRaycaster>();

            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var events = new GameObject("UI EventSystem");
                events.AddComponent<EventSystem>();
                events.AddComponent<InputSystemUIInputModule>();
            }
        }

        void BuildHud()
        {
            codePanel = Panel("Código", new Vector2(0, 1), new Vector2(0, 1), new Vector2(32, -32), new Vector2(430, -250));
            counterLabel = Text(codePanel.transform, "0 / 0", 30, Color.white, TextAlignmentOptions.Center);
            Anchor(counterLabel.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-170, -72), new Vector2(-24, -30));

            var timerPanel = Panel("Temporizador", new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(-150, -30), new Vector2(150, -105));
            timerLabel = Text(timerPanel.transform, "01:30", 42, Color.white, TextAlignmentOptions.Center);
            Anchor(timerLabel.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            bonusLabel = Text(canvas.transform, "", 34, Cyan, TextAlignmentOptions.Center);
            Anchor(bonusLabel.rectTransform, new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(-160, -155), new Vector2(160, -115));
            Text(canvas.transform, $"FASE • {SceneManagerSafeName()}", 24, Color.white, TextAlignmentOptions.TopRight,
                new Vector2(1, 1), new Vector2(1, 1), new Vector2(-420, -88), new Vector2(-28, -44));
        }

        string SceneManagerSafeName() => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Replace("Level", "");

        void BuildCodePanel(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var line = Text(canvas.transform, "—", 25, EmptyLine, TextAlignmentOptions.Left);
                Anchor(line.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(48, -125 - i * 36), new Vector2(390, -95 - i * 36));
                codeLines.Add(line);
            }

            // O título "CÓDIGO" e o contador ficam presos à borda do painel, logo abaixo das linhas.
            // Com mais de 4 linhas (níveis 3 a 5), a borda desce para os dois não ficarem por cima do código.
            float lastLineBottom = 125 + (count - 1) * 36;
            var panelRect = codePanel.GetComponent<RectTransform>();
            if (lastLineBottom + 17 > -panelRect.offsetMax.y)
                panelRect.offsetMax = new Vector2(panelRect.offsetMax.x, -(lastLineBottom + 17));

            RefreshCounter();
        }

        void BuildPauseMenu()
        {
            pauseOverlay = new GameObject("Pause Menu");
            pauseOverlay.transform.SetParent(canvas.transform, false);
            var image = pauseOverlay.AddComponent<Image>();
            image.color = new Color(0.01f, 0.02f, 0.08f, .84f);
            Anchor(pauseOverlay.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var box = Panel("PAUSADO", new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(-250, -240), new Vector2(250, 240), pauseOverlay.transform);
            AddButton(box.transform, "CONTINUAR", 90, Resume);
            AddButton(box.transform, "REINICIAR FASE", 25, LevelFlow.RestartLevel);
            AddButton(box.transform, "MENU INICIAL", -40, () => UnityEngine.SceneManagement.SceneManager.LoadScene(0));
            pauseOverlay.SetActive(false);
        }

        GameObject Panel(string title, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax, Transform parent = null)
        {
            var go = new GameObject(title + " Panel");
            go.transform.SetParent(parent ?? canvas.transform, false);
            var image = go.AddComponent<Image>(); image.color = PanelColor;
            Anchor(go.GetComponent<RectTransform>(), min, max, offsetMin, offsetMax);
            var label = Text(go.transform, title.ToUpperInvariant(), 26, Color.white, TextAlignmentOptions.Left);
            Anchor(label.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(18, -48), new Vector2(-18, -12));
            return go;
        }

        void AddButton(Transform parent, string caption, float y, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(caption); go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>(); image.color = new Color(0.04f, 0.16f, 0.38f, 1);
            var button = go.AddComponent<Button>(); button.onClick.AddListener(action);
            Anchor(go.GetComponent<RectTransform>(), new Vector2(0, .5f), new Vector2(1, .5f), new Vector2(20, y), new Vector2(-20, y + 48));
            var label = Text(go.transform, caption, 23, Color.white, TextAlignmentOptions.Center); Anchor(label.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        TextMeshProUGUI Text(Transform parent, string value, float size, Color color, TextAlignmentOptions alignment, Vector2? min = null, Vector2? max = null, Vector2? offsetMin = null, Vector2? offsetMax = null)
        {
            var go = new GameObject("Text"); go.transform.SetParent(parent, false);
            var text = go.AddComponent<TextMeshProUGUI>(); text.text = value; text.fontSize = size; text.color = color; text.alignment = alignment;
            if (min.HasValue) Anchor(text.rectTransform, min.Value, max.Value, offsetMin.Value, offsetMax.Value);
            return text;
        }

        static void Anchor(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        { rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = offsetMin; rect.offsetMax = offsetMax; }

        void OnBlockCollected(int index, string line, bool correct)
        {
            if (index < codeLines.Count) { codeLines[index].text = line; codeLines[index].color = correct ? Cyan : new Color(1f, .2f, .25f); }
            RefreshCounter();
        }

        void RefreshCounter()
        { if (counterLabel != null && LevelCodeManager.Current != null) counterLabel.text = $"{LevelCodeManager.Current.Sequence.Collected.Count} / {LevelCodeManager.Current.Sequence.LineCount}"; }

        void RefreshTimer()
        { if (timerLabel != null && LevelTimer.Current != null) { int seconds = Mathf.CeilToInt(LevelTimer.Current.TimeRemaining); timerLabel.text = $"{seconds / 60:00}:{seconds % 60:00}"; timerLabel.color = seconds <= 10 ? new Color(1f, .25f, .25f) : Color.white; } }

        void OnTimeAdded(float seconds) { if (bonusLabel != null) StartCoroutine(ShowBonus($"+{Mathf.RoundToInt(seconds)}s")); }

        IEnumerator ShowBonus(string message) { bonusLabel.text = message; yield return new WaitForSecondsRealtime(1.2f); bonusLabel.text = ""; }

        void TogglePause() { if (paused) Resume(); else { paused = true; pauseOverlay.SetActive(true); Time.timeScale = 0f; } }
        void Resume() { paused = false; pauseOverlay.SetActive(false); Time.timeScale = 1f; }
    }
}
