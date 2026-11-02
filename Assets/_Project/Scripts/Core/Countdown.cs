using System;

namespace TrueDevLife.Core
{
    /// <summary>
    /// Regra do temporizador: conta para baixo até zero e termina uma única vez.
    /// Depois de terminar ou de ser parado, o tempo não muda mais.
    /// </summary>
    public class Countdown
    {
        public Countdown(float duration)
        {
            if (duration < 0f) throw new ArgumentOutOfRangeException(nameof(duration));
            Duration = duration;
            Remaining = duration;
        }

        public float Duration { get; }
        public float Remaining { get; private set; }
        public bool IsFinished { get; private set; }
        public bool IsStopped { get; private set; }
        public bool IsRunning => !IsFinished && !IsStopped;

        /// <returns>true apenas no passo em que o tempo chega a zero.</returns>
        public bool Tick(float deltaTime)
        {
            if (!IsRunning) return false;

            Remaining = Math.Max(0f, Remaining - deltaTime);
            if (Remaining > 0f) return false;

            IsFinished = true;
            return true;
        }

        /// <returns>true se o tempo foi somado ao relógio.</returns>
        public bool Add(float seconds)
        {
            if (!IsRunning || seconds <= 0f) return false;

            Remaining += seconds;
            return true;
        }

        /// <summary>Congela o relógio (fase concluída).</summary>
        public void Stop() => IsStopped = true;
    }
}
