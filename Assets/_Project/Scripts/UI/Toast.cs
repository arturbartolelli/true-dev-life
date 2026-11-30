using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TrueDevLife.UI
{
    /// <summary>
    /// Mensagem curta que aparece na parte de baixo da tela e some sozinha
    /// (usada pelos easter eggs do final da fazenda). Criada em runtime, como o HUD.
    /// </summary>
    public sealed class Toast : MonoBehaviour
    {
        static readonly Color PanelColor = new(0.03f, 0.08f, 0.20f, 0.94f);

        static Toast current;

        GameObject panel;
        TextMeshProUGUI label;
        Coroutine hiding;

        /// <summary>Texto na tela agora, ou null se não há mensagem.</summary>
        public static string CurrentMessage =>
            current != null && current.panel.activeSelf ? current.label.text : null;

        public static void Show(string message, float seconds = 5f)
        {
            // O Toast pertence à cena: ao trocar de cena ele é destruído e um novo é criado aqui.
            if (current == null)
                current = new GameObject("Toast").AddComponent<Toast>();
            current.Display(message, seconds);
        }

        void Awake() => BuildUi();

        void Display(string message, float seconds)
        {
            label.text = message;
            panel.SetActive(true);

            if (hiding != null) StopCoroutine(hiding);
            hiding = StartCoroutine(HideAfter(seconds));
        }

        IEnumerator HideAfter(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            panel.SetActive(false);
            hiding = null;
        }

        void BuildUi()
        {
            var canvas = new GameObject("Toast Canvas").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // Acima do HUD (100) e abaixo da caixa de diálogo (200).
            canvas.sortingOrder = 150;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            panel = new GameObject("Painel");
            panel.transform.SetParent(canvas.transform, false);
            panel.AddComponent<Image>().color = PanelColor;
            var panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0f);
            panelRect.pivot = new Vector2(0.5f, 0f);
            panelRect.anchoredPosition = new Vector2(0f, 50f);
            panelRect.sizeDelta = new Vector2(1200f, 130f);

            label = new GameObject("Texto").AddComponent<TextMeshProUGUI>();
            label.transform.SetParent(panel.transform, false);
            label.font = ReadableFont.Asset;
            label.fontSize = 30;
            label.color = Color.white;
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMax = 30;
            label.fontSizeMin = 20;
            var labelRect = label.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(30f, 14f);
            labelRect.offsetMax = new Vector2(-30f, -14f);

            panel.SetActive(false);
        }
    }
}
