using UnityEngine;

namespace TrueDevLife.CameraSystem
{
    /// <summary>
    /// Câmera que segue o alvo (o protagonista) com suavização.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector2 offset = new(0f, 1.5f);
        [Tooltip("Tempo aproximado, em segundos, para a câmera alcançar o alvo.")]
        [SerializeField] float smoothTime = 0.15f;

        Vector3 velocity;

        public Transform Target
        {
            get => target;
            set => target = value;
        }

        void Start()
        {
            if (target == null)
            {
                var player = GameObject.FindWithTag("Player");
                if (player != null) target = player.transform;
            }

            if (target != null)
                transform.position = GoalPosition();
        }

        void LateUpdate()
        {
            if (target == null) return;
            transform.position = Vector3.SmoothDamp(transform.position, GoalPosition(), ref velocity, smoothTime);
        }

        Vector3 GoalPosition() =>
            new(target.position.x + offset.x, target.position.y + offset.y, transform.position.z);
    }
}
