using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TrueDevLife.Core;
using TrueDevLife.Audio;
using TrueDevLife.UI;

namespace TrueDevLife.Narrative
{
    /// <summary>
    /// Caixa de diálogo no estilo RPG Maker: ocupa a faixa de baixo da tela, com o retrato de quem fala
    /// numa moldura à esquerda e o nome e a fala à direita; o texto aparece letra por letra com um bipe.
    /// Enter (UI/Submit) ou Espaço (Player/Jump) mostra a fala inteira; apertando de novo, passa para a próxima.
    /// A interface é criada em runtime, como o HUD das fases.
    /// </summary>
    public sealed class DialogueBox : MonoBehaviour
    {
        static Color PanelColor => GameSettings.HighContrast ? new Color(.005f,.009f,.025f,1f) : new Color(.035f,.055f,.15f,.93f);
        static Color FrameColor => GameSettings.HighContrast ? new Color(.85f,.92f,1f) : new Color(.56f,.64f,.82f);
        static Color FrameShadow => new Color(.16f, .21f, .36f);
        static Color NameColor => UiKit.Cyan;

        /// <summary>Altura (em unidades de 1080p) da faixa de baixo coberta pela caixa.</summary>
        public const float AreaHeight = 380f;
        const float Margin = 48f;
        const float Bottom = 36f;
        const float PortraitSize = 340f;
        const float TextBoxHeight = 270f;
        const float TextBoxLeftWithPortrait = Margin + PortraitSize + 18f;
        const float Border = 6f;
        // Ignora apertos logo que a caixa abre, para o Espaço usado para entrar no portal não pular a primeira fala.
        const float InputDelay = 0.25f;

        /// <summary>Multiplicador da velocidade do texto (gancho para a opção da tela de Configurações).</summary>
        public static float TextSpeedMultiplier { get; set; } = 1f;

        [SerializeField] float charactersPerSecond = 40f;
        [Tooltip("Toca o bipe a cada N letras que aparecem.")]
        [SerializeField, Min(1)] int beepEvery = 2;

        /// <summary>Disparado quando a última fala é fechada ou o diálogo é pulado.</summary>
        public event Action Finished;

        /// <summary>Disparado quando uma fala aparece (a tela narrativa usa para trocar o cenário).</summary>
        public event Action<DialogueLine> LineShown;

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
        RectTransform textBox;
        GameObject portraitFrame;
        readonly System.Collections.Generic.List<Image> borders = new();
        readonly System.Collections.Generic.List<Image> fills = new();
        readonly System.Collections.Generic.List<Image> shadows = new();
        Image continueArrow;
        Image portrait;
        TextMeshProUGUI nameLabel;
        TextMeshProUGUI textLabel;
        TextMeshProUGUI continueHint;
        AudioSource audioSource;
        InputAction submitAction;
        InputAction jumpAction;
        Button skipButton;

        public static DialogueBox Create(Transform parent = null)
        {
            var go = new GameObject("Dialogue Box");
            if (parent != null) go.transform.SetParent(parent, false);
            return go.AddComponent<DialogueBox>();
        }

        void Awake()
        {
            GameSettings.Initialize();
            GameInput.Initialize();
            TextSpeedMultiplier = GameSettings.TextSpeed;
            BuildUi();
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;

            submitAction = GameInput.Advance;
            jumpAction = InputSystem.actions?.FindAction("Player/Jump");

            box.SetActive(false);
        }

        void OnEnable()
        {
            GameSettings.Changed += RefreshPreferences;
            GameInput.BindingsChanged += RefreshPreferences;
            if (submitAction != null) submitAction.performed += OnAdvancePressed;
            if (jumpAction != null) jumpAction.performed += OnAdvancePressed;
        }

        void OnDisable()
        {
            GameSettings.Changed -= RefreshPreferences;
            GameInput.BindingsChanged -= RefreshPreferences;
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
            if (IsPlaying && GameSettings.AllowDialogueSkip && !GameMenus.BlocksGameplay)
            {
                GameAudio.Play(SoundCue.Back, .5f);
                GameInput.SuppressThisFrame();
                Finish();
            }
        }

        void Update()
        {
            if (!IsPlaying || GameMenus.BlocksGameplay || GameInput.IsSuppressed) return;

            if (GameSettings.AllowDialogueSkip && Time.unscaledTime >= inputBlockedUntil &&
                GameInput.Skip.WasPressedThisFrame()) { Skip(); return; }

            // Triângulo de "continuar" balança de leve, como nos jogos de RPG Maker.
            if (continueArrow.enabled)
                continueArrow.rectTransform.anchoredPosition = new Vector2(-34f, 26f + 5f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 5f)));

