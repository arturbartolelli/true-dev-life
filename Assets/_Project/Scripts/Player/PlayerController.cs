using UnityEngine;
using UnityEngine.InputSystem;
using TrueDevLife.Audio;
using TrueDevLife.Core;
using TrueDevLife.UI;

namespace TrueDevLife.Player
{
    /// <summary>
    /// Movimento horizontal e pulo do protagonista.
    /// Lê as ações "Player/Move" e "Player/Jump" das project-wide actions (InputSystem_Actions),
    /// assim o remapeamento de teclas da tela de controles vale aqui automaticamente.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movimento")]
        [SerializeField] float maxSpeed = 7f;
        [SerializeField] float acceleration = 70f;
        [SerializeField] float deceleration = 80f;
        [Tooltip("Fração da aceleração aplicada no ar.")]
        [SerializeField, Range(0f, 1f)] float airControl = 0.7f;

        [Header("Pulo")]
        [Tooltip("Altura máxima do pulo, em unidades do mundo, segurando o botão.")]
        [SerializeField] float jumpHeight = 3.2f;
        [Tooltip("Multiplica a velocidade de subida quando o botão é solto antes do pico.")]
        [SerializeField, Range(0f, 1f)] float jumpCutMultiplier = 0.45f;
        [Tooltip("Tempo, em segundos, em que ainda dá para pular depois de sair da borda.")]
        [SerializeField] float coyoteTime = 0.1f;
        [Tooltip("Tempo, em segundos, em que um pulo apertado antes de tocar o chão ainda conta.")]
        [SerializeField] float jumpBufferTime = 0.12f;
        [Tooltip("Multiplica a gravidade durante a queda, para o pulo não parecer flutuante.")]
        [SerializeField] float fallGravityMultiplier = 1.8f;
        [SerializeField] float maxFallSpeed = 18f;

        [Header("Chão")]
        [SerializeField] LayerMask groundLayers;

        Rigidbody2D body;
        SpriteRenderer spriteRenderer;
        Animator animator;
        InputAction moveAction;
        InputAction jumpAction;
        ContactFilter2D groundFilter;
        float baseGravityScale;

        float moveInput;
        float coyoteTimer;
        float jumpBufferTimer;
        bool jumpCutRequested;
        bool isJumping;

        public bool IsGrounded { get; private set; }
        public bool IsFacingRight { get; private set; } = true;
        public Vector2 Velocity => body.linearVelocity;
        public float MoveInput => moveInput;

        /// <summary>
        /// Multiplicador da desaceleração no chão. O piso escorregadio (SlipperyFloor) reduz este valor.
        /// </summary>
        public float GroundDecelerationMultiplier { get; set; } = 1f;

        /// <summary>
        /// Multiplicador da aceleração no chão. O piso escorregadio (SlipperyFloor) reduz este valor.
        /// </summary>
        public float GroundAccelerationMultiplier { get; set; } = 1f;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            baseGravityScale = body.gravityScale;
            animator = GetComponentInChildren<Animator>();

            moveAction = InputSystem.actions.FindAction("Player/Move", throwIfNotFound: true);
            jumpAction = InputSystem.actions.FindAction("Player/Jump", throwIfNotFound: true);

            // Só conta como chão o contato cuja normal aponta para cima (ignora paredes e teto).
            groundFilter = new ContactFilter2D();
            groundFilter.SetLayerMask(groundLayers);
            groundFilter.SetNormalAngle(45f, 135f);
        }

        // O pulo usa os callbacks da ação em vez de WasPressedThisFrame: assim nenhum
        // aperto ou soltura se perde, mesmo que caia entre dois frames.
        void OnEnable()
        {
            jumpAction.performed += OnJumpPerformed;
            jumpAction.canceled += OnJumpCanceled;
        }

        void OnDisable()
        {
            jumpAction.performed -= OnJumpPerformed;
            jumpAction.canceled -= OnJumpCanceled;
        }

        void OnJumpPerformed(InputAction.CallbackContext _)
        {
            if (GameMenus.BlocksGameplay || Time.timeScale <= 0f || GameInput.IsSuppressed || LevelFlow.IsTransitioning) return;
            jumpBufferTimer = jumpBufferTime;
            jumpCutRequested = false;
        }

        void OnJumpCanceled(InputAction.CallbackContext _) => jumpCutRequested = true;

