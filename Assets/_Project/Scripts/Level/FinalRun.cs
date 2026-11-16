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
    /// Fase final: corrida curta até a carteira de trabalho. Não reinicia quando o tempo acaba —
    /// o fim do tempo leva ao final bom (fazenda) e chegar à carteira leva ao final ruim (PJ).
    /// O LevelTimer da cena precisa estar com "Restart On Time Up" desmarcado.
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
        [SerializeField] string timeUpMessage = "O tempo acabou... e tudo bem.";

        readonly FinalRunRace race = new();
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

        void Start() => StartCoroutine(ShowStartMessage());

        /// <summary>Chamado pela carteira de trabalho quando o jogador a alcança.</summary>
        public void ReachWorkCard()
        {
            if (!race.ReachWorkCard()) return;

            if (timer != null) timer.Stop();
            StartCoroutine(FinishRun(reachedMessage, badEndingScene));
        }

        void OnTimeUp()
        {
            if (!race.RunOutOfTime()) return;
            StartCoroutine(FinishRun(timeUpMessage, goodEndingScene));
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
            ShowMessage(startMessage);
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
