using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;

namespace TrueDevLife.UI
{
    /// <summary>
    /// Fonte do jogo: Press Start 2P (pixel art), com a Inter como reserva para glifos que ela não tem. Ambas carregadas de Resources com atlas dinâmico, para preservar acentos.
    /// Textos das cenas que ainda usam a fonte padrão do TextMesh Pro também são trocados ao carregar.
    /// </summary>
    public static class ReadableFont
    {
        static TMP_FontAsset cached;
        const float PixelScale = .75f;
        const float PixelLineHeight = 1.4f;
        const string Prewarm = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 .,:;!?¡¿'\"()[]{}<>-_+=*/\\%#@&$|~^`" +
            "áàâãäéèêëíìîïóòôõöúùûüçñÁÀÂÃÄÉÈÊËÍÌÎÏÓÒÔÕÖÚÙÛÜÇÑ•·—–…ºª°";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => cached = null;

        public static TMP_FontAsset Asset
        {
            get
            {
                if (cached != null) return cached;
                var fallback = Create("Fonts/Inter-Regular");
                var pixel = Create("Fonts/PressStart2P");
                if (pixel != null)
                {
                    // A Press Start 2P é bem mais larga e tem entrelinha mínima: os layouts foram feitos
                    // para a Inter. Reduzir a escala e abrir a entrelinha no próprio asset vale para todos os textos.
                    var face = pixel.faceInfo;
                    face.scale = PixelScale;
                    face.lineHeight *= PixelLineHeight;
                    pixel.faceInfo = face;
                }
                cached = pixel ?? fallback;
                if (cached != null && fallback != null && cached != fallback)
                    cached.fallbackFontAssetTable = new List<TMP_FontAsset> { fallback };
                return cached != null ? cached : TMP_Settings.defaultFontAsset;
            }
        }

        static TMP_FontAsset Create(string resource)
        {
            var source = Resources.Load<Font>(resource);
            if (source == null) return null;
            // SDF simples: contorno exato e rápido (~70 ms para o alfabeto). O SDF16 travava o jogo
            // por ~12 s ao gerar as letras e fazia a digitação dos diálogos pular direto para o fim.
            var asset = TMP_FontAsset.CreateFontAsset(source, 90, 9, GlyphRenderMode.SDF, 2048, 2048, AtlasPopulationMode.Dynamic);
            if (asset == null) return null;
            asset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            // Gera de uma vez as letras do português, para não gerar glifo no meio de uma fala ou fase.
            asset.TryAddCharacters(Prewarm, out _);
            return asset;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            ApplyTo(SceneManager.GetActiveScene());
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => ApplyTo(scene);

        /// <summary>Troca a fonte padrão do TMP (Liberation Sans) pela fonte do jogo nos textos da cena.</summary>
        static void ApplyTo(Scene scene)
        {
            var font = Asset;
            if (font == null) return;
            foreach (var root in scene.GetRootGameObjects())
                foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
                    if (text.font == null || text.font == TMP_Settings.defaultFontAsset || text.font.name.StartsWith("LiberationSans"))
                    {
                        text.font = font;
                        // Linha de código é uma linha só: encolhe em vez de quebrar.
                        if (text.GetComponentInParent<TrueDevLife.Code.CodeBlock>() != null)
                        {
                            text.textWrappingMode = TextWrappingModes.NoWrap;
                            if (!text.enableAutoSizing) { text.fontSizeMax = text.fontSize; text.fontSizeMin = text.fontSize * .4f; }
                            text.enableAutoSizing = true;
                        }
                    }
        }
    }
}
