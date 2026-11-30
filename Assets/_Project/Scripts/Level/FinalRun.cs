using System.Collections;
using TMPro;
using TrueDevLife.Core;
using TrueDevLife.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TrueDevLife.Level
{
    /// <summary>
    /// Fase final: corrida curta até a carteira de trabalho. Pegar a carteira leva ao final ruim (PJ).
    /// Com as 5 sementes secretas, surge atrás da carteira o portal da fazenda: pular a carteira e
    /// entrar nele é "largar tudo" (final bom). Se o tempo acabar sem nenhum dos dois, a corrida recomeça.
    /// O LevelTimer da cena precisa estar com "Restart On Time Up" desmarcado (quem reinicia é o FinalRun).
    /// </summary>
    public class FinalRun : MonoBehaviour
    {
        [SerializeField] LevelTimer timer;

        [Header("Finais")]
        [SerializeField] string badEndingScene = "EndingBad";
        [SerializeField] string goodEndingScene = "EndingGood";
        [Tooltip("Pausa, em segundos, entre a decisão e o carregamento da cena do final.")]
        [SerializeField] float delayBeforeEnding = 1.5f;

        [Header("Mensagens")]
        [SerializeField] string startMessage = "A carteira de trabalho está no fim do corredor. Corra!";
        [SerializeField] float startMessageDuration = 2.5f;
        [SerializeField] string reachedMessage = "CONTRATADO!";
        [SerializeField] string farmMessage = "Largou tudo. Rumo à fazenda!";
        [SerializeField] string portalHint = "Algo brotou atrás da carteira...";

        [Header("Portal da fazenda")]
        [Tooltip("Sprite do portal secreto (portal_fazenda). Aparece só com todas as sementes.")]
        [SerializeField] Sprite farmPortalSprite;
        [Tooltip("Distância, em unidades, entre o fim da carteira e o portal.")]
        [SerializeField] float portalDistance = 3.5f;

        readonly FinalRunRace race = new();
        FarmPortal farmPortal;
        public bool FarmPortalOpen => farmPortal != null;
        TextMeshProUGUI messageLabel;

        public Ending Result => race.Result;

        void Awake()
        {
            if (timer == null) timer = FindFirstObjectByType<LevelTimer>();
            if (timer == null)
                Debug.LogError($"{name}: nenhum LevelTimer na cena; o final bom nunca vai acontecer.", this);
            BuildMessageLabel();
        }

        void OnEnable()
        {
            if (timer != null) timer.TimeUp += OnTimeUp;
        }

        void OnDisable()
        {
            if (timer != null) timer.TimeUp -= OnTimeUp;
        }

        void Start()
        {
            if (FinalRunRace.FarmPortalUnlocked(SecretSeeds.Count, SecretSeeds.Total)) OpenFarmPortal();
            StartCoroutine(ShowStartMessage());
        }

        void OpenFarmPortal()
        {
            var card = FindFirstObjectByType<WorkCard>();
            if (card == null) { Debug.LogWarning($"{name}: sem WorkCard na cena; portal da fazenda não criado.", this); return; }
            var bounds = card.GetComponent<Collider2D>().bounds;
            farmPortal = FarmPortal.Create(this, farmPortalSprite, new Vector2(bounds.max.x + portalDistance, bounds.min.y));
            FitCardToArt(card);
        }

        /// <summary>
        /// A colisão da carteira ia até 2,4 de altura, acima do desenho (≈2,1): pular por cima dela
        /// tinha uma janela de ~5 frames. Com o portal ativo, a colisão passa a seguir o desenho.
        /// </summary>
        const float CardWidthFraction = .7f, CardTopMargin = .35f;

        static void FitCardToArt(WorkCard card)
        {
            var box = card.GetComponent<BoxCollider2D>();
            var art = card.GetComponentInChildren<SpriteRenderer>();
            if (box == null || art == null || art.sprite == null) return;
            // Miolo do desenho: 70% da largura e sem o topo. Medido no Play, a janela de pulo
            // passou de ~6 frames para algo jogável.
            float bottom = box.bounds.min.y;
            float top = Mathf.Min(box.bounds.max.y, art.bounds.max.y) - CardTopMargin;
            float scaleX = Mathf.Max(.0001f, Mathf.Abs(card.transform.lossyScale.x));
            float scaleY = Mathf.Max(.0001f, Mathf.Abs(card.transform.lossyScale.y));
            box.size = new Vector2(art.bounds.size.x * CardWidthFraction / scaleX, (top - bottom) / scaleY);
            box.offset = new Vector2((art.bounds.center.x - card.transform.position.x) / scaleX,
                ((bottom + top) / 2f - card.transform.position.y) / scaleY);
        }

        /// <summary>Chamado pela carteira de trabalho quando o jogador a alcança.</summary>
        public void ReachWorkCard()
        {
            if (!race.ReachWorkCard()) return;

            if (timer != null) timer.Stop();
            StartCoroutine(FinishRun(reachedMessage, badEndingScene));
        }

        /// <summary>Chamado pelo portal da fazenda quando o jogador entra nele.</summary>
        public void EnterFarmPortal()
        {
            if (!race.EnterFarmPortal()) return;

            if (timer != null) timer.Stop();
            StartCoroutine(FinishRun(farmMessage, goodEndingScene));
        }

        // Nem carteira nem portal: não há final, a corrida recomeça.
        void OnTimeUp()
        {
            if (race.RunOutOfTime()) LevelFlow.RestartLevel(RestartReason.Undecided);
        }

        IEnumerator FinishRun(string message, string endingScene)
        {
            StopPlayer();
            ShowMessage(message);
            yield return new WaitForSecondsRealtime(delayBeforeEnding);
            Time.timeScale = 1f;
            SceneManager.LoadScene(endingScene);
        }

        IEnumerator ShowStartMessage()
        {
            ShowMessage(FarmPortalOpen ? startMessage + "\n" + portalHint : startMessage);
            yield return new WaitForSeconds(startMessageDuration);
            if (!race.IsDecided) ShowMessage("");
        }

        static void StopPlayer()
        {
            var player = GameObject.FindWithTag("Player");
            if (player == null) return;

            if (player.TryGetComponent(out PlayerController controller)) controller.enabled = false;
            if (player.TryGetComponent(out Rigidbody2D body)) body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
        }

        void ShowMessage(string message)
        {
            if (messageLabel != null) messageLabel.text = message;
        }

        void BuildMessageLabel()
        {
            var canvas = new GameObject("Final Run Canvas").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 90;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            messageLabel = new GameObject("Message").AddComponent<TextMeshProUGUI>();
            messageLabel.transform.SetParent(canvas.transform, false);
            messageLabel.font = TrueDevLife.UI.ReadableFont.Asset;
            messageLabel.fontSize = 48;
            messageLabel.alignment = TextAlignmentOptions.Center;
            messageLabel.color = Color.white;
            messageLabel.outlineWidth = 0.2f;
            messageLabel.outlineColor = Color.black;
            var rect = messageLabel.rectTransform;
            rect.anchorMin = new Vector2(0f, 0.55f);
            rect.anchorMax = new Vector2(1f, 0.75f);
            rect.offsetMin = new Vector2(80f, 0f);
            rect.offsetMax = new Vector2(-80f, 0f);
        }
    }
}
