using System;
using UnityEngine;

namespace TrueDevLife.Core
{
    /// <summary>
    /// Regra da contagem de sementes secretas (easter egg do final da fazenda): uma por fase,
    /// cada fase conta uma vez só. Lógica pura sobre um IProgressStore, para os testes.
    /// </summary>
    public sealed class SecretSeedLog
    {
        public const string Key = "TrueDevLife.SecretSeeds";
        public static readonly string[] Levels = { "Level1", "Level2", "Level3", "Level4", "Level5" };
        public static int Total => Levels.Length;

        readonly IProgressStore store;

        public SecretSeedLog(IProgressStore store) => this.store = store ?? throw new ArgumentNullException(nameof(store));

        string[] Found
        {
            get
            {
                string raw = store.GetString(Key);
                return string.IsNullOrEmpty(raw) ? Array.Empty<string>() : raw.Split(',');
            }
        }

        public int Count => Found.Length;

        public bool Has(string scene) => Array.IndexOf(Found, scene) >= 0;

        /// <returns>true se a semente desta fase ainda não tinha sido encontrada.</returns>
        public bool Register(string scene)
        {
            if (string.IsNullOrEmpty(scene) || scene.Contains(",") || Has(scene)) return false;
            var found = Found;
            store.SetString(Key, found.Length == 0 ? scene : string.Join(",", found) + "," + scene);
            store.Flush();
            return true;
        }

        public void Clear()
        {
            store.DeleteKey(Key);
            store.Flush();
        }
    }

    /// <summary>Acesso do jogo às sementes secretas, gravadas em PlayerPrefs junto com o progresso.</summary>
    public static class SecretSeeds
    {
        static SecretSeedLog log;
        static SecretSeedLog Log => log ??= new SecretSeedLog(new PlayerPrefsStore());

        /// <summary>Disparado ao pegar uma semente: (encontradas, total).</summary>
        public static event Action<int, int> Collected;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { log = null; Collected = null; }

        public static int Count => Log.Count;
        public static int Total => SecretSeedLog.Total;

        public static void Collect(string scene)
        {
            Log.Register(scene);
            Collected?.Invoke(Log.Count, Total);
        }

        public static void Clear() => Log.Clear();

        sealed class PlayerPrefsStore : IProgressStore
        {
            public string GetString(string key) => PlayerPrefs.GetString(key, null);
            public void SetString(string key, string value) => PlayerPrefs.SetString(key, value);
            public void DeleteKey(string key) => PlayerPrefs.DeleteKey(key);
            public void Flush() => PlayerPrefs.Save();
        }
    }
}
