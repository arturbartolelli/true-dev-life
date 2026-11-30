using TMPro;
using TrueDevLife.Core;
using TrueDevLife.Audio;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TrueDevLife.UI
{
    /// <summary>Primitivas compartilhadas por menus e diálogos; coordenadas em 1920x1080.</summary>
    public static class UiKit
    {
        public static Color Cyan => GameSettings.ColorblindPalette ? new Color(.30f,.72f,1f) : new Color(.02f,.88f,1f);
        public static Color Blue => GameSettings.HighContrast ? new Color(.55f,.78f,1f) : GameSettings.ColorblindPalette ? new Color(.38f,.64f,.95f) : new Color(.2f,.4f,.82f);
        public static Color Muted => GameSettings.HighContrast ? new Color(.89f,.94f,1f) : new Color(.56f,.68f,.85f);
        public static Color Red => GameSettings.ColorblindPalette ? new Color(1f,.67f,.23f) : new Color(1f,.3f,.4f);
        public static Color PanelColor => GameSettings.HighContrast ? new Color(.005f,.009f,.025f,1f) : GameSettings.ColorblindPalette ? new Color(.045f,.09f,.18f,.98f) : new Color(.025f,.055f,.14f,.98f);

        public static void EnsureEvents()
        {
            UiInputRouter.Ensure();
        }

        public static Canvas Canvas(Transform parent, string name, int order)
        {
            var canvas = new GameObject(name, typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.transform.SetParent(parent, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = .5f;
            return canvas;
        }

        public static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 1);
            r.anchoredPosition = new Vector2(x, -y); r.sizeDelta = new Vector2(w, h);
            return r;
        }

        public static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        public static Image Block(Transform parent, float x, float y, float w, float h, Color color)
        {
            var im = Rect(parent, "Decoration", x, y, w, h).gameObject.AddComponent<Image>();
            im.color = color; PaletteBinding.Bind(im, color); im.raycastTarget = false; return im;
        }

        public static PixelPanel Panel(Transform parent, string name, float x, float y, float w, float h)
        {
            var p = Rect(parent, name, x, y, w, h).gameObject.AddComponent<PixelPanel>();
            p.raycastTarget = false; return p;
        }

        public static TextMeshProUGUI Label(Transform parent, string value, float x, float y,
            float w, float h, float size = 28, Color? color = null,
            TextAlignmentOptions align = TextAlignmentOptions.Left)
        {
            var t = Rect(parent, "Text", x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
            t.text = value; t.fontSize = size; t.color = color ?? Color.white; t.alignment = align;
            PaletteBinding.Bind(t, t.color);
            t.raycastTarget = false; t.enableAutoSizing = false;
            t.font = ReadableFont.Asset; t.fontStyle = FontStyles.Normal;
            t.overflowMode = TextOverflowModes.Ellipsis;
            return t;
        }

        public static Button Button(Transform parent, string caption, float x, float y, float w, float h,
            UnityAction onClick, bool accent = false)
        {
            var panel = Panel(parent, caption, x, y, w, h);
            panel.raycastTarget = true;
            panel.Border = accent ? Cyan : Blue;
            var button = panel.gameObject.AddComponent<Button>();
            button.targetGraphic = panel;
            var colors = button.colors;
            colors.normalColor = Color.white; colors.highlightedColor = new Color(1.2f,1.2f,1.2f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(.42f,.47f,.56f,.65f);
            button.colors = colors;
            var text = Label(panel.transform, caption, 42, 0, w - 76, h, h < 58 ? 22 : 26,
                null, TextAlignmentOptions.Center);
            // Rótulo de botão nunca quebra linha: em botão estreito a fonte encolhe.
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.enableAutoSizing = true; text.fontSizeMax = text.fontSize; text.fontSizeMin = text.fontSize * .5f;
            var marker = Label(panel.transform, ">", 14, 0, 26, h, 28, Cyan).gameObject;
            marker.SetActive(false);
            var feedback = panel.gameObject.AddComponent<MenuFocus>();
            feedback.Panel = panel; feedback.Marker = marker; feedback.Normal = panel.Border; feedback.Accent = accent;
            button.onClick.AddListener(() => { GameAudio.Play(SoundCue.Confirm, .65f); onClick?.Invoke(); });
            return button;
        }

        public static Slider Slider(Transform parent, float x, float y, float w, float value,
            UnityAction<float> onChange)
        {
            var root = Rect(parent, "Slider", x, y, w, 54);
            var hit = root.gameObject.AddComponent<Image>(); hit.color = Color.clear;
            var track = Block(root, 0, 23, w, 8, new Color(.12f,.23f,.4f));
            var fill = Block(track.transform, 0, 0, w, 8, Cyan);
            Stretch(fill.rectTransform);
            var handle = Block(root, 0, 0, 24, 30, Color.white);
            handle.rectTransform.pivot = new Vector2(.5f,.5f);
            handle.rectTransform.anchorMin = handle.rectTransform.anchorMax = new Vector2(0,.5f);
            handle.rectTransform.anchoredPosition = Vector2.zero;
            handle.raycastTarget = true;
            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform; slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.SetValueWithoutNotify(value);
            slider.onValueChanged.AddListener(onChange);
            return slider;
        }

        /// <summary>Barra vertical arrastável pelo mouse; fora da navegação por teclado.</summary>
        public static Scrollbar Scrollbar(Transform parent, float x, float y, float w, float h)
        {
            var root = Rect(parent, "Scrollbar", x, y, w, h);
            var track = root.gameObject.AddComponent<Image>(); track.color = new Color(.12f,.23f,.4f);
            var area = Rect(root, "Sliding Area", 0, 0, w, h); Stretch(area);
            var handle = Rect(area, "Handle", 0, 0, w, h); Stretch(handle);
            var grip = handle.gameObject.AddComponent<Image>(); grip.color = Cyan; PaletteBinding.Bind(grip, grip.color);
            var bar = root.gameObject.AddComponent<Scrollbar>();
            bar.handleRect = handle; bar.targetGraphic = grip;
            bar.direction = UnityEngine.UI.Scrollbar.Direction.BottomToTop;
            bar.navigation = new Navigation { mode = Navigation.Mode.None };
            return bar;
        }

        public static void Focus(Selectable selectable)
        {
            EnsureEvents();
            EventSystem.current.SetSelectedGameObject(null);
            if (selectable != null) EventSystem.current.SetSelectedGameObject(selectable.gameObject);
        }

        public static void Backdrop(Transform parent)
        {
            Block(parent, 0, 0, 1300, 900, GameSettings.ColorblindPalette ? new Color(.055f,.095f,.17f) : new Color(.015f,.035f,.105f));
            for (int i=0; i<16; i++)
            {
                Block(parent, 26+i*82, 60, 1, 790, new Color(.05f,.1f,.23f));
                Block(parent, 26, 60+i*50, 1248, 1, new Color(.05f,.1f,.23f));
            }
            // Campus geométrico em pixel art: janelas, pórtico e luminárias.
            Block(parent, 54, 525, 480, 235, new Color(.04f,.10f,.24f));
            for(int i=0;i<7;i++)
                for(int j=0;j<3;j++)
                    Block(parent, 78+i*62, 552+j*56, 30, 28,
                        (i+j)%3==0 ? new Color(.75f,.68f,.4f) : new Color(.08f,.22f,.41f));
            Block(parent, 54, 510, 480, 22, Blue);
            Block(parent, 96, 690, 400, 18, Cyan);
            Block(parent, 96, 708, 28, 100, Blue);
            Block(parent, 468, 708, 28, 100, Blue);
            Block(parent, 22, 815, 555, 6, Blue);
            Label(parent, "UNIVERSIDADE DE FORTALEZA", 102, 727, 362, 55, 20,
                Muted, TextAlignmentOptions.Center);
            Label(parent, "</>", 44, 360, 490, 110, 90, Cyan, TextAlignmentOptions.Center);
        }
    }
}
