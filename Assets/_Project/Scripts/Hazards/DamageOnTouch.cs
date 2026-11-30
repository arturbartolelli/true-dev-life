using TrueDevLife.Player;
using UnityEngine;

namespace TrueDevLife.Hazards
{
    /// <summary>
    /// Mata o jogador ao encostar. Funciona com collider sólido ou trigger
    /// (zona de queda abaixo do mapa, cabos elétricos etc.).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class DamageOnTouch : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other) => TryKill(other);

        void OnCollisionEnter2D(Collision2D collision) => TryKill(collision.collider);

        void TryKill(Collider2D other)
        {
            var death = other.GetComponentInParent<PlayerDeath>();
            if (death != null)
                death.Kill(Cause);
        }

        /// <summary>Cabo elétrico ou zona de queda (KillZone, abaixo do mapa); o resto é dano genérico.</summary>
        TrueDevLife.Core.DeathCause Cause =>
            GetComponent<ElectricCable>() != null ? TrueDevLife.Core.DeathCause.ElectricCable :
            name.StartsWith("KillZone") ? TrueDevLife.Core.DeathCause.Fall : TrueDevLife.Core.DeathCause.Generic;
    }
}
