using TMPro;
using UnityEngine;

namespace TrueDevLife.Code
{
    /// <summary>
    /// Fragmento de código coletável. Ao encostar, o jogador entrega a linha ao LevelCodeManager.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CodeBlock : MonoBehaviour
    {
        [SerializeField] string line = "x = 5";
        [SerializeField] TMP_Text label;

        public string Line
        {
            get => line;
            set
            {
                line = value;
                RefreshLabel();
            }
        }

        void Awake() => RefreshLabel();

        void OnValidate() => RefreshLabel();

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            var manager = LevelCodeManager.Current;
            if (manager == null)
            {
                Debug.LogWarning($"{name}: nenhum LevelCodeManager na cena.", this);
                return;
            }

            if (manager.Collect(line))
                gameObject.SetActive(false);
        }

        void RefreshLabel()
        {
            if (label != null)
                label.text = line;
        }
    }
}
