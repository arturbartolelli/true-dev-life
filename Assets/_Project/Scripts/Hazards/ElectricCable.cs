using UnityEngine;

namespace TrueDevLife.Hazards
{
    /// <summary>
    /// Cabo de alta tensão desencapado. Encostar com ele energizado reinicia a fase (via DamageOnTouch).
    /// Pode ficar sempre energizado ou alternar entre ligado e desligado em ciclo, dando uma janela
    /// para o jogador passar. Ligar o cabo com o jogador em cima também mata, porque o Unity
    /// dispara OnTriggerEnter2D quando o collider é reativado.
    /// </summary>
    [RequireComponent(typeof(Collider2D), typeof(DamageOnTouch))]
    public class ElectricCable : MonoBehaviour
    {
        [Tooltip("Desmarque para o cabo alternar entre ligado e desligado.")]
        [SerializeField] bool alwaysLive = true;
        [SerializeField] float liveDuration = 2f;
        [SerializeField] float offDuration = 1.5f;
        [Tooltip("Atraso do ciclo, em segundos, para dessincronizar cabos vizinhos.")]
        [SerializeField] float cycleOffset;

        [Header("Visual")]
        [SerializeField] Sprite liveSprite;
        [SerializeField] Sprite offSprite;

        Collider2D hazardCollider;
        SpriteRenderer spriteRenderer;
        float elapsed;

        public bool IsLive { get; private set; }

        void Awake()
        {
            hazardCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            // Faíscas enquanto energizado: o sprite sozinho quase não mostra que o cabo dá choque.
            if (GetComponent<CableSparks>() == null) gameObject.AddComponent<CableSparks>();
            SetLive(alwaysLive || ElectricCycle.IsLive(0f, liveDuration, offDuration, cycleOffset));
        }

        void Update()
        {
            elapsed += Time.deltaTime;
            bool live = alwaysLive || ElectricCycle.IsLive(elapsed, liveDuration, offDuration, cycleOffset);
            if (live != IsLive)
                SetLive(live);
        }

        void SetLive(bool live)
        {
            IsLive = live;
            hazardCollider.enabled = live;
            if (spriteRenderer != null)
            {
                var sprite = live ? liveSprite : offSprite;
                if (sprite != null) spriteRenderer.sprite = sprite;
            }
        }
    }

    /// <summary>Ciclo liga/desliga do cabo elétrico. Começa ligado.</summary>
    public static class ElectricCycle
    {
        public static bool IsLive(float time, float liveDuration, float offDuration, float offset)
        {
            float period = liveDuration + offDuration;
            if (period <= 0f) return true;
            if (offDuration <= 0f) return true;
            return Mathf.Repeat(time + offset, period) < liveDuration;
        }
    }
}
