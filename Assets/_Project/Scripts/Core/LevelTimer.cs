using System;
using UnityEngine;

namespace TrueDevLife.Core
{
    /// <summary>
    /// Um por fase. Conta o tempo limite e reinicia a fase quando ele acaba.
    /// Usa Time.deltaTime, então para sozinho quando o menu de pausa zera o Time.timeScale.
    /// </summary>
    public class LevelTimer : MonoBehaviour
    {
        [Tooltip("Tempo limite da fase, em segundos.")]
        [SerializeField] float timeLimit = 90f;
        [Tooltip("Segundos restantes a partir dos quais começa o aviso final (tique-taque acelerado).")]
        [SerializeField] float finalSecondsThreshold = 10f;
        [Tooltip("Desmarque na corrida final, onde o fim do tempo decide o final em vez de reiniciar a fase.")]
        [SerializeField] bool restartOnTimeUp = true;

        /// <summary>Temporizador da fase carregada.</summary>
        public static LevelTimer Current { get; private set; }

        /// <summary>Segundos somados ao relógio, como os +10s de um inimigo derrotado.</summary>
        public event Action<float> TimeAdded;

        /// <summary>O tempo restante entrou nos segundos finais (gancho para o tique-taque).</summary>
        public event Action FinalSecondsStarted;

        /// <summary>O tempo acabou. Disparado antes do reinício da fase.</summary>
        public event Action TimeUp;

        Countdown countdown;

        public float TimeLimit => timeLimit;
        public float TimeRemaining => countdown.Remaining;
        public bool IsRunning => countdown.IsRunning;
        public bool IsInFinalSeconds { get; private set; }

        void Awake() => countdown = new Countdown(timeLimit);

        void OnEnable()
        {
            Current = this;
            LevelFlow.LevelCompleted += Stop;
        }

        void OnDisable()
        {
            if (Current == this) Current = null;
            LevelFlow.LevelCompleted -= Stop;
        }

        void Update()
        {
            bool finished = countdown.Tick(Time.deltaTime);
            UpdateFinalSeconds();
            if (!finished) return;

            TimeUp?.Invoke();
            if (restartOnTimeUp)
                LevelFlow.RestartLevel(RestartReason.Timeout);
        }

        public void AddTime(float seconds)
        {
            if (!countdown.Add(seconds)) return;

            UpdateFinalSeconds();
            TimeAdded?.Invoke(seconds);
        }

        public void Stop() => countdown.Stop();

        // Recalcula também depois de AddTime: se o bônus tirar o relógio dos segundos finais,
        // o aviso volta a disparar quando ele entrar de novo.
        void UpdateFinalSeconds()
        {
            bool inFinalSeconds = countdown.IsRunning && countdown.Remaining <= finalSecondsThreshold;
            if (inFinalSeconds && !IsInFinalSeconds)
                FinalSecondsStarted?.Invoke();
            IsInFinalSeconds = inFinalSeconds;
        }
    }
}
