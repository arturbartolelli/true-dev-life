using System.Collections.Generic;
using TMPro;
using TrueDevLife.Code;
using TrueDevLife.Enemies;
using TrueDevLife.Hazards;
using TrueDevLife.Player;
using TrueDevLife.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace TrueDevLife.Level
{
    /// <summary>O que um sprite representa na fase; decide quando ele aparece flat.</summary>
    public enum VisualRole { Player, CodeBlock, Portal, Enemy, Hazard, Prop, Background }

    /// <summary>
    /// Regras da progressão estética: a fase "melhora" junto com o programador.
    /// Fase 1 é só blocos lisos; cada fase libera mais detalhe até a arte completa na fase 5.
    /// Lógica pura, sem Unity, para os testes.
    /// </summary>
    public static class VisualTierRules
    {
        public const int Full = 5;

        /// <summary>Degrau visual da cena: Level1..Level5 = 1..5; o resto (histórias, final) é arte completa.</summary>
        public static int TierOf(string sceneName) => sceneName switch
        {
            "Level1" => 1, "Level2" => 2, "Level3" => 3, "Level4" => 4, _ => Full
        };

        /// <summary>Se o objeto aparece como forma lisa (retângulo colorido) neste degrau.</summary>
        public static bool IsFlat(VisualRole role, int tier) => role switch
        {
            VisualRole.Background => false,                 // o fundo tem regra própria
            VisualRole.Player or VisualRole.CodeBlock or VisualRole.Portal => tier <= 1,
            _ => tier <= 2                                  // inimigos, perigos e objetos ganham sprite na fase 3
        };

        public static bool ShowsBackground(int tier) => tier >= 2;
        public static bool FlatGround(int tier) => tier <= 1;

        /// <summary>Divisor de resolução do fundo (1 = nítido).</summary>
        public static int BackgroundPixelation(int tier) => tier switch { 2 => 10, 3 => 5, 4 => 2, _ => 1 };

        /// <summary>Saturação do fundo (0 = cinza, 1 = cor original).</summary>
        public static float BackgroundSaturation(int tier) => tier switch { 2 => 0f, 3 => .5f, 4 => .85f, _ => 1f };
    }

    /// <summary>
    /// Aplica a progressão estética em cada fase carregada, sem alterar as cenas:
    /// a arte da equipe continua nelas e é só escondida, trocada por formas lisas ou por
    /// uma versão pixelada e dessaturada do fundo, conforme o degrau.
    /// </summary>
    public static class VisualTier
    {
        public static int Current { get; private set; } = VisualTierRules.Full;

        static readonly Color CameraFlat = new(.11f, .13f, .17f);
        static readonly Color GroundFlat = new(.27f, .32f, .40f);

        static Sprite flatSprite;
        static readonly Dictionary<(Sprite, int), Sprite> backgrounds = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Current = VisualTierRules.Full;
            flatSprite = null;
            backgrounds.Clear();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            Apply(SceneManager.GetActiveScene());
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single) Apply(scene);
        }

        public static void Apply(Scene scene)
        {
            Current = VisualTierRules.TierOf(scene.name);
            if (Current >= VisualTierRules.Full) return;

            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>(true))
                    ApplyTo(sr);
                if (VisualTierRules.FlatGround(Current))
                    foreach (var tilemap in root.GetComponentsInChildren<Tilemap>(true))
                        FlattenTilemap(tilemap);
                if (!VisualTierRules.ShowsBackground(Current))
                    foreach (var cam in root.GetComponentsInChildren<Camera>(true))
                    {
                        cam.clearFlags = CameraClearFlags.SolidColor;
                        cam.backgroundColor = CameraFlat;
                    }
            }
        }

        static void ApplyTo(SpriteRenderer sr)
        {
            // Já tratado (renderer escondido, forma lisa ou fundo degradado): não aplica duas vezes.
            if (sr.sprite == null || sr.forceRenderingOff || sr.GetComponentInParent<FlatShape>() != null ||
                sr.sprite.name.Contains("(tier ")) return;
            // Efeitos criados em runtime (faíscas do cabo, brilho da semente) já são formas simples.
            if (sr.name == "Spark" || sr.name == "Secret Glow" || sr.name == "Wet Floor Sign") return;
            var role = RoleOf(sr);
            if (role == VisualRole.Background)
            {
                if (!VisualTierRules.ShowsBackground(Current)) sr.forceRenderingOff = true;
                else sr.sprite = DegradedBackground(sr.sprite, Current);
                return;
            }
            if (VisualTierRules.IsFlat(role, Current)) FlatShape.Attach(sr, role);
        }

        static VisualRole RoleOf(SpriteRenderer sr)
        {
            if (sr.GetComponentInParent<PlayerController>() != null) return VisualRole.Player;
            if (sr.GetComponentInParent<CodeBlock>() != null) return VisualRole.CodeBlock;
            if (sr.GetComponentInParent<Portal>() != null) return VisualRole.Portal;
            if (sr.GetComponentInParent<SyntaxBug>() != null || sr.GetComponentInParent<InfiniteLoop>() != null ||
                sr.GetComponentInParent<NullPointer>() != null || sr.GetComponentInParent<EnemyContact>() != null)
                return VisualRole.Enemy;
            if (sr.GetComponentInParent<ElectricCable>() != null || sr.GetComponentInParent<SlipperyFloor>() != null ||
                sr.GetComponentInParent<DamageOnTouch>() != null)
                return VisualRole.Hazard;
            // Mesmo critério do CameraFollow para reconhecer o fundo da fase.
            if (sr.name.StartsWith("Fundo") || sr.sortingOrder <= -50) return VisualRole.Background;
            return VisualRole.Prop;
        }

        /// <summary>Quadrado branco com borda mais escura; esticado (Sliced) e tingido pela cor do papel.</summary>
        internal static Sprite FlatSprite
        {
            get
            {
                if (flatSprite != null) return flatSprite;
                const int size = 16;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Flat Block" };
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        bool border = x == 0 || y == 0 || x == size - 1 || y == size - 1;
                        byte v = border ? (byte)150 : (byte)255;
                        pixels[y * size + x] = new Color32(v, v, v, 255);
                    }
                tex.SetPixels32(pixels); tex.Apply(false, true);
                flatSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 48f, 0,
                    SpriteMeshType.FullRect, new Vector4(1, 1, 1, 1));
                flatSprite.name = "Flat Block";
                return flatSprite;
            }
        }

        /// <summary>Esconde o Tilemap original (a colisão continua nele) e desenha uma cópia com blocos lisos.</summary>
        static void FlattenTilemap(Tilemap tilemap)
        {
            var renderer = tilemap.GetComponent<TilemapRenderer>();
            if (renderer == null || !renderer.enabled || tilemap.name.EndsWith("(flat)")) return;

            var flatTile = ScriptableObject.CreateInstance<Tile>();
            flatTile.sprite = FlatSprite; flatTile.colliderType = Tile.ColliderType.None;
            flatTile.color = GroundFlat;

            var copy = new GameObject(tilemap.name + " (flat)", typeof(Tilemap), typeof(TilemapRenderer));
            copy.transform.SetParent(tilemap.transform.parent, false);
            copy.transform.localPosition = tilemap.transform.localPosition;
            copy.transform.localRotation = tilemap.transform.localRotation;
            copy.transform.localScale = tilemap.transform.localScale;
            var flat = copy.GetComponent<Tilemap>();
            flat.tileAnchor = tilemap.tileAnchor;
            var flatRenderer = copy.GetComponent<TilemapRenderer>();
            flatRenderer.sortingLayerID = renderer.sortingLayerID;
            flatRenderer.sortingOrder = renderer.sortingOrder;

            // A matriz do tile estica o sprite liso até o tamanho da célula.
            var cell = tilemap.layoutGrid != null ? (Vector3)tilemap.layoutGrid.cellSize : Vector3.one;
            float unit = FlatSprite.bounds.size.x;
            var stretch = Matrix4x4.Scale(new Vector3(cell.x / unit, cell.y / unit, 1));
            foreach (var pos in tilemap.cellBounds.allPositionsWithin)
            {
                if (!tilemap.HasTile(pos)) continue;
                flat.SetTile(pos, flatTile);
                flat.SetTransformMatrix(pos, stretch);
            }
            renderer.enabled = false;
        }

        /// <summary>Versão em baixa resolução e dessaturada do fundo, com o mesmo tamanho no mundo.</summary>
        static Sprite DegradedBackground(Sprite source, int tier)
        {
            int factor = VisualTierRules.BackgroundPixelation(tier);
            float saturation = VisualTierRules.BackgroundSaturation(tier);
            if (factor <= 1 && saturation >= 1f) return source;
            if (backgrounds.TryGetValue((source, tier), out var cached) && cached != null) return cached;

            Rect rect = source.textureRect;
            int w = Mathf.Max(1, Mathf.RoundToInt(rect.width / factor));
            int h = Mathf.Max(1, Mathf.RoundToInt(rect.height / factor));
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var texture = source.texture;
            var scale = new Vector2(rect.width / texture.width, rect.height / texture.height);
            var offset = new Vector2(rect.x / texture.width, rect.y / texture.height);
            Graphics.Blit(texture, rt, scale, offset);

            var previous = RenderTexture.active;
            RenderTexture.active = rt;
            var small = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = source.name + " (tier " + tier + ")" };
            small.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);

            if (saturation < 1f)
            {
                var pixels = small.GetPixels32();
                for (int i = 0; i < pixels.Length; i++)
                {
                    var c = pixels[i];
                    float grey = c.r * .3f + c.g * .59f + c.b * .11f;
                    pixels[i] = new Color32((byte)Mathf.Lerp(grey, c.r, saturation), (byte)Mathf.Lerp(grey, c.g, saturation),
                        (byte)Mathf.Lerp(grey, c.b, saturation), c.a);
                }
                small.SetPixels32(pixels);
            }
            small.Apply(false, true);

            var pivot = new Vector2(source.pivot.x / rect.width, source.pivot.y / rect.height);
            var sprite = Sprite.Create(small, new Rect(0, 0, w, h), pivot, source.pixelsPerUnit * w / rect.width);
            sprite.name = small.name;
            backgrounds[(source, tier)] = sprite;
            return sprite;
        }
    }

    /// <summary>
    /// Forma lisa no lugar de um sprite: um retângulo do tamanho da hitbox, na cor do papel do objeto.
    /// Fica num filho do renderer original, que continua ativo (scripts que mexem nele seguem funcionando)
    /// mas não é desenhado.
    /// </summary>
    public sealed class FlatShape : MonoBehaviour
    {
        static readonly Color PlayerColor = new(.93f, .95f, .98f);
        static readonly Color CodeBlockColor = new(.62f, .80f, 1f);   // claro: o texto do bloco é escuro
        static readonly Color PortalClosed = new(.42f, .46f, .53f);
        static readonly Color PortalOpen = new(.10f, .80f, .55f);
        static readonly Color EnemyColor = new(.90f, .30f, .35f);
        // Cabo ligado em vermelho (dano, como os inimigos), não amarelo: amarelo lia como item.
        static readonly Color CableLive = new(.95f, .22f, .22f);
        static readonly Color CableOff = new(.30f, .32f, .37f);
        static readonly Color SecretColor = new(.30f, .85f, .40f);   // verde: pode ser pego
        static readonly Color SlipperyColor = new(.55f, .80f, 1f);
        static readonly Color HazardColor = new(1f, .55f, .20f);
        static readonly Color PropColor = new(.78f, .68f, .32f);

        SpriteRenderer source;
        SpriteRenderer shape;
        VisualRole role;
        ElectricCable cable;
        TextMeshPro label;
        bool labelReady;

        public static FlatShape Attach(SpriteRenderer source, VisualRole role)
        {
            var go = new GameObject("Flat Shape", typeof(SpriteRenderer));
            go.transform.SetParent(source.transform, false);
            var flat = go.AddComponent<FlatShape>();
            flat.source = source; flat.role = role;
            flat.shape = go.GetComponent<SpriteRenderer>();
            flat.shape.sprite = VisualTier.FlatSprite;
            flat.shape.drawMode = SpriteDrawMode.Sliced;
            flat.shape.sortingLayerID = source.sortingLayerID;
            flat.shape.sortingOrder = source.sortingOrder;
            flat.cable = source.GetComponentInParent<ElectricCable>();
            flat.Fit();
            if (role == VisualRole.Portal) flat.AddLabel("PORTAL");
            source.forceRenderingOff = true;
            flat.LateUpdate();
            return flat;
        }

        /// <summary>Usa a hitbox quando ela está ligada; senão, a área do sprite.</summary>
        void Fit()
        {
            var collider = source.GetComponentInParent<Collider2D>();
            Bounds world = collider != null && collider.enabled && collider.bounds.size.sqrMagnitude > 0
                ? collider.bounds : source.bounds;
            var t = source.transform;
            var scale = t.lossyScale;
            shape.size = new Vector2(world.size.x / Mathf.Max(.0001f, Mathf.Abs(scale.x)),
                world.size.y / Mathf.Max(.0001f, Mathf.Abs(scale.y)));
            var center = t.InverseTransformPoint(world.center);
            transform.localPosition = new Vector3(center.x, center.y, 0);
        }

        void AddLabel(string text)
        {
            var go = new GameObject("Flat Label", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            label = go.AddComponent<TextMeshPro>();
            label.text = text;
            ConfigureLabel();
        }

        // Num objeto inativo (portal aberto começa escondido) o TextMeshPro só se inicializa ao ativar
        // e sobrescreve tamanho e quebra de linha; por isso a configuração é reaplicada nesse momento.
        void ConfigureLabel()
        {
            label.font = ReadableFont.Asset;
            label.alignment = TextAlignmentOptions.Center;
            label.color = new Color(.05f, .07f, .12f);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.enableAutoSizing = true; label.fontSizeMin = .5f; label.fontSizeMax = 4;
            label.rectTransform.sizeDelta = shape.size * .85f;
            label.sortingLayerID = shape.sortingLayerID;
            label.sortingOrder = shape.sortingOrder + 1;
            labelReady = label.isActiveAndEnabled;
        }

        Color ColorNow()
        {
            switch (role)
            {
                case VisualRole.Player: return PlayerColor;
                case VisualRole.CodeBlock: return CodeBlockColor;
                case VisualRole.Portal:
                    return source.sprite != null && source.sprite.name.Contains("open") ? PortalOpen : PortalClosed;
                case VisualRole.Enemy: return EnemyColor;
                case VisualRole.Hazard:
                    if (cable != null) return cable.IsLive ? CableLive : CableOff;
                    return source.GetComponentInParent<SlipperyFloor>() != null ? SlipperyColor : HazardColor;
                default: return source.GetComponentInParent<FarmSecret>() != null ? SecretColor : PropColor;
            }
        }

        void LateUpdate()
        {
            if (source == null) { Destroy(gameObject); return; }
            if (label != null && !labelReady && label.isActiveAndEnabled) ConfigureLabel();
            shape.enabled = source.enabled;
            var color = ColorNow();
            color.a *= source.color.a;   // mantém efeitos de sumir/aparecer (Null Pointer)
            shape.color = color;
        }
    }
}
