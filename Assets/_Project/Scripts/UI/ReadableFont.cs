using TMPro;
using UnityEngine.TextCore.LowLevel;
using UnityEngine;

namespace TrueDevLife.UI
{
    /// <summary>Inter, carregada de Resources com atlas dinâmico Unicode para preservar acentos.</summary>
    public static class ReadableFont
    {
        static TMP_FontAsset cached;
        public static TMP_FontAsset Asset
        {
            get
            {
                if (cached != null) return cached;
                var source = Resources.Load<Font>("Fonts/Inter-Regular");
                if (source == null) return TMP_Settings.defaultFontAsset;
                cached = TMP_FontAsset.CreateFontAsset(source, 90, 9, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic);
                if (cached != null) cached.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                return cached != null ? cached : TMP_Settings.defaultFontAsset;
            }
        }
    }
}
