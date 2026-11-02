using UnityEngine;

namespace TrueDevLife.Enemies
{
    /// <summary>
    /// Decide se o contato com um inimigo foi um pulo na cabeça: o jogador precisa estar caindo
    /// com os pés acima do meio do inimigo. Qualquer outro contato é dano.
    /// </summary>
    public static class StompRule
    {
        public static bool IsStomp(Bounds player, float playerVelocityY, Bounds enemy) =>
            playerVelocityY <= 0f && player.min.y >= enemy.center.y;
    }
}
