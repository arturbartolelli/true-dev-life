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

        static void TryKill(Collider2D other)
        {
            var death = other.GetComponentInParent<PlayerDeath>();
            if (death != null)
                death.Kill();
        }
    }
}
