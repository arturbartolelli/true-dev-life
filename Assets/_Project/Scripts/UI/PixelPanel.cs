using UnityEngine;
using TrueDevLife.Core;
using UnityEngine.UI;

namespace TrueDevLife.UI
{
    /// <summary>Painel chanfrado desenhado em malha, nítido em qualquer resolução.</summary>
    /// <remarks>
    /// Sem o CanvasRenderer, o GraphicRaycaster lança exceção ao testar o painel e o mouse
    /// para de funcionar em todos os menus (a classe Graphic desta versão do UGUI não o exige).
    /// </remarks>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PixelPanel : MaskableGraphic
    {
        Color? customFill;
        public Color Fill { get => customFill ?? UiKit.PanelColor; set { customFill = value; SetVerticesDirty(); } }
        Color? customBorder;
        public Color Border { get => customBorder ?? UiKit.Blue; set { customBorder = value; SetVerticesDirty(); } }
        public float Thickness = 3f;
        public float Cut = 12f;

        protected override void OnEnable() { base.OnEnable(); GameSettings.Changed += SetVerticesDirty; }
        protected override void OnDisable() { GameSettings.Changed -= SetVerticesDirty; base.OnDisable(); }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            Vector2[] outer = Corners(r, Cut);
            var innerRect = new Rect(r.x + Thickness, r.y + Thickness,
                Mathf.Max(0, r.width - Thickness * 2), Mathf.Max(0, r.height - Thickness * 2));
            Vector2[] inner = Corners(innerRect, Mathf.Max(0, Cut - Thickness));
            for (int i = 0; i < 8; i++) vh.AddVert(outer[i], Border * color, Vector2.zero);
            for (int i = 0; i < 8; i++) vh.AddVert(inner[i], Fill * color, Vector2.zero);
            vh.AddVert(r.center, Fill * color, Vector2.zero);
            for (int i = 0; i < 8; i++)
            {
                int n = (i + 1) % 8;
                vh.AddTriangle(i, n, 8 + n); vh.AddTriangle(i, 8 + n, 8 + i);
                vh.AddTriangle(16, 8 + i, 8 + n);
            }
        }

        static Vector2[] Corners(Rect r, float cut)
        {
            float c = Mathf.Min(cut, Mathf.Min(r.width, r.height) / 2);
            return new[] { new Vector2(r.xMin+c,r.yMax), new Vector2(r.xMax-c,r.yMax),
                new Vector2(r.xMax,r.yMax-c), new Vector2(r.xMax,r.yMin+c),
                new Vector2(r.xMax-c,r.yMin), new Vector2(r.xMin+c,r.yMin),
                new Vector2(r.xMin,r.yMin+c), new Vector2(r.xMin,r.yMax-c) };
        }
    }
}
