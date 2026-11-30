using TrueDevLife.Player;
using UnityEngine;

namespace TrueDevLife.Hazards
{
    /// <summary>
    /// Piso escorregadio (café derramado). Enquanto o jogador está em pé sobre ele,
    /// arrancar, frear e virar ficam mais lentos, e o personagem desliza.
    /// Use um collider sólido (não trigger) na layer Ground.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class SlipperyFloor : MonoBehaviour
    {
        [Tooltip("Fração da desaceleração normal. Quanto menor, mais o jogador desliza ao soltar o direcional.")]
        [SerializeField, Range(0.01f, 1f)] float decelerationMultiplier = 0.08f;
        [Tooltip("Fração da aceleração normal. Quanto menor, mais demora para arrancar e virar.")]
        [SerializeField, Range(0.01f, 1f)] float accelerationMultiplier = 0.35f;

        Collider2D floorCollider;
        PlayerController affected;

        void Awake()
        {
            floorCollider = GetComponent<Collider2D>();
            // Placa de aviso: a poça sozinha não deixa claro que o chão escorrega.
            if (GetComponentInChildren<WetFloorSign>() == null)
                WetFloorSign.Place(floorCollider, GetComponentInChildren<SpriteRenderer>());
        }

        void OnCollisionStay2D(Collision2D collision)
        {
            var controller = collision.collider.GetComponentInParent<PlayerController>();
            if (controller == null) return;

            if (IsStandingOnTop(collision))
                Apply(controller);
            else if (controller == affected)
                Release();
        }

        void OnCollisionExit2D(Collision2D collision)
        {
            var controller = collision.collider.GetComponentInParent<PlayerController>();
            if (controller != null && controller == affected)
                Release();
        }

        void OnDisable()
        {
            if (affected != null)
                Release();
        }

        // Pés do jogador no topo do piso (com folga para a penetração da física) = em pé sobre ele.
        // Encostar pela lateral ou por baixo não conta.
        bool IsStandingOnTop(Collision2D collision)
        {
            const float Tolerance = 0.1f;
            return collision.collider.bounds.min.y >= floorCollider.bounds.max.y - Tolerance;
        }

        void Apply(PlayerController controller)
        {
            affected = controller;
            controller.GroundDecelerationMultiplier = decelerationMultiplier;
            controller.GroundAccelerationMultiplier = accelerationMultiplier;
        }

        void Release()
        {
            affected.GroundDecelerationMultiplier = 1f;
            affected.GroundAccelerationMultiplier = 1f;
            affected = null;
        }
    }
}
