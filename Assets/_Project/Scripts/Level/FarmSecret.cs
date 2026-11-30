using TrueDevLife.Core;
using TrueDevLife.UI;
using UnityEngine;

namespace TrueDevLife.Level
{
    /// <summary>
    /// Easter egg do final da fazenda: um objeto escondido fora do caminho obrigatório da fase.
    /// Ao encostar, o jogador lê uma mensagem curta que antecipa o final bom, e o objeto some.
    /// Não afeta o código, o temporizador nem o portal.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class FarmSecret : MonoBehaviour
    {
        [SerializeField, TextArea(2, 4)] string message = "Um pacote de sementes. O que isso faz aqui?";
        [Tooltip("Segundos que a mensagem fica na tela.")]
        [SerializeField] float messageDuration = 6f;
        [Tooltip("Visual que flutua (filho). Vazio = não anima.")]
        [SerializeField] Transform visual;
        [SerializeField] float bobHeight = 0.12f;
        [SerializeField] float bobSpeed = 2f;

        Vector3 visualStart;
        SpriteRenderer glow;
        static Sprite square;

        static readonly Color Tint = new(.70f, 1f, .70f);
        static readonly Color GlowColor = new(.30f, .95f, .45f);

        public string Message => message;
        public bool IsFound { get; private set; }

        void Awake()
        {
            if (visual != null) visualStart = visual.localPosition;
            AddGreenCue();
        }

        /// <summary>Verde = pode ser pego: tinge o sprite e põe um brilho pulsando atrás.</summary>
        void AddGreenCue()
        {
            var art = visual != null ? visual.GetComponent<SpriteRenderer>() : GetComponentInChildren<SpriteRenderer>();
            if (art == null) return;
            art.color = Tint;
            if (square == null)
            {
                var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, name = "Secret Glow" };
                tex.SetPixel(0, 0, Color.white); tex.Apply(false, true);
                square = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(.5f, .5f), 1f);
            }
            var go = new GameObject("Secret Glow");
            go.transform.SetParent(art.transform, false);
            glow = go.AddComponent<SpriteRenderer>();
            glow.sprite = square;
            glow.sortingLayerID = art.sortingLayerID; glow.sortingOrder = art.sortingOrder - 1;
            var size = art.sprite != null ? (Vector2)art.sprite.bounds.size : Vector2.one * .8f;
            go.transform.localPosition = art.sprite != null ? art.sprite.bounds.center : Vector3.zero;
            go.transform.localScale = new Vector3(size.x * 1.3f, size.y * 1.3f, 1);
        }

        void Update()
        {
            if (visual != null)
                visual.localPosition = visualStart + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
            if (glow != null)
            {
                var c = GlowColor;
                c.a = .25f + .25f * (.5f + .5f * Mathf.Sin(Time.time * 4f));
                glow.color = c;
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (IsFound || !other.CompareTag("Player")) return;

            IsFound = true;
            SecretSeeds.Collect(gameObject.scene.name);
            Toast.Show(message, messageDuration);
            gameObject.SetActive(false);
        }
    }
}
