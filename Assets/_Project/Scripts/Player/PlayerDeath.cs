using TrueDevLife.Core;
using UnityEngine;

namespace TrueDevLife.Player
{
    /// <summary>
    /// Morte do protagonista. Não há barra de vida: qualquer dano reinicia a fase.
    /// Inimigos e perigos chamam Kill(); a regra de "pular na cabeça" fica no próprio inimigo.
    /// </summary>
    public class PlayerDeath : MonoBehaviour
    {
        public bool IsDead { get; private set; }

        public void Kill() => Kill(DeathCause.Generic);

        /// <param name="cause">O que matou: muda o texto da tela de reinício.</param>
        public void Kill(DeathCause cause)
        {
            if (IsDead || LevelFlow.IsTransitioning) return;
            IsDead = true;
            LevelFlow.RestartLevel(RestartReason.Damage, cause);
        }
    }
}
