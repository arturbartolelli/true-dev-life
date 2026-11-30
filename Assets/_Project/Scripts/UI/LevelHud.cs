using System.Collections;
using System.Collections.Generic;
using TMPro;
using TrueDevLife.Code;
using TrueDevLife.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrueDevLife.UI
{
    public sealed class LevelHud : MonoBehaviour
    {
        Canvas canvas;
        TextMeshProUGUI clock, bonus, counter, hint;
        PixelPanel codePanel;
        readonly List<TextMeshProUGUI> lines = new();
        readonly List<bool> correctLines = new();
        LevelTimer timer;
        LevelCodeManager code;
        Coroutine bonusRoutine;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            InstallIn(SceneManager.GetActiveScene());
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => InstallIn(scene);
        static void InstallIn(Scene scene)
        {
            if (FindFirstObjectByType<LevelTimer>() == null || FindFirstObjectByType<LevelHud>() != null) return;
            var root = new GameObject("Level HUD");
            SceneManager.MoveGameObjectToScene(root, scene); root.AddComponent<LevelHud>();
        }

        void Start()
        {
            canvas = UiKit.Canvas(transform, "HUD Canvas", 100);
            UiKit.EnsureEvents();
            timer = LevelTimer.Current; code = LevelCodeManager.Current;
            var timePanel = UiKit.Panel(canvas.transform, "Timer", 0, 28, 300, 80);
            timePanel.rectTransform.anchorMin = timePanel.rectTransform.anchorMax = new Vector2(.5f,1);
            timePanel.rectTransform.pivot = new Vector2(.5f,1);
            clock = UiKit.Label(timePanel.transform, "", 12, 0, 276, 80, 42, null, TextAlignmentOptions.Center);
            bonus = UiKit.Label(timePanel.transform, "", 0, 88, 300, 50, 30, UiKit.Cyan, TextAlignmentOptions.Center);
            var stage = UiKit.Label(canvas.transform, GameMenus.FriendlyScene(SceneManager.GetActiveScene().name),
                -480, 42, 448, 54, 23, null, TextAlignmentOptions.Right);
            stage.rectTransform.anchorMin = stage.rectTransform.anchorMax = new Vector2(1,1);
            if (timer != null) timer.TimeAdded += OnTimeAdded;
            if (code != null)
            {
                BuildEditor(code.Sequence.LineCount);
                code.BlockCollected += OnCollected;
                code.CodeBroken += ShowBrokenHint;
                for (int i=0;i<code.Sequence.Collected.Count;i++)
                    OnCollected(i, code.Sequence.Collected[i], code.Sequence.Collected[i] == code.Sequence.Expected[i]);
                RefreshCounter();
            }
            hint = UiKit.Label(canvas.transform, "", 28, -85, 1100, 55, 23, UiKit.Red);
            hint.rectTransform.anchorMin = hint.rectTransform.anchorMax = Vector2.zero;
            var pause = UiKit.Button(canvas.transform, "PAUSA", -182, 115, 150, 48,
                () => GameMenus.Ensure().ShowPause());
            var pr = pause.GetComponent<RectTransform>(); pr.anchorMin = pr.anchorMax = new Vector2(1,1);
            // Contador secreto: só aparece quando o jogador pega uma semente.
            seedBadge = UiKit.Panel(canvas.transform, "Secret Seeds", -330, 178, 300, 46);
            seedBadge.rectTransform.anchorMin = seedBadge.rectTransform.anchorMax = new Vector2(1, 1);
            seedBadge.Border = new Color(.30f, .85f, .40f);
            seedLabel = UiKit.Label(seedBadge.transform, "", 12, 0, 276, 46, 17, new Color(.45f, 1f, .55f), TextAlignmentOptions.Center);
            seedBadge.gameObject.SetActive(false);
            SecretSeeds.Collected += OnSeedCollected;
            GameSettings.Changed += RefreshLines;
        }

        void OnDestroy()
        {
            if (timer != null) timer.TimeAdded -= OnTimeAdded;
            if (code != null) { code.BlockCollected -= OnCollected; code.CodeBroken -= ShowBrokenHint; }
            GameSettings.Changed -= RefreshLines;
            SecretSeeds.Collected -= OnSeedCollected;
        }

        PixelPanel seedBadge;
        TextMeshProUGUI seedLabel;
        Coroutine seedRoutine;

        void OnSeedCollected(int found, int total)
        {
            if (seedBadge == null) return;
            if (seedRoutine != null) StopCoroutine(seedRoutine);
            seedRoutine = StartCoroutine(ShowSeeds(found, total));
        }

        IEnumerator ShowSeeds(int found, int total)
        {
            seedLabel.text = $"SEMENTES {found}/{total}";
            seedBadge.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(6f);
            seedBadge.gameObject.SetActive(false); seedRoutine = null;
        }

        void Update()
        {
            if (clock == null || timer == null) return;
            clock.text = GameMenus.FormatTime(timer.TimeRemaining);
            clock.color = timer.TimeRemaining <= 10 ? UiKit.Red : Color.white;
            if (hint != null && code != null && code.Sequence.IsBroken)
                hint.text = "ORDEM INCORRETA — " + GameInput.Display(GameInput.Pause) + ": REINICIAR FASE";
        }

        void OnCollected(int index, string line, bool correct)
        {
            while (correctLines.Count <= index) correctLines.Add(false);
            correctLines[index] = correct;
            RefreshLines(); RefreshCounter();
        }

        // ---- Painel de código no estilo de um editor (IDE) ----
        const float EditorWidth = 600, TabHeight = 46, LineHeight = 34, StatusHeight = 34, CodeX = 76, CodeTop = 58;
        const float CodeSize = 18;
        static readonly Color EditorText = new(.83f, .85f, .88f);
        static readonly Color GutterText = new(.42f, .49f, .60f);
        static readonly Color TabBar = new(.012f, .025f, .07f);
        static readonly Color TabActive = new(.05f, .10f, .22f);
        static readonly Color StatusOk = new(.07f, .22f, .46f);
        static readonly Color StatusError = new(.55f, .12f, .18f);

        readonly List<TextMeshProUGUI> gutter = new(), comments = new();
        TextMeshProUGUI tabTitle, statusLeft, statusRight;
        UnityEngine.UI.Image statusBar, cursor;
        string fileName;

        void BuildEditor(int count)
        {
            float height = CodeTop + count * LineHeight + 14 + StatusHeight + 4;
            codePanel = UiKit.Panel(canvas.transform, "Code", 28, 28, EditorWidth, height);
            codePanel.Thickness = 3; codePanel.Cut = 10;

            // Barra de abas: uma aba ativa com o arquivo da fase, contador à direita.
            UiKit.Block(codePanel.transform, 3, 3, EditorWidth - 6, TabHeight - 3, TabBar);
            UiKit.Block(codePanel.transform, 3, 3, 250, TabHeight - 3, TabActive);
            UiKit.Block(codePanel.transform, 3, 3, 250, 3, UiKit.Cyan);
            string scene = SceneManager.GetActiveScene().name;
            fileName = (scene.StartsWith("Level") ? "fase" + scene.Substring(5) : scene.ToLowerInvariant()) + ".py";
            tabTitle = UiKit.Label(codePanel.transform, fileName, 18, 6, 230, TabHeight - 6, 17);
            counter = UiKit.Label(codePanel.transform, "", EditorWidth - 150, 6, 130, TabHeight - 6, 20, UiKit.Cyan, TextAlignmentOptions.Right);
            UiKit.Block(codePanel.transform, 3, TabHeight, EditorWidth - 6, 2, UiKit.Blue);

            // Coluna de números de linha e divisória.
            UiKit.Block(codePanel.transform, CodeX - 14, TabHeight + 2, 2, count * LineHeight + 14, new Color(.12f, .2f, .36f));
            for (int i = 0; i < count; i++)
            {
                float y = CodeTop + i * LineHeight;
                gutter.Add(UiKit.Label(codePanel.transform, (i + 1).ToString(), 8, y, CodeX - 30, LineHeight, 16, GutterText, TextAlignmentOptions.Right));
                var line = UiKit.Label(codePanel.transform, "", CodeX, y, EditorWidth - CodeX - 118, LineHeight, CodeSize, EditorText);
                line.richText = true;
                lines.Add(line);
                comments.Add(UiKit.Label(codePanel.transform, "", EditorWidth - 116, y, 104, LineHeight, 15, GutterText, TextAlignmentOptions.Right));
            }

            // Cursor piscando na próxima linha a preencher.
            cursor = UiKit.Block(codePanel.transform, CodeX + 2, CodeTop + 6, 11, LineHeight - 12, UiKit.Cyan);

            // Barra de status.
            float statusY = height - StatusHeight - 3;
            statusBar = UiKit.Block(codePanel.transform, 3, statusY, EditorWidth - 6, StatusHeight, StatusOk);
            statusLeft = UiKit.Label(codePanel.transform, "", 14, statusY, 360, StatusHeight, 15);
            statusRight = UiKit.Label(codePanel.transform, "", EditorWidth - 230, statusY, 216, StatusHeight, 15, null, TextAlignmentOptions.Right);
        }

        void RefreshLines()
        {
            if (code == null) return;
            var collected = code.Sequence.Collected;
            int errors = 0;
            for (int i = 0; i < lines.Count; i++)
            {
                if (i >= collected.Count)
                {
                    lines[i].text = ""; comments[i].text = "";
                    gutter[i].color = GutterText;
                    continue;
                }
                bool ok = i < correctLines.Count && correctLines[i];
                if (!ok) errors++;
                // Linha certa com realce de sintaxe; errada em vermelho e sublinhada, como erro do editor.
                lines[i].text = ok ? CodeHighlighter.Highlight(collected[i])
                    : "<u>" + CodeHighlighter.Escape(collected[i]) + "</u>";
                lines[i].color = ok ? EditorText : UiKit.Red;
                gutter[i].color = ok ? GutterText : UiKit.Red;
                // Marcadores de acessibilidade como comentário: não dependem só da cor.
                comments[i].text = GameSettings.ConfirmationIcons ? (ok ? "# ok" : "# erro") : "";
                comments[i].color = ok ? new Color(.42f, .72f, .45f) : UiKit.Red;
            }
            RefreshStatus(errors);
        }

        void RefreshStatus(int errors)
        {
            if (statusBar == null || code == null) return;
            int done = code.Sequence.Collected.Count, total = code.Sequence.LineCount;
            bool complete = done >= total && errors == 0;
            tabTitle.text = complete ? fileName : fileName + " *";
            statusBar.color = errors > 0 ? StatusError : StatusOk;
            statusLeft.text = $"PYTHON 3   LN {Mathf.Min(done + 1, total)}/{total}";
            statusRight.text = errors > 0 ? (errors == 1 ? "1 ERRO" : errors + " ERROS") : complete ? "COMPILADO" : "0 ERROS";
        }

        void RefreshCounter()
        {
            if (counter != null && code != null)
                counter.text = $"{code.Sequence.Collected.Count}/{code.Sequence.LineCount}";
        }

        void LateUpdate()
        {
            if (cursor == null || code == null) return;
            int next = code.Sequence.Collected.Count;
            bool show = next < lines.Count && !code.Sequence.IsBroken;
            cursor.enabled = show && Mathf.Repeat(Time.unscaledTime, 1f) < .55f;
            if (show) cursor.rectTransform.anchoredPosition = new Vector2(CodeX + 2, -(CodeTop + next * LineHeight + 6));
        }

        void ShowBrokenHint() { if (codePanel != null) { codePanel.Border = UiKit.Red; codePanel.SetVerticesDirty(); } RefreshLines(); }
        void OnTimeAdded(float seconds)
        {
            if (bonusRoutine != null) StopCoroutine(bonusRoutine);
            bonusRoutine = StartCoroutine(ShowBonus(seconds));
        }
        IEnumerator ShowBonus(float seconds)
        {
            bonus.text = $"+{Mathf.RoundToInt(seconds)}s";
            yield return new WaitForSecondsRealtime(1.2f); bonus.text = ""; bonusRoutine = null;
        }
    }
}
