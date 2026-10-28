using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrueDevLife.Core
{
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

        static bool isTransitioning;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            // Necessário com "Enter Play Mode Options" sem domain reload.
            Restarting = null;
            LevelCompleted = null;
            isTransitioning = false;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => isTransitioning = false;

        public static void RestartLevel()
        {
            if (isTransitioning) return;
            isTransitioning = true;

            Restarting?.Invoke();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>
        /// Carrega a cena seguinte do Build Settings. Depois da última, volta para a primeira (menu).
        /// </summary>
        public static void CompleteLevel()
        {
            if (isTransitioning) return;
            isTransitioning = true;

            LevelCompleted?.Invoke();
            int next = SceneManager.GetActiveScene().buildIndex + 1;
            if (next >= SceneManager.sceneCountInBuildSettings)
                next = 0;
            SceneManager.LoadScene(next);
        }
    }
}
