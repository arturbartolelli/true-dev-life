using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TrueDevLife.Narrative
{
    /// <summary>
    /// Caixa de diálogo no estilo RPG Maker: fica na parte de baixo da tela, com o nome e o retrato
    /// de quem fala, e o texto aparece letra por letra com um bipe. Enter (UI/Submit) ou Espaço
    /// (Player/Jump) mostra a fala inteira; apertando de novo, passa para a próxima.
    /// A interface é criada em runtime, como o HUD das fases.
    /// </summary>
    public sealed class DialogueBox : MonoBehaviour
    {
        static readonly Color PanelColor = new(0.03f, 0.08f, 0.20f, 0.94f);
        static readonly Color PortraitFrameColor = new(0.04f, 0.16f, 0.38f, 1f);
        static readonly Color NameColor = new(0.05f, 0.90f, 1f, 1f);

        const float PortraitSize = 230f;
        const float TextLeftWithPortrait = 300f;
        const float TextLeftWithoutPortrait = 40f;
        // Ignora apertos logo que a caixa abre, para o Espaço usado para entrar no portal não pular a primeira fala.
        const float InputDelay = 0.25f;

        /// <summary>Multiplicador da velocidade do texto (gancho para a opção da tela de Configurações).</summary>
        public static float TextSpeedMultiplier { get; set; } = 1f;

        [SerializeField] float charactersPerSecond = 40f;
        [Tooltip("Toca o bipe a cada N letras que aparecem.")]
        [SerializeField, Min(1)] int beepEvery = 2;

        /// <summary>Disparado quando a última fala é fechada ou o diálogo é pulado.</summary>
        public event Action Finished;

        /// <summary>Bipe das letras. Vazio = sem som.</summary>
        public AudioClip BeepClip { get; set; }

        public bool IsPlaying => dialogue != null;

        readonly Typewriter typewriter = new();
        Dialogue dialogue;
        int lineIndex;
        int charactersSinceBeep;
        float inputBlockedUntil;
        int lastAdvanceFrame = -1;

        GameObject box;
        GameObject portraitFrame;
        Image portrait;
        TextMeshProUGUI nameLabel;
        TextMeshProUGUI textLabel;
        TextMeshProUGUI continueHint;
        AudioSource audioSource;
        InputAction submitAction;
        InputAction jumpAction;

        public static DialogueBox Create(Transform parent = null)
        {
            var go = new GameObject("Dialogue Box");
            if (parent != null) go.transform.SetParent(parent, false);
            return go.AddComponent<DialogueBox>();
        }

        void Awake()
        {
            BuildUi();
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;

            submitAction = InputSystem.actions?.FindAction("UI/Submit");
            jumpAction = InputSystem.actions?.FindAction("Player/Jump");

            box.SetActive(false);
        }

        void OnEnable()
        {
            if (submitAction != null) submitAction.performed += OnAdvancePressed;
            if (jumpAction != null) jumpAction.performed += OnAdvancePressed;
        }

        void OnDisable()
        {
            if (submitAction != null) submitAction.performed -= OnAdvancePressed;
            if (jumpAction != null) jumpAction.performed -= OnAdvancePressed;
        }

        public void Play(Dialogue dialogueToPlay)
        {
            if (dialogueToPlay == null || dialogueToPlay.Lines.Count == 0)
            {
                Debug.LogWarning($"{name}: diálogo vazio ou não atribuído.", this);
                Finished?.Invoke();
                return;
            }

            dialogue = dialogueToPlay;
            lineIndex = 0;
            inputBlockedUntil = Time.unscaledTime + InputDelay;
            box.SetActive(true);
            ShowLine();
        }

        /// <summary>Com a fala ainda aparecendo, mostra ela inteira; com a fala completa, vai para a próxima.</summary>
        public void Advance()
        {
            if (!IsPlaying) return;

            if (!typewriter.IsComplete)
            {
                typewriter.Complete();
                RefreshText();
                return;
            }

            lineIndex++;
            if (lineIndex >= dialogue.Lines.Count)
                Finish();
            else
                ShowLine();
        }

        /// <summary>Fecha o diálogo inteiro (gancho para a opção de pular diálogos).</summary>
        public void Skip()
        {
            if (IsPlaying) Finish();
        }

        void Update()
        {
            if (!IsPlaying) return;

            // unscaledDeltaTime: o texto continua aparecendo mesmo se algo deixar o Time.timeScale em 0.
            int revealed = typewriter.Tick(Time.unscaledDeltaTime, charactersPerSecond * TextSpeedMultiplier);
            if (revealed > 0)
            {
                RefreshText();
                PlayBeep(revealed);
            }
        }

        void OnAdvancePressed(InputAction.CallbackContext _)
        {
            // Uma tecla ligada às duas ações não pode avançar duas falas no mesmo frame.
            if (Time.unscaledTime < inputBlockedUntil || Time.frameCount == lastAdvanceFrame) return;
            lastAdvanceFrame = Time.frameCount;
            Advance();
        }

        void ShowLine()
        {
            var line = dialogue.Lines[lineIndex];
            var speaker = line.Speaker;
            var sprite = speaker != null ? speaker.Portrait : null;

            nameLabel.text = speaker != null ? speaker.DisplayName : string.Empty;
            portrait.sprite = sprite;
            portraitFrame.SetActive(sprite != null);
            float textLeft = sprite != null ? TextLeftWithPortrait : TextLeftWithoutPortrait;
            nameLabel.rectTransform.offsetMin = new Vector2(textLeft, nameLabel.rectTransform.offsetMin.y);
            textLabel.rectTransform.offsetMin = new Vector2(textLeft, textLabel.rectTransform.offsetMin.y);
            audioSource.pitch = speaker != null ? speaker.BeepPitch : 1f;

            // O tamanho vem do TextMeshPro, que já desconta as tags como <i>.
            textLabel.text = line.Text ?? string.Empty;
            textLabel.ForceMeshUpdate();
            typewriter.Start(textLabel.textInfo.characterCount);
            charactersSinceBeep = 0;
            RefreshText();
        }

        void RefreshText()
        {
            textLabel.maxVisibleCharacters = typewriter.VisibleCharacters;
            continueHint.enabled = typewriter.IsComplete;
        }

        void PlayBeep(int revealed)
        {
            if (BeepClip == null) return;

            charactersSinceBeep += revealed;
            if (charactersSinceBeep < beepEvery) return;
            charactersSinceBeep = 0;
            audioSource.PlayOneShot(BeepClip);
        }

        void Finish()
        {
            dialogue = null;
            box.SetActive(false);
            Finished?.Invoke();
        }

        void BuildUi()
        {
            var canvas = new GameObject("Dialogue Canvas").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            box = new GameObject("Caixa");
            box.transform.SetParent(canvas.transform, false);
            box.AddComponent<Image>().color = PanelColor;
            Anchor(box.GetComponent<RectTransform>(), Vector2.zero, new Vector2(1, 0), new Vector2(60, 40), new Vector2(-60, 330));

            portraitFrame = new GameObject("Retrato");
            portraitFrame.transform.SetParent(box.transform, false);
            portraitFrame.AddComponent<Image>().color = PortraitFrameColor;
            var frameRect = portraitFrame.GetComponent<RectTransform>();
            frameRect.anchorMin = frameRect.anchorMax = new Vector2(0, 0.5f);
            frameRect.pivot = new Vector2(0, 0.5f);
            frameRect.anchoredPosition = new Vector2(30, 0);
            frameRect.sizeDelta = new Vector2(PortraitSize, PortraitSize);

            portrait = new GameObject("Imagem").AddComponent<Image>();
            portrait.transform.SetParent(portraitFrame.transform, false);
            portrait.preserveAspect = true;
            Anchor(portrait.rectTransform, Vector2.zero, Vector2.one, new Vector2(8, 8), new Vector2(-8, -8));

            nameLabel = Text(box.transform, "Nome", 34, NameColor, TextAlignmentOptions.TopLeft);
            nameLabel.fontStyle = FontStyles.Bold;
            Anchor(nameLabel.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(TextLeftWithPortrait, -62), new Vector2(-40, -16));

            textLabel = Text(box.transform, "Fala", 36, Color.white, TextAlignmentOptions.TopLeft);
            Anchor(textLabel.rectTransform, Vector2.zero, Vector2.one, new Vector2(TextLeftWithPortrait, 56), new Vector2(-40, -72));
            // Falas longas (como a proposta PJ) diminuem a fonte para caber na caixa, em vez de vazar.
            textLabel.enableAutoSizing = true;
            textLabel.fontSizeMax = 36;
            textLabel.fontSizeMin = 26;

            continueHint = Text(box.transform, "ENTER >", 24, NameColor, TextAlignmentOptions.BottomRight);
            Anchor(continueHint.rectTransform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-220, 14), new Vector2(-28, 50));
        }

        static TextMeshProUGUI Text(Transform parent, string value, float size, Color color, TextAlignmentOptions alignment)
        {
            var text = new GameObject(value).AddComponent<TextMeshProUGUI>();
            text.transform.SetParent(parent, false);
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            return text;
        }

        static void Anchor(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }
    }
}
