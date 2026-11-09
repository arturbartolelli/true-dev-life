using System;

namespace TrueDevLife.Narrative
{
    /// <summary>
    /// Regra do efeito de máquina de escrever: revela os caracteres de uma fala aos poucos.
    /// Não depende da Unity para poder ser testada.
    /// </summary>
    public class Typewriter
    {
        float revealed;

        public int Length { get; private set; }
        public int VisibleCharacters => Math.Min((int)revealed, Length);
        public bool IsComplete => VisibleCharacters >= Length;

        /// <summary>Começa uma fala nova, com todos os caracteres escondidos.</summary>
        public void Start(int length)
        {
            Length = Math.Max(0, length);
            revealed = 0f;
        }

        /// <returns>Quantos caracteres apareceram neste passo (usado para tocar o bipe).</returns>
        public int Tick(float deltaTime, float charactersPerSecond)
        {
            if (IsComplete || deltaTime <= 0f || charactersPerSecond <= 0f) return 0;

            int before = VisibleCharacters;
            revealed = Math.Min(Length, revealed + deltaTime * charactersPerSecond);
            return VisibleCharacters - before;
        }

        /// <summary>Mostra a fala inteira de uma vez (jogador apertou para avançar no meio da fala).</summary>
        public void Complete() => revealed = Length;
    }
}
