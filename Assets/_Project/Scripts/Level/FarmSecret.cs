using TrueDevLife.UI;
using UnityEngine;

namespace TrueDevLife.Level
{
    /// <summary>
    /// Easter egg do final da fazenda: um objeto escondido fora do caminho obrigatório da fase.
    /// Ao encostar, o jogador lê uma mensagem curta que antecipa o final bom, e o objeto some.
    /// Não afeta o código, o temporizador nem o portal.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class FarmSecret : MonoBehaviour
    {
        [SerializeField, TextArea(2, 4)] string message = "Um pacote de sementes. O que isso faz aqui?";
        [Tooltip("Segundos que a mensagem fica na tela.")]
        [SerializeField] float messageDuration = 6f;
        [Tooltip("Visual que flutua (filho). Vazio = não anima.")]
        [SerializeField] Transform visual;
        [SerializeField] float bobHeight = 0.12f;
        [SerializeField] float bobSpeed = 2f;

        Vector3 visualStart;

        public string Message => message;
        public bool IsFound { get; private set; }

        void Awake()
        {
            if (visual != null) visualStart = visual.localPosition;
        }

        void Update()
        {
            if (visual != null)
                visual.localPosition = visualStart + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (IsFound || !other.CompareTag("Player")) return;

            IsFound = true;
            Toast.Show(message, messageDuration);
            gameObject.SetActive(false);
        }
    }
}
