using TMPro;
using TrueDevLife.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TrueDevLife.UI
{
    /// <summary>
    /// Menu inicial mínimo, criado em runtime: Jogar, Continuar e Sair.
    /// Serve para a opção Continuar (salvamento de progresso) funcionar enquanto o menu completo
    /// (Configurações, Controles, Créditos) não existe. Quem fizer o menu definitivo pode trocar
    /// este componente e ligar os próprios botões em GameSave.NewGame / GameSave.Continue.
    /// </summary>
    public sealed class MainMenu : MonoBehaviour
    {
        static readonly Color Background = new(0.02f, 0.05f, 0.14f, 1f);
        static readonly Color ButtonColor = new(0.04f, 0.16f, 0.38f, 1f);
        static readonly Color Cyan = new(0.05f, 0.90f, 1f, 1f);

        Canvas canvas;

        void Awake()
        {
            Time.timeScale = 1f;
            BuildCanvas();
            BuildMenu();
        }

        void BuildCanvas()
        {
            canvas = new GameObject("Main Menu Canvas").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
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

        void BuildMenu()
        {
            var background = new GameObject("Background").AddComponent<Image>();
            background.transform.SetParent(canvas.transform, false);
            background.color = Background;
            Stretch(background.rectTransform, Vector2.zero, Vector2.one);

            var title = Label("TRUE DEV LIFE", 110, Cyan);
            Stretch(title.rectTransform, new Vector2(0f, 0.68f), new Vector2(1f, 0.88f));

            var play = AddButton("JOGAR", 0.52f, GameSave.NewGame);
            var resume = AddButton("CONTINUAR", 0.42f, GameSave.Continue);
            AddButton("SAIR", 0.32f, Quit);

            bool canContinue = GameSave.CanContinue;
            resume.interactable = canContinue;
            var selected = canContinue ? resume : play;
            EventSystem.current?.SetSelectedGameObject(selected.gameObject);
        }

        Button AddButton(string caption, float y, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(caption);
            go.transform.SetParent(canvas.transform, false);
            var image = go.AddComponent<Image>();
            image.color = ButtonColor;
            var button = go.AddComponent<Button>();
            button.onClick.AddListener(action);
            var colors = button.colors;
            colors.highlightedColor = new Color(1.6f, 1.6f, 1.6f);
            colors.selectedColor = new Color(1.6f, 1.6f, 1.6f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
            button.colors = colors;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, y);
            rect.sizeDelta = new Vector2(420f, 72f);

            var label = Label(caption, 34, Color.white);
            label.transform.SetParent(go.transform, false);
            Stretch(label.rectTransform, Vector2.zero, Vector2.one);
            return button;
        }

        TextMeshProUGUI Label(string text, float size, Color color)
        {
            var label = new GameObject("Text").AddComponent<TextMeshProUGUI>();
            label.transform.SetParent(canvas.transform, false);
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            return label;
        }

        static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
