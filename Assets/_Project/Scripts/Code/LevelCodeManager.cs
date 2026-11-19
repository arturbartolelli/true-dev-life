using System;
using UnityEngine;
using TrueDevLife.Audio;
using TrueDevLife.Core;

namespace TrueDevLife.Code
{
    /// <summary>
    /// Um por fase. Recebe os blocos coletados, aplica a regra de ordem e avisa HUD e portal.
    /// </summary>
    public class LevelCodeManager : MonoBehaviour
    {
        [SerializeField] LevelCode levelCode;

        /// <summary>Gerenciador da fase carregada.</summary>
        public static LevelCodeManager Current { get; private set; }

        /// <summary>(índice da linha, texto do bloco, se está na posição certa)</summary>
        public event Action<int, string, bool> BlockCollected;

        /// <summary>Todas as linhas preenchidas na ordem correta.</summary>
        public event Action CodeCompleted;

        /// <summary>Primeiro bloco coletado fora de ordem; o portal não abre mais nesta tentativa.</summary>
        public event Action CodeBroken;

        public CodeSequence Sequence { get; private set; }

        void Awake()
        {
            if (levelCode == null)
                Debug.LogError($"{name}: LevelCode não atribuído.", this);

            Sequence = new CodeSequence(levelCode != null ? levelCode.Lines : Array.Empty<string>());
        }

        void OnEnable() => Current = this;

        void OnDisable()
        {
            if (Current == this) Current = null;
        }

        /// <returns>true se o bloco entrou no código e deve sumir do cenário.</returns>
        public bool Collect(string line)
        {
            if (LevelFlow.IsTransitioning) return false;
            bool wasBroken = Sequence.IsBroken;
            int index = Sequence.Collected.Count;

            var result = Sequence.Collect(line);
            if (result == CollectResult.Ignored)
                return false;

            BlockCollected?.Invoke(index, line, result == CollectResult.Correct);
            GameAudio.Play(result == CollectResult.Correct ? SoundCue.Collect : SoundCue.Error, .7f);

            if (!wasBroken && Sequence.IsBroken)
                CodeBroken?.Invoke();
            if (Sequence.IsComplete)
                CodeCompleted?.Invoke();

            return true;
        }
    }
}
