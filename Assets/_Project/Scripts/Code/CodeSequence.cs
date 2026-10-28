using System;
using System.Collections.Generic;

namespace TrueDevLife.Code
{
    public enum CollectResult
    {
        Correct,
        Wrong,
        /// <summary>Todas as linhas já estavam preenchidas; o bloco não entra no código.</summary>
        Ignored,
    }

    /// <summary>
    /// Regra do puzzle: cada bloco coletado ocupa a próxima linha e é comparado com a linha
    /// esperada naquela posição. Um bloco errado deixa o código incorreto até a fase reiniciar.
    /// </summary>
    public class CodeSequence
    {
        readonly List<string> expected;
        readonly List<string> collected = new();

        public CodeSequence(IEnumerable<string> expectedLines)
        {
            if (expectedLines == null) throw new ArgumentNullException(nameof(expectedLines));
            expected = new List<string>(expectedLines);
        }

        public IReadOnlyList<string> Expected => expected;
        public IReadOnlyList<string> Collected => collected;
        public int LineCount => expected.Count;
        public bool IsFull => collected.Count >= expected.Count;
        public bool IsBroken { get; private set; }
        public bool IsComplete => IsFull && !IsBroken;

        public CollectResult Collect(string line)
        {
            if (IsFull) return CollectResult.Ignored;

            int index = collected.Count;
            collected.Add(line);

            if (Normalize(line) == Normalize(expected[index]))
                return CollectResult.Correct;

            IsBroken = true;
            return CollectResult.Wrong;
        }

        static string Normalize(string line) => (line ?? string.Empty).Trim();
    }
}
