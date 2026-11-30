using TrueDevLife.Core;
using TrueDevLife.Player;
using UnityEngine;
using TrueDevLife.Audio;

namespace TrueDevLife.Enemies
{
    /// <summary>
    /// Bug de Sintaxe: anda de um lado para o outro e vira ao encontrar parede, beirada
    /// ou o limite da patrulha. Encostar mata o jogador; pular na cabeça derrota o bug,
    /// faz o jogador quicar e soma tempo ao temporizador.
    /// O Rigidbody2D deve ser Kinematic e o collider, trigger: o bug não empurra nem é empurrado.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class SyntaxBug : MonoBehaviour
    {
        const float GroundProbeDepth = 0.3f;

        [Header("Patrulha")]
        [SerializeField] float speed = 2f;
        [SerializeField] bool startMovingRight = true;
        [Tooltip("Distância máxima, para cada lado, a partir da posição inicial. 0 = só vira em paredes e beiradas.")]
        [SerializeField] float patrolRange = 4f;
        [SerializeField] LayerMask groundLayers;
        [Tooltip("Alcance do raio que procura parede à frente.")]
        [SerializeField] float wallProbeDistance = 0.1f;

        [Header("Derrota")]
        [SerializeField] float bonusSeconds = 10f;
        [Tooltip("Velocidade vertical dada ao jogador ao pular na cabeça do bug.")]
        [SerializeField] float stompBounceSpeed = 12f;

        Rigidbody2D body;
        Collider2D hitbox;
        SpriteRenderer spriteRenderer;
        float startX;
        int direction;

        public bool IsDefeated { get; private set; }
        public bool IsMovingRight => direction > 0;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            hitbox = GetComponent<Collider2D>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            startX = body.position.x;
            direction = startMovingRight ? 1 : -1;
        }

        void FixedUpdate()
        {
            if (ShouldTurn())
                direction = -direction;

            body.MovePosition(body.position + new Vector2(direction * speed * Time.fixedDeltaTime, 0f));

            if (spriteRenderer != null)
                spriteRenderer.flipX = !IsMovingRight;
        }

        bool ShouldTurn()
        {
            var bounds = hitbox.bounds;
            float frontX = IsMovingRight ? bounds.max.x : bounds.min.x;

            bool wallAhead = Physics2D.Raycast(
                new Vector2(frontX, bounds.center.y), new Vector2(direction, 0f), wallProbeDistance, groundLayers);

            // O raio sai um pouco acima dos pés para não começar já dentro do chão.
            bool groundAhead = Physics2D.Raycast(
                new Vector2(frontX + direction * wallProbeDistance, bounds.min.y + 0.05f),
                Vector2.down, GroundProbeDepth, groundLayers);

            bool pastLimit = patrolRange > 0f && direction * (body.position.x - startX) >= patrolRange;

            return wallAhead || !groundAhead || pastLimit;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (IsDefeated || LevelFlow.IsTransitioning || !other.CompareTag("Player")) return;

            var playerBody = other.attachedRigidbody;
            float playerVelocityY = playerBody != null ? playerBody.linearVelocity.y : 0f;

            if (StompRule.IsStomp(other.bounds, playerVelocityY, hitbox.bounds))
            {
                Defeat(playerBody);
                return;
            }

            var death = other.GetComponentInParent<PlayerDeath>();
            if (death != null)
                death.Kill(TrueDevLife.Core.DeathCause.SyntaxBug);
        }

        void Defeat(Rigidbody2D playerBody)
        {
            IsDefeated = true;
            LevelStatistics.RecordEnemy();
            GameAudio.Play(SoundCue.Stomp, .8f);

            if (playerBody != null)
            {
                var velocity = playerBody.linearVelocity;
                velocity.y = stompBounceSpeed;
                playerBody.linearVelocity = velocity;
            }

            var timer = LevelTimer.Current;
            if (timer != null)
                timer.AddTime(bonusSeconds);

            gameObject.SetActive(false);
        }
    }
}
