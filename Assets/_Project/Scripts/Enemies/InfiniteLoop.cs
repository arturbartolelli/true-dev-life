using UnityEngine;

namespace TrueDevLife.Enemies
{
    /// <summary>
    /// Loop Infinito: inimigo voador que repete para sempre um voo em forma de "∞"
    /// em volta da posição inicial, varrendo a área que o jogador precisa atravessar.
    /// O contato (dano ou derrota por pulo na cabeça) fica no EnemyContact.
    /// O Rigidbody2D deve ser Kinematic e o collider, trigger.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(EnemyContact))]
    public class InfiniteLoop : MonoBehaviour
    {
        [Tooltip("Largura total do \"∞\", em unidades do mundo.")]
        [SerializeField] float width = 6f;
        [Tooltip("Altura total do \"∞\", em unidades do mundo.")]
        [SerializeField] float height = 2f;
        [Tooltip("Segundos para completar uma volta.")]
        [SerializeField] float loopDuration = 4f;
        [Tooltip("Fase inicial (0 a 1). Use valores diferentes para dessincronizar vários loops na mesma fase.")]
        [SerializeField, Range(0f, 1f)] float startPhase;

        Rigidbody2D body;
        SpriteRenderer spriteRenderer;
        Vector2 center;
        float phase;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            center = body.position;
            phase = startPhase;
            body.position = center + LoopPath.Offset(phase, width, height);
        }

        void FixedUpdate()
        {
            if (loopDuration <= 0f) return;

            phase = Mathf.Repeat(phase + Time.fixedDeltaTime / loopDuration, 1f);
            var next = center + LoopPath.Offset(phase, width, height);

            if (spriteRenderer != null && !Mathf.Approximately(next.x, body.position.x))
                spriteRenderer.flipX = next.x < body.position.x;

            body.MovePosition(next);
        }

        void OnDrawGizmosSelected()
        {
            Vector2 origin = Application.isPlaying ? center : (Vector2)transform.position;
            Gizmos.color = Color.magenta;
            const int Steps = 48;
            var previous = origin + LoopPath.Offset(0f, width, height);
            for (int i = 1; i <= Steps; i++)
            {
                var point = origin + LoopPath.Offset(i / (float)Steps, width, height);
                Gizmos.DrawLine(previous, point);
                previous = point;
            }
        }
    }
}
