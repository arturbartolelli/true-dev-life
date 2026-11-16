using System;

namespace TrueDevLife.Core
{
    /// <summary>Onde o progresso fica gravado. Em jogo é o PlayerPrefs; nos testes, um dicionário.</summary>
    public interface IProgressStore
    {
        string GetString(string key);
        void SetString(string key, string value);
        void DeleteKey(string key);
        void Flush();
    }

    /// <summary>
    /// Regra do salvamento de progresso (opção Continuar do menu).
    /// O progresso é a última cena da campanha que o jogador alcançou: fases, telas narrativas
    /// e a corrida final. Menu, finais e créditos não contam, então depois de um final o
    /// Continuar volta para a corrida final e dá para tentar o outro final.
    /// </summary>
    public sealed class ProgressSave
    {
        public const string SceneKey = "TrueDevLife.SavedScene";

        static readonly string[] ScenesNotSaved = { "MainMenu", "EndingBad", "EndingGood", "Credits" };

        readonly IProgressStore store;

        public ProgressSave(IProgressStore store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
        }

        /// <summary>Nome da cena salva, ou null se não há progresso.</summary>
        public string SavedScene
        {
            get
            {
                string scene = store.GetString(SceneKey);
                return string.IsNullOrEmpty(scene) ? null : scene;
            }
        }

        public bool HasSave => SavedScene != null;

        public static bool ShouldSave(string sceneName) =>
            !string.IsNullOrEmpty(sceneName) && Array.IndexOf(ScenesNotSaved, sceneName) < 0;

        /// <returns>true se a cena passou a ser o progresso salvo.</returns>
        public bool Record(string sceneName)
        {
            if (!ShouldSave(sceneName) || sceneName == SavedScene) return false;

            store.SetString(SceneKey, sceneName);
            store.Flush();
            return true;
        }

        public void Clear()
        {
            store.DeleteKey(SceneKey);
            store.Flush();
        }
    }
}
