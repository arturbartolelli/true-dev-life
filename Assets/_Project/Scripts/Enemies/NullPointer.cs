using UnityEngine;

namespace TrueDevLife.Enemies
{
    /// <summary>
    /// Null Pointer: sombra invisível que surge de repente quando o jogador chega perto,
    /// avança em linha reta na direção dele e some, voltando a se esconder no ponto de origem.
    /// Antes do bote há um aviso curto (a sombra aparece semitransparente) para o jogador poder reagir.
    /// Só causa dano (e só pode ser derrotado) enquanto está visível.
    /// O Rigidbody2D deve ser Kinematic e o collider, trigger.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(EnemyContact), typeof(Collider2D))]
    public class NullPointer : MonoBehaviour
    {
        public enum State { Hidden, Warning, Dashing, Vanishing, Cooldown }

        [Header("Detecção")]
        [Tooltip("Distância horizontal em que o jogador é percebido.")]
        [SerializeField] float detectionRange = 5f;
        [Tooltip("Diferença de altura máxima entre o jogador e a sombra para ela atacar.")]
        [SerializeField] float detectionHeight = 1.5f;

        [Header("Ataque")]
        [Tooltip("Segundos de aviso antes do bote.")]
        [SerializeField] float warningTime = 0.4f;
        [SerializeField] float dashSpeed = 11f;
        [SerializeField] float dashDistance = 7f;
        [Tooltip("Segundos para a sombra sumir depois do bote.")]
        [SerializeField] float vanishTime = 0.25f;
        [Tooltip("Segundos escondida antes de poder atacar de novo.")]
        [SerializeField] float cooldown = 1.5f;
        [SerializeField] LayerMask groundLayers;
        [Tooltip("Alcance do raio que procura parede à frente durante o bote.")]
        [SerializeField] float wallProbeDistance = 0.1f;

        [Header("Visual")]
        [SerializeField, Range(0f, 1f)] float warningAlpha = 0.35f;

        Rigidbody2D body;
        Collider2D hitbox;
        SpriteRenderer spriteRenderer;
        Transform player;
        Vector2 home;
        Color baseColor = Color.white;
        float stateTimer;
        float dashStartX;
        int direction = 1;

        public State CurrentState { get; private set; } = State.Hidden;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            hitbox = GetComponent<Collider2D>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null)
                baseColor = spriteRenderer.color;
            home = body.position;
        }

        void Start()
        {
            var playerObject = GameObject.FindWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
            else
                Debug.LogWarning($"{name}: nenhum objeto com a tag Player; o Null Pointer não vai atacar.", this);

            EnterState(State.Hidden);
        }

        void FixedUpdate()
        {
            stateTimer -= Time.fixedDeltaTime;

            switch (CurrentState)
            {
                case State.Hidden:
                    if (player != null && IsPlayerInRange(home, player.position, detectionRange, detectionHeight))
                    {
                        direction = player.position.x >= home.x ? 1 : -1;
                        EnterState(State.Warning);
                    }
                    break;

                case State.Warning:
                    if (stateTimer <= 0f)
                        EnterState(State.Dashing);
                    break;

                case State.Dashing:
                    Dash();
                    break;

                case State.Vanishing:
                    SetAlpha(Mathf.Clamp01(stateTimer / vanishTime));
                    if (stateTimer <= 0f)
                        EnterState(State.Cooldown);
                    break;

                case State.Cooldown:
                    if (stateTimer <= 0f)
                        EnterState(State.Hidden);
                    break;
            }
        }

        /// <summary>
        /// O jogador está perto o bastante, na horizontal e na vertical, para a sombra atacar.
        /// </summary>
        public static bool IsPlayerInRange(Vector2 shadow, Vector2 player, float range, float height) =>
            Mathf.Abs(player.x - shadow.x) <= range && Mathf.Abs(player.y - shadow.y) <= height;

        void Dash()
        {
            bool travelledEnough = Mathf.Abs(body.position.x - dashStartX) >= dashDistance;
            if (travelledEnough || WallAhead())
            {
                EnterState(State.Vanishing);
                return;
            }

            body.MovePosition(body.position + new Vector2(direction * dashSpeed * Time.fixedDeltaTime, 0f));
        }

        bool WallAhead()
        {
            var bounds = hitbox.bounds;
            float frontX = direction > 0 ? bounds.max.x : bounds.min.x;
            return Physics2D.Raycast(
                new Vector2(frontX, bounds.center.y), new Vector2(direction, 0f), wallProbeDistance, groundLayers);
        }

        void EnterState(State state)
        {
            CurrentState = state;

            switch (state)
            {
                case State.Hidden:
                    body.position = home;
                    hitbox.enabled = false;
                    SetAlpha(0f);
                    break;

                case State.Warning:
                    stateTimer = warningTime;
                    hitbox.enabled = false;
                    if (spriteRenderer != null)
                        spriteRenderer.flipX = direction < 0;
                    SetAlpha(warningAlpha);
                    break;

                case State.Dashing:
                    dashStartX = body.position.x;
                    hitbox.enabled = true;
                    SetAlpha(1f);
                    break;

                case State.Vanishing:
                    stateTimer = vanishTime;
                    hitbox.enabled = false;
                    break;

                case State.Cooldown:
                    stateTimer = cooldown;
                    body.position = home;
                    SetAlpha(0f);
                    break;
            }
        }

        void SetAlpha(float alpha)
        {
            if (spriteRenderer == null) return;
            var color = baseColor;
            color.a = baseColor.a * alpha;
            spriteRenderer.color = color;
        }

        void OnDrawGizmosSelected()
        {
            Vector2 origin = Application.isPlaying ? home : (Vector2)transform.position;
            Gizmos.color = new Color(0.4f, 0.4f, 1f);
            Gizmos.DrawWireCube(origin, new Vector3(detectionRange * 2f, detectionHeight * 2f));
            Gizmos.color = Color.red;
            Gizmos.DrawLine(origin + Vector2.left * dashDistance, origin + Vector2.right * dashDistance);
        }
    }
}
