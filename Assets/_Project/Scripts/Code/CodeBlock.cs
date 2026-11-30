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
            if (label == null) return;
            // Fora do Play o rótulo guarda a linha pura: o texto compacto (com marcação de rich text)
            // gravado nas cenas deixava a cena "modificada" só de abrir.
            label.text = Application.isPlaying ? DisplayText(line) : line;
        }

        /// <summary>Largura do recuo no bloco, por nível de indentação (4 espaços), em em.</summary>
        public const float IndentWidthEm = .8f;

        /// <summary>
        /// Texto exibido no bloco: a indentação continua visível, mas como um recuo estreito
        /// em vez de 4 espaços cheios, que na fonte pixelada ocupavam a largura de 4 letras
        /// e faziam a linha encolher ou quebrar. A linha coletada (e o painel do HUD) não muda.
        /// </summary>
        public static string DisplayText(string line)
        {
            if (string.IsNullOrEmpty(line)) return line;
            int spaces = 0;
            while (spaces < line.Length && line[spaces] == ' ') spaces++;
            string code = "<noparse>" + line.Substring(spaces) + "</noparse>";
            if (spaces == 0) return code;
            int levels = (spaces + 3) / 4;
            return $"<space={(levels * IndentWidthEm).ToString(System.Globalization.CultureInfo.InvariantCulture)}em>{code}";
        }
    }
}
