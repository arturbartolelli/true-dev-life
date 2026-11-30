using System;
using TrueDevLife.Core;
using TrueDevLife.Player;
using UnityEngine;
using TrueDevLife.Audio;

namespace TrueDevLife.Enemies
{
    /// <summary>
    /// Contato com o jogador, compartilhado pelos inimigos da Sprint 3 (Loop Infinito e Null Pointer).
    /// Pulo na cabeça derrota o inimigo, faz o jogador quicar e soma tempo ao temporizador;
    /// qualquer outro contato mata o jogador. Precisa de um collider trigger no mesmo objeto.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class EnemyContact : MonoBehaviour
    {
        [SerializeField] float bonusSeconds = 10f;
        [Tooltip("Velocidade vertical dada ao jogador ao pular na cabeça do inimigo.")]
        [SerializeField] float stompBounceSpeed = 12f;

        Collider2D hitbox;

        /// <summary>Disparado quando o jogador derrota o inimigo pulando na cabeça.</summary>
        public event Action Defeated;

        public bool IsDefeated { get; private set; }

        void Awake() => hitbox = GetComponent<Collider2D>();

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
                death.Kill(GetComponentInParent<InfiniteLoop>() != null ? DeathCause.InfiniteLoop :
                    GetComponentInParent<NullPointer>() != null ? DeathCause.NullPointer : DeathCause.Generic);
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

            Defeated?.Invoke();
            gameObject.SetActive(false);
        }
    }
}
