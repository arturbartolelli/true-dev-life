using TMPro;
using TrueDevLife.Core;
using TrueDevLife.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TrueDevLife.Narrative
{
    public class NarrativeScreen : MonoBehaviour
    {
        const float Duration = 10f;
        const float InputGracePeriod = .25f;

        [SerializeField] Sprite backdrop;
        [SerializeField] Sprite farmThought;
        [SerializeField] string title;
        [SerializeField, TextArea] string caption;
        [SerializeField] string nextScene;

        RectTransform frame;
        RectTransform artwork;
        RectTransform timeRemaining;
        CanvasGroup thought;
        CanvasGroup fade;
        Image[] lights;
        float startedAt;
        bool continueRequested;
        bool finished;

        void Start()
        {
            GameInput.Initialize();
            UiKit.EnsureEvents();
            var canvas = UiKit.Canvas(transform, "Vinheta", 40);
            var background = canvas.gameObject.AddComponent<Image>();
            background.color = new Color(.015f, .02f, .04f);
            background.raycastTarget = false;

            frame = UiKit.Rect(canvas.transform, "Quadro", 0, 0, 1920, 1080);
            frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(.5f, .5f);
            frame.anchoredPosition = Vector2.zero;
            var viewport = UiKit.Rect(frame, "Área da imagem", 0, 0, 1920, 1080);
            viewport.gameObject.AddComponent<RectMask2D>();
            artwork = Picture(viewport, "Cenário", backdrop, -20, -12, 1960, 1104);

            if (farmThought != null) BuildThought();
            if (nextScene == "Credits") BuildEndingLights();

            var panel = UiKit.Panel(frame, "Legenda", 112, 794, 1696, 212);
            UiKit.Label(panel.transform, title, 40, 14, 1580, 60, 40, UiKit.Cyan);
            UiKit.Label(panel.transform, caption, 40, 77, 1570, 68, 32);
            UiKit.Label(panel.transform, "Espaço ou botão de confirmação", 40, 153, 1080, 42, 22, UiKit.Muted);
            var continueButton = UiKit.Button(panel.transform, "CONTINUAR", 1308, 142, 348, 48,
                QueueContinue, accent: true);
            UiKit.Focus(continueButton);
            timeRemaining = UiKit.Block(panel.transform, 40, 197, 1616, 3, UiKit.Cyan).rectTransform;

            fade = canvas.gameObject.AddComponent<CanvasGroup>();
            fade.alpha = 0;
            startedAt = Time.unscaledTime;
            GameInput.Advance.performed += RequestContinue;
            GameInput.Skip.performed += RequestContinue;
            GameInput.CinematicContinue.performed += RequestContinue;
        }

        void BuildThought()
        {
            var bubble = UiKit.Rect(frame, "Pensamento na fazenda", 780, 76, 425, 246);
            thought = bubble.gameObject.AddComponent<CanvasGroup>();
            thought.alpha = 0f;
            var border = UiKit.Panel(bubble, "Balão", 0, 0, 425, 246);
            border.Border = new Color(1f, .89f, .72f);
            Picture(border.transform, "Vista da fazenda", farmThought, 12, 12, 401, 222);
            UiKit.Block(bubble, -30, 211, 20, 20, Color.white);
            UiKit.Block(bubble, -56, 239, 12, 12, Color.white);
            UiKit.Block(bubble, -76, 260, 7, 7, Color.white);
        }

        void BuildEndingLights()
        {
            lights = new Image[farmThought != null ? 3 : 7];
            for (int i = 0; i < lights.Length; i++)
            {
                bool office = farmThought != null;
                float x = office ? 731 + 19 * i : 390 + 173 * i;
                float y = office ? 365 + 7 * (i % 2) : 616 - (i % 3) * 48;
                lights[i] = UiKit.Block(artwork, x, y, office ? 13 : 6, 4,
                    office ? new Color(.52f, .93f, 1f) : new Color(1f, .91f, .56f));
            }
        }

        static RectTransform Picture(Transform parent, string name, Sprite sprite, float x, float y, float w, float h)
        {
            var rect = UiKit.Rect(parent, name, x, y, w, h);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return rect;
        }

        void Update()
        {
            var size = ((RectTransform)frame.parent).rect.size;
            frame.localScale = Vector3.one * Mathf.Min(size.x / 1920f, size.y / 1080f);
            float elapsed = Time.unscaledTime - startedAt;
            float progress = Mathf.Clamp01(elapsed / Duration);
            artwork.localScale = Vector3.one * (1f + .035f * progress);
            artwork.anchoredPosition = new Vector2(-20 - 9 * progress, 12 + 12 * progress);
            fade.alpha = Mathf.Clamp01(elapsed / .38f);
            timeRemaining.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 1616f * (1f - progress));
            if (thought != null)
            {
                thought.alpha = Mathf.SmoothStep(0f, 1f, (elapsed - .8f) / 1.1f);
                thought.transform.localScale = Vector3.one * (1f + .018f * Mathf.Sin(elapsed * 2f));
            }

            if (lights != null)
            {
                for (int i = 0; i < lights.Length; i++)
                {
                    var color = lights[i].color;
                    color.a = .22f + .58f * Mathf.Max(0f, Mathf.Sin(elapsed * 2.3f + i * 1.9f));
                    lights[i].color = color;
                    if (farmThought == null)
                        lights[i].rectTransform.localPosition = new Vector3(
                            390 + 173 * i + 12 * Mathf.Sin(elapsed + i),
                            -616 + (i % 3) * 48 + 14 * Mathf.Sin(elapsed * 1.3f + i));
                }
            }

            if (elapsed >= Duration || continueRequested)
                Continue();
        }

        void RequestContinue(InputAction.CallbackContext context) => QueueContinue();

        void QueueContinue()
        {
            if (!GameInput.IsSuppressed && Time.unscaledTime - startedAt >= InputGracePeriod)
                continueRequested = true;
        }

        void OnDestroy()
        {
            if (GameInput.Advance != null) GameInput.Advance.performed -= RequestContinue;
            if (GameInput.Skip != null) GameInput.Skip.performed -= RequestContinue;
            if (GameInput.CinematicContinue != null) GameInput.CinematicContinue.performed -= RequestContinue;
        }

        void Continue()
        {
            if (finished) return;
            finished = true;
            GameInput.SuppressThisFrame();
            if (string.IsNullOrEmpty(nextScene))
                LevelFlow.CompleteLevel();
            else
                SceneManager.LoadScene(nextScene);
        }
    }
}
