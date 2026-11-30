using UnityEngine;

namespace TrueDevLife.Level
{
    /// <summary>
    /// A carteira de trabalho no fim do corredor da fase final. Flutua no lugar e avisa o
    /// FinalRun quando o jogador encosta nela.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class WorkCard : MonoBehaviour
    {
        [SerializeField] FinalRun finalRun;
        [Tooltip("Visual que flutua (filho). Vazio = não anima.")]
        [SerializeField] Transform visual;
        [SerializeField] float bobHeight = 0.15f;
        [SerializeField] float bobSpeed = 2.5f;

        Vector3 visualStart;

        void Awake()
        {
            if (finalRun == null) finalRun = FindFirstObjectByType<FinalRun>();
            if (visual != null) visualStart = visual.localPosition;
        }

        void Update()
        {
            if (visual != null)
                visual.localPosition = visualStart + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (finalRun != null && other.CompareTag("Player"))
                finalRun.ReachWorkCard();
        }
    }
}
