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
        [SerializeField] Color liveColor = new(1f, 0.9f, 0.2f);
        [SerializeField] Color offColor = new(0.35f, 0.35f, 0.35f);
        [Tooltip("Velocidade da piscada enquanto energizado.")]
        [SerializeField] float flickerSpeed = 18f;

        Collider2D hazardCollider;
        SpriteRenderer spriteRenderer;
        float elapsed;

        public bool IsLive { get; private set; }

        void Awake()
        {
            hazardCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            SetLive(alwaysLive || ElectricCycle.IsLive(0f, liveDuration, offDuration, cycleOffset));
        }

        void Update()
        {
            elapsed += Time.deltaTime;
            bool live = alwaysLive || ElectricCycle.IsLive(elapsed, liveDuration, offDuration, cycleOffset);
            if (live != IsLive)
                SetLive(live);

            if (spriteRenderer != null && IsLive)
            {
                float flicker = 0.75f + 0.25f * Mathf.Sin(elapsed * flickerSpeed);
                spriteRenderer.color = Color.Lerp(offColor, liveColor, flicker);
            }
        }

        void SetLive(bool live)
        {
            IsLive = live;
            hazardCollider.enabled = live;
            if (spriteRenderer != null)
                spriteRenderer.color = live ? liveColor : offColor;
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
