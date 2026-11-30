using TrueDevLife.Core;
using TrueDevLife.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TrueDevLife.Narrative
{
    /// <summary>
    /// Tela narrativa entre as fases (e nas cenas dos finais), no estilo RPG Maker: o cenário ocupa a parte
    /// de cima da tela e as falas do roteiro aparecem na caixa de diálogo embaixo, com o retrato de quem fala.
    /// Uma fala pode trocar o cenário (ex.: do corredor para o laboratório). No fim do diálogo, carrega a cena seguinte.
    /// </summary>
    public class NarrativeScreen : MonoBehaviour
    {
        [Tooltip("Cenário mostrado no início. Cada fala pode trocar por outro.")]
        [SerializeField] Sprite backdrop;
        [SerializeField] Dialogue dialogue;
        [Tooltip("Cena carregada no fim do diálogo. Vazio = a próxima cena do Build Settings.")]
        [SerializeField] string nextScene;
        [Tooltip("Bipe tocado enquanto as letras aparecem. Vazio = bipe padrão do jogo.")]
        [SerializeField] AudioClip beep;

        RectTransform viewport;
        Image artwork;
        Image fill;
        DialogueBox box;
        bool finished;

        void Start()
        {
            GameInput.Initialize();

            var canvas = UiKit.Canvas(transform, "Cenário", 40);
            var background = canvas.gameObject.AddComponent<Image>();
            background.color = new Color(.015f, .02f, .04f);
            background.raycastTarget = false;

            // O cenário ocupa a tela inteira; a caixa de diálogo fica por cima, na parte de baixo.
            viewport = new GameObject("Área do cenário", typeof(RectTransform)).GetComponent<RectTransform>();
            viewport.SetParent(canvas.transform, false);
            viewport.anchorMin = Vector2.zero;
            viewport.anchorMax = Vector2.one;
            viewport.offsetMin = viewport.offsetMax = Vector2.zero;
            viewport.gameObject.AddComponent<RectMask2D>();

            // Cópia escurecida do cenário, esticada atrás: preenche as sobras quando a tela
            // tem outra proporção que a imagem, sem faixas pretas.
            fill = new GameObject("Preenchimento").AddComponent<Image>();
            fill.transform.SetParent(viewport, false);
            fill.raycastTarget = false;
            fill.color = new Color(.28f, .3f, .38f);

            artwork = new GameObject("Imagem").AddComponent<Image>();
            artwork.transform.SetParent(viewport, false);
            artwork.raycastTarget = false;
            ShowBackdrop(backdrop);

            box = DialogueBox.Create(transform);
            box.BeepClip = beep;
            box.LineShown += OnLineShown;
            box.Finished += OnFinished;
            box.Play(dialogue);
        }

        void OnDestroy()
        {
            if (box == null) return;
            box.LineShown -= OnLineShown;
            box.Finished -= OnFinished;
        }

        // A tela pode mudar de tamanho (janela/tela cheia): o cenário é refeito a cada quadro, sem distorcer.
        void LateUpdate() => FitArtwork();

        void OnLineShown(DialogueLine line)
        {
            if (line.Backdrop != null) ShowBackdrop(line.Backdrop);
        }

        void ShowBackdrop(Sprite sprite)
        {
            artwork.sprite = fill.sprite = sprite;
            artwork.enabled = fill.enabled = sprite != null;
            FitArtwork();
        }

        void FitArtwork()
        {
            if (artwork == null || artwork.sprite == null) return;
            Vector2 area = viewport.rect.size;
            Vector2 size = artwork.sprite.rect.size;
            // A imagem aparece inteira (sem zoom nem corte), centralizada na horizontal e presa no topo;
            // a parte de baixo fica atrás da caixa de diálogo.
            Place(artwork.rectTransform, size * Mathf.Min(area.x / size.x, area.y / size.y));
            // O preenchimento cobre a tela toda (pode cortar), só para não sobrar preto nas laterais.
            Place(fill.rectTransform, size * Mathf.Max(area.x / size.x, area.y / size.y));
        }

        static void Place(RectTransform rect, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
        }

        void OnFinished()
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