            // unscaledDeltaTime: o texto continua aparecendo mesmo se algo deixar o Time.timeScale em 0.
            // Limitado a 0,1 s: um travamento (carregar cena, gerar fonte) não revela a fala inteira de uma vez.
            int revealed = GameSettings.InstantText ? 0 :
                typewriter.Tick(Mathf.Min(Time.unscaledDeltaTime, .1f), charactersPerSecond * TextSpeedMultiplier);
            if (revealed > 0)
            {
                RefreshText();
                PlayBeep(revealed);
            }
        }

        void OnAdvancePressed(InputAction.CallbackContext _)
        {
            // Uma tecla ligada às duas ações não pode avançar duas falas no mesmo frame.
            if (GameMenus.BlocksGameplay || GameInput.IsSuppressed || !IsPlaying ||
                Time.unscaledTime < inputBlockedUntil || Time.frameCount == lastAdvanceFrame) return;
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
            // Sem retrato, a caixa de texto ocupa a largura toda.
            textBox.offsetMin = new Vector2(sprite != null ? TextBoxLeftWithPortrait : Margin, textBox.offsetMin.y);
            audioSource.pitch = speaker != null ? speaker.BeepPitch : 1f;
            LineShown?.Invoke(line);

            // O tamanho vem do TextMeshPro, que já desconta as tags como <i>.
            textLabel.text = line.Text ?? string.Empty;
            textLabel.ForceMeshUpdate();
            typewriter.Start(textLabel.textInfo.characterCount);
            if (GameSettings.InstantText) typewriter.Complete();
            charactersSinceBeep = 0;
            RefreshText();
        }

        void RefreshText()
        {
            textLabel.maxVisibleCharacters = typewriter.VisibleCharacters;
            continueHint.enabled = continueArrow.enabled = typewriter.IsComplete;
            continueHint.text = GameInput.Display(GameInput.Advance);
        }

        void RefreshPreferences()
        {
            TextSpeedMultiplier = GameSettings.TextSpeed;
            var fill = GameSettings.ColorblindPalette ? UiKit.PanelColor : PanelColor;
            foreach (var f in fills) f.color = fill;
            foreach (var b in borders) b.color = FrameColor;
            foreach (var sh in shadows) sh.color = FrameShadow;
            if (nameLabel != null) nameLabel.color = NameColor;
            if (continueHint != null) continueHint.color = NameColor;
            if (continueArrow != null) continueArrow.color = NameColor;
            if (GameSettings.InstantText && IsPlaying && !typewriter.IsComplete) typewriter.Complete();
            if (skipButton != null)
            {
                skipButton.gameObject.SetActive(GameSettings.AllowDialogueSkip);
                skipButton.GetComponentInChildren<TextMeshProUGUI>().text = "PULAR [" + GameInput.Display(GameInput.Skip) + "]";
            }
            if (continueHint != null) RefreshText();
        }

        void PlayBeep(int revealed)
        {
            if (!GameSettings.DialogueBeeps) return;
            charactersSinceBeep += revealed;
            if (charactersSinceBeep < beepEvery) return;
            charactersSinceBeep = 0;
            if (BeepClip != null)
            {
                audioSource.volume = GameSettings.EffectsVolume * .25f;
                audioSource.PlayOneShot(BeepClip);
            }
            else GameAudio.Play(SoundCue.Dialogue, .17f, audioSource.pitch);
        }

        void Finish()
        {
            dialogue = null;
            box.SetActive(false);
            if (skipButton != null) skipButton.gameObject.SetActive(false);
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
            scaler.matchWidthOrHeight = .5f;
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            UiKit.EnsureEvents();

            // Faixa de baixo, por cima do cenário: moldura do retrato à esquerda (um pouco mais alta)
            // e caixa de texto à direita, como no RPG Maker.
            box = new GameObject("Caixa", typeof(RectTransform));
            box.transform.SetParent(canvas.transform, false);
            Anchor((RectTransform)box.transform, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, AreaHeight));

            var portraitRect = Frame(box.transform, "Retrato");
            portraitFrame = portraitRect.gameObject;
            Anchor(portraitRect, Vector2.zero, Vector2.zero, new Vector2(Margin, Bottom), new Vector2(Margin + PortraitSize, Bottom + PortraitSize));

            portrait = new GameObject("Imagem").AddComponent<Image>();
            portrait.transform.SetParent(portraitFrame.transform, false);
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;
            Anchor(portrait.rectTransform, Vector2.zero, Vector2.one, new Vector2(Border + 4, Border + 4), new Vector2(-Border - 4, -Border - 4));

            textBox = Frame(box.transform, "Texto");
            Anchor(textBox, Vector2.zero, new Vector2(1, 0), new Vector2(TextBoxLeftWithPortrait, Bottom), new Vector2(-Margin, Bottom + TextBoxHeight));

            nameLabel = Text(textBox, "Nome", 30, NameColor, TextAlignmentOptions.TopLeft);
            nameLabel.fontStyle = FontStyles.Bold;
            Anchor(nameLabel.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(44, -70), new Vector2(-44, -26));

            textLabel = Text(textBox, "Fala", 40, Color.white, TextAlignmentOptions.TopLeft);
            textLabel.lineSpacing = 12f;
            Anchor(textLabel.rectTransform, Vector2.zero, Vector2.one, new Vector2(44, 56), new Vector2(-80, -76));
            // Falas longas (como a proposta PJ) diminuem a fonte para caber na caixa, em vez de vazar.
            textLabel.enableAutoSizing = true;
            textLabel.fontSizeMax = 40;
            textLabel.fontSizeMin = 26;

            continueArrow = new GameObject("Continuar").AddComponent<Image>();
            continueArrow.transform.SetParent(textBox, false);
            continueArrow.sprite = DownTriangle();
            continueArrow.raycastTarget = false;
            var arrow = continueArrow.rectTransform;
            arrow.anchorMin = arrow.anchorMax = new Vector2(1, 0);
            arrow.pivot = new Vector2(.5f, 0f);
            arrow.sizeDelta = new Vector2(30, 19);
            arrow.anchoredPosition = new Vector2(-34, 26);

            continueHint = Text(textBox, "ENTER", 20, NameColor, TextAlignmentOptions.BottomRight);
            Anchor(continueHint.rectTransform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-260, 20), new Vector2(-60, 48));
            skipButton = UiKit.Button(canvas.transform, "PULAR DIÁLOGO", 1557, 28, 315, 42, Skip);
            RefreshPreferences();
        }

        /// <summary>
        /// Moldura no estilo das telas de RPG: borda clara, linha interna escura, fundo azul-escuro
        /// e rebites nos cantos. Feita só com Images, para aparecer sempre (em qualquer resolução).
        /// </summary>
        RectTransform Frame(Transform parent, string name)
        {
            var root = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(parent, false);

            var border = Layer(root, "Borda", 0f); borders.Add(border);
            var shadow = Layer(root, "Linha", Border); shadows.Add(shadow);
            var fill = Layer(root, "Fundo", Border + 2f); fills.Add(fill);

            foreach (var corner in new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one })
            {
                var rivet = new GameObject("Rebite").AddComponent<Image>();
                rivet.transform.SetParent(root, false);
                rivet.raycastTarget = false;
                var r = rivet.rectTransform;
                r.anchorMin = r.anchorMax = r.pivot = corner;
                r.sizeDelta = new Vector2(16, 16);
                r.anchoredPosition = new Vector2(corner.x > 0 ? 3 : -3, corner.y > 0 ? 3 : -3);
                borders.Add(rivet);
                var dot = new GameObject("Centro").AddComponent<Image>();
                dot.transform.SetParent(rivet.transform, false);
                dot.raycastTarget = false;
                Anchor(dot.rectTransform, Vector2.zero, Vector2.one, new Vector2(5, 5), new Vector2(-5, -5));
                shadows.Add(dot);
            }
            return root;
        }

        static Image Layer(Transform parent, string name, float inset)
        {
            var image = new GameObject(name).AddComponent<Image>();
            image.transform.SetParent(parent, false);
            image.raycastTarget = false;
            Anchor(image.rectTransform, Vector2.zero, Vector2.one, new Vector2(inset, inset), new Vector2(-inset, -inset));
            return image;
        }

        static Sprite downTriangle;

        /// <summary>Triângulo apontando para baixo, desenhado em runtime (a fonte não tem o caractere ▼).</summary>
        static Sprite DownTriangle()
        {
            if (downTriangle != null) return downTriangle;
            const int W = 16, H = 10;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float half = (y + 1) * (W / 2f) / H;   // linha de baixo (y = 0) é a ponta
                    tex.SetPixel(x, y, Mathf.Abs(x + .5f - W / 2f) <= half ? Color.white : Color.clear);
                }
            tex.Apply();
            downTriangle = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(.5f, 0f), 100f);
            return downTriangle;
        }

        static TextMeshProUGUI Text(Transform parent, string value, float size, Color color, TextAlignmentOptions alignment)
        {
            var text = new GameObject(value).AddComponent<TextMeshProUGUI>();
            text.transform.SetParent(parent, false);
            text.text = value;
            text.fontSize = size;
            text.font = ReadableFont.Asset;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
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
