using UnityEngine;

namespace TrueDevLife.Hazards
{
    /// <summary>
    /// Placa amarela de "piso molhado" ao lado da poça escorregadia, para avisar que o chão desliza.
    /// Desenhada em pixel art por código (sem asset novo) e criada em runtime pelo SlipperyFloor.
    /// Só visual: não tem collider e não atrapalha o pulo.
    /// </summary>
    public sealed class WetFloorSign : MonoBehaviour
    {
        const int W = 12, H = 16;
        const float Height = .9f;    // altura no mundo
        static Sprite sprite;

        static readonly Color32 Yellow = new(255, 206, 38, 255);
        static readonly Color32 Shade = new(214, 158, 20, 255);
        static readonly Color32 Ink = new(28, 24, 20, 255);
        static readonly Color32 Clear = new(0, 0, 0, 0);

        static Sprite Sprite
        {
            get
            {
                if (sprite != null) return sprite;
                var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Wet Floor Sign" };
                var px = new Color32[W * H];
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                        px[y * W + x] = Pixel(x, y);
                tex.SetPixels32(px); tex.Apply(false, true);
                sprite = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(.5f, 0f), H / Height);
                sprite.name = "Wet Floor Sign";
                return sprite;
            }
        }

        /// <summary>Cavalete em A estreitando para cima, alça no topo e "!" no meio.</summary>
        static Color32 Pixel(int x, int y)
        {
            float cx = (W - 1) / 2f;
            if (y >= 14) return x >= 4 && x <= 7 && (y == 15 || x == 4 || x == 7) ? Ink : Clear;   // alça
            float half = Mathf.Lerp(W / 2f, 2.5f, y / 13f);
            float d = Mathf.Abs(x - cx);
            if (d > half) return Clear;
            if (d > half - 1f || y == 0 || y == 13) return Ink;                                      // contorno
            bool mark = (x == 5 || x == 6) && ((y >= 6 && y <= 10) || (y >= 3 && y <= 4));          // "!"
            if (mark) return Ink;
            return x < cx ? Yellow : Shade;
        }

        public static WetFloorSign Place(Collider2D floor, SpriteRenderer art)
        {
            var go = new GameObject("Wet Floor Sign");
            var sign = go.AddComponent<WetFloorSign>();
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Sprite;
            if (art != null) { sr.sortingLayerID = art.sortingLayerID; sr.sortingOrder = art.sortingOrder + 1; }

            // Antes da poça, de pé no mesmo chão: o jogador vê a placa antes de pisar.
            Bounds b = floor.bounds;
            go.transform.SetParent(floor.transform, true);
            // O topo do collider é onde o jogador pisa.
            go.transform.position = new Vector3(b.min.x - .4f, b.max.y, floor.transform.position.z);
            var s = floor.transform.lossyScale;
            go.transform.localScale = new Vector3(1f / Mathf.Max(.0001f, Mathf.Abs(s.x)), 1f / Mathf.Max(.0001f, Mathf.Abs(s.y)), 1);
            return sign;
        }
    }
}
