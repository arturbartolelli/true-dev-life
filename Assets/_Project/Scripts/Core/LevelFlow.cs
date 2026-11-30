using System;
using TrueDevLife.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrueDevLife.Core
{
    /// <summary>Undecided: o tempo da corrida final acabou sem carteira nem portal da fazenda.</summary>
    public enum RestartReason { Manual, Damage, Timeout, Undecided }
    /// <summary>
    /// Ponto único para reiniciar e concluir fases.
    /// Dano, queda no vazio, fim do tempo e o botão "Reiniciar fase" da pausa chamam RestartLevel().
    /// </summary>
    public static class LevelFlow
    {
        /// <summary>Disparado logo antes de a fase ser recarregada (gancho para a tela de reinício).</summary>
        public static event Action Restarting;

        /// <summary>Disparado logo antes de carregar a próxima cena (gancho para a tela de fase concluída).</summary>
        public static event Action LevelCompleted;

        public static bool IsTransitioning { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            // Necessário com "Enter Play Mode Options" sem domain reload.
            Restarting = null;
            LevelCompleted = null;
            IsTransitioning = false;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => IsTransitioning = false;

        public static void RestartLevel() => RestartLevel(RestartReason.Manual);

        public static void RestartLevel(RestartReason reason) => RestartLevel(reason, DeathCause.Generic);

        public static void RestartLevel(RestartReason reason, DeathCause cause)
        {
            if (IsTransitioning) return;
            IsTransitioning = true;

            Restarting?.Invoke();
            int current = SceneManager.GetActiveScene().buildIndex;
            GameMenus.Ensure().ShowRestart(reason, () => Load(current), cause);
        }

        /// <summary>
        /// Carrega a cena seguinte do Build Settings. Depois da última, volta para a primeira (menu).
        /// </summary>
        public static void CompleteLevel()
        {
            if (IsTransitioning) return;
            IsTransitioning = true;

            LevelCompleted?.Invoke();
            int next = SceneManager.GetActiveScene().buildIndex + 1;
            if (next >= SceneManager.sceneCountInBuildSettings)
                next = 0;
            if (SceneManager.GetActiveScene().name.StartsWith("Level", StringComparison.Ordinal))
                GameMenus.Ensure().ShowResults(LevelTimer.Current?.TimeRemaining ?? 0f,
                    LevelStatistics.EnemiesDefeated, () => Load(next));
            else Load(next);
        }

        static void Load(int index)
        {
            Time.timeScale = 1f;
            GameInput.SuppressThisFrame();
            SceneManager.LoadScene(index);
        }
    }
}
