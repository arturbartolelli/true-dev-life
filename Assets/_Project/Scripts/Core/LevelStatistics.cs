using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrueDevLife.Core
{
    public static class LevelStatistics
    {
        public static int EnemiesDefeated { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Install()
        {
            EnemiesDefeated = 0;
            SceneManager.sceneLoaded -= OnLoaded;
            SceneManager.sceneLoaded += OnLoaded;
        }
        static void OnLoaded(Scene scene, LoadSceneMode mode) => EnemiesDefeated = 0;
        public static void RecordEnemy() => EnemiesDefeated++;
    }
}
