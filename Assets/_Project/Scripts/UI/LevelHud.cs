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
                int count = code.Sequence.LineCount;
                codePanel = UiKit.Panel(canvas.transform, "Code", 28, 28, 490, 96 + count * 38);
                UiKit.Label(codePanel.transform, "CÓDIGO", 24, 14, 260, 52, 28);
                counter = UiKit.Label(codePanel.transform, "", 296, 14, 170, 52, 30, UiKit.Cyan, TextAlignmentOptions.Right);
                for (int i=0; i<count; i++)
                    lines.Add(UiKit.Label(codePanel.transform, "—  ___________________", 24, 78+i*38, 450, 36, 23, UiKit.Muted));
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
            GameSettings.Changed += RefreshLines;
        }

        void OnDestroy()
        {
            if (timer != null) timer.TimeAdded -= OnTimeAdded;
            if (code != null) { code.BlockCollected -= OnCollected; code.CodeBroken -= ShowBrokenHint; }
            GameSettings.Changed -= RefreshLines;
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

        void RefreshLines()
        {
            if (code == null) return;
            for (int i=0; i<code.Sequence.Collected.Count && i<lines.Count; i++)
            {
                bool ok = i < correctLines.Count && correctLines[i];
                lines[i].text = (ok ? "[OK] " : "[X] ") + code.Sequence.Collected[i];
                lines[i].color = ok ? UiKit.Cyan : UiKit.Red;
            }
        }

        void RefreshCounter()
        {
            if (counter != null && code != null)
                counter.text = $"{code.Sequence.Collected.Count}/{code.Sequence.LineCount}";
        }

        void ShowBrokenHint() { if (codePanel != null) { codePanel.Border = UiKit.Red; codePanel.SetVerticesDirty(); } }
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
