using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrueDevLife.Core
{
    /// <summary>
    /// Salvamento automático do progresso e as ações Jogar/Continuar do menu inicial.
    /// Toda cena da campanha carregada vira o novo ponto de retorno (ver ProgressSave).
    /// </summary>
    public static class GameSave
    {
        /// <summary>Primeira cena da campanha no Build Settings (logo depois do menu).</summary>
        const int FirstCampaignSceneIndex = 1;

        static ProgressSave progress;

        static ProgressSave Progress => progress ??= new ProgressSave(new PlayerPrefsProgressStore());

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Install()
        {
            // Necessário com "Enter Play Mode Options" sem domain reload.
            progress = null;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        // Garante o registro da primeira cena (no Editor, entrar em Play Mode direto numa fase
        // nem sempre dispara sceneLoaded para ela).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void RecordFirstScene() => Progress.Record(SceneManager.GetActiveScene().name);

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single)
                Progress.Record(scene.name);
        }

        /// <summary>Nome da cena salva, ou null.</summary>
        public static string SavedScene => Progress.SavedScene;

        /// <summary>Há progresso salvo e a cena ainda existe no build.</summary>
        public static bool CanContinue =>
            Progress.HasSave && Application.CanStreamedLevelBeLoaded(Progress.SavedScene);

        /// <summary>Apaga o progresso e começa da primeira cena da campanha.</summary>
        public static void NewGame()
        {
            Progress.Clear();
            SecretSeeds.Clear();
            Time.timeScale = 1f;
            SceneManager.LoadScene(FirstCampaignSceneIndex);
        }

        /// <summary>Volta para a cena salva. Sem progresso válido, começa um jogo novo.</summary>
        public static void Continue()
        {
            if (!CanContinue)
            {
                NewGame();
                return;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(Progress.SavedScene);
        }

        public static void ClearProgress() => Progress.Clear();

        sealed class PlayerPrefsProgressStore : IProgressStore
        {
            public string GetString(string key) => PlayerPrefs.GetString(key, null);
            public void SetString(string key, string value) => PlayerPrefs.SetString(key, value);
            public void DeleteKey(string key) => PlayerPrefs.DeleteKey(key);
            public void Flush() => PlayerPrefs.Save();
        }
    }
}