void Update()
{
    if (GameMenus.BlocksGameplay || GameInput.IsSuppressed || LevelFlow.IsTransitioning)
    {
        moveInput = 0f; jumpBufferTimer = 0f; jumpCutRequested = false;
        return;
    }
    moveInput = moveAction.ReadValue<Vector2>().x;
    jumpBufferTimer -= Time.deltaTime;
    UpdateFacing();

    if (animator != null)
{
    animator.SetBool("isRunning", Mathf.Abs(moveInput) > 0.01f);
    animator.SetBool("isGrounded", IsGrounded);
}
}

        void FixedUpdate()
        {
            UpdateGrounded();
            ApplyHorizontalMovement();
            ApplyJump();
            ApplyGravity();
        }

        void UpdateGrounded()
        {
            IsGrounded = body.IsTouching(groundFilter);

            if (IsGrounded && body.linearVelocity.y <= 0.01f)
            {
                isJumping = false;
                coyoteTimer = coyoteTime;
            }
            else
            {
                coyoteTimer -= Time.fixedDeltaTime;
            }
        }

        void ApplyHorizontalMovement()
        {
            var velocity = body.linearVelocity;
            float targetSpeed = moveInput * maxSpeed;
            bool accelerating = Mathf.Abs(moveInput) > 0.01f;

            float rate = accelerating ? acceleration : deceleration;
            if (!IsGrounded)
                rate *= airControl;
            else
                rate *= accelerating ? GroundAccelerationMultiplier : GroundDecelerationMultiplier;

            velocity.x = Mathf.MoveTowards(velocity.x, targetSpeed, rate * Time.fixedDeltaTime);
            body.linearVelocity = velocity;
        }

        void ApplyJump()
        {
            if (jumpBufferTimer > 0f && coyoteTimer > 0f && !isJumping)
            {
                float gravity = Mathf.Abs(Physics2D.gravity.y) * baseGravityScale;
                var velocity = body.linearVelocity;
                velocity.y = Mathf.Sqrt(2f * gravity * jumpHeight);
                body.linearVelocity = velocity;

                isJumping = true;
                GameAudio.Play(SoundCue.Jump, .3f);
                jumpBufferTimer = 0f;
                coyoteTimer = 0f;
            }

            if (jumpCutRequested)
            {
                if (isJumping && body.linearVelocity.y > 0f)
                {
                    var velocity = body.linearVelocity;
                    velocity.y *= jumpCutMultiplier;
                    body.linearVelocity = velocity;
                }
                jumpCutRequested = false;
            }
        }

        void ApplyGravity()
        {
            bool falling = body.linearVelocity.y < 0f;
            body.gravityScale = falling ? baseGravityScale * fallGravityMultiplier : baseGravityScale;

            // A física soma a gravidade depois deste FixedUpdate; o limite já desconta esse passo
            // para a velocidade final não passar de maxFallSpeed.
            float gravityStep = Mathf.Abs(Physics2D.gravity.y) * body.gravityScale * Time.fixedDeltaTime;
            float minVelocityY = -maxFallSpeed + gravityStep;
            if (body.linearVelocity.y < minVelocityY)
            {
                var velocity = body.linearVelocity;
                velocity.y = minVelocityY;
                body.linearVelocity = velocity;
            }
        }

        void UpdateFacing()
        {
            if (moveInput > 0.01f) IsFacingRight = true;
            else if (moveInput < -0.01f) IsFacingRight = false;

            if (spriteRenderer != null)
                spriteRenderer.flipX = !IsFacingRight;
        }
    }
}
