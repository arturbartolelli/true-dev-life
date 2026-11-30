using UnityEngine;

namespace TrueDevLife.Hazards
{
    /// <summary>
    /// Faíscas que pulam em cima do cabo enquanto ele está energizado, para deixar claro que
    /// encostar dá choque. Somem quando o cabo desliga (janela para passar).
    /// Criadas em runtime pelo ElectricCable; funcionam com o sprite do cabo ou com a forma lisa das fases iniciais.
    /// </summary>
    public sealed class CableSparks : MonoBehaviour
    {
        const int Count = 14;
        const float Interval = .06f;
        static readonly Color[] Palette =
        {
            new(1f, 1f, 1f), new(.55f, .95f, 1f), new(1f, .95f, .45f), new(.75f, .9f, 1f)
        };
        static Sprite square;

        ElectricCable cable;
        Collider2D hitbox;
        SpriteRenderer art;
        readonly SpriteRenderer[] sparks = new SpriteRenderer[Count];
        Bounds area;
        bool hasArea;
        float timer;

        static Sprite Square
        {
            get
            {
                if (square != null) return square;
                var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, name = "Spark" };
                tex.SetPixel(0, 0, Color.white); tex.Apply(false, true);
                square = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(.5f, .5f), 1f);
                return square;
            }
        }

        void Awake()
        {
            cable = GetComponent<ElectricCable>();
            hitbox = GetComponent<Collider2D>();
            art = GetComponentInChildren<SpriteRenderer>();
            for (int i = 0; i < Count; i++)
            {
                var go = new GameObject("Spark");
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = Square;
                if (art != null) { sr.sortingLayerID = art.sortingLayerID; sr.sortingOrder = art.sortingOrder + 3; }
                sr.enabled = false;
                sparks[i] = sr;
            }
        }

        void Update()
        {
            // A hitbox desliga junto com o cabo: guarda a área enquanto está ligada.
            if (hitbox != null && hitbox.enabled && hitbox.bounds.size.x > 0) { area = hitbox.bounds; hasArea = true; }
            else if (!hasArea && art != null && art.sprite != null) { area = art.bounds; hasArea = true; }

            bool live = cable != null && cable.IsLive && hasArea;
            if (!live)
            {
                foreach (var s in sparks) s.enabled = false;
                return;
            }
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = Interval;

            var scale = transform.lossyScale;
            for (int i = 0; i < Count; i++)
            {
                var s = sparks[i];
                s.enabled = Random.value < .75f;
                if (!s.enabled) continue;
                float size = Random.Range(.08f, .18f);
                var pos = new Vector3(Random.Range(area.min.x, area.max.x),
                    area.center.y + Random.Range(-.05f, area.extents.y + .45f), transform.position.z);
                s.transform.position = pos;
                s.transform.localScale = new Vector3(size / Mathf.Max(.0001f, Mathf.Abs(scale.x)),
                    size / Mathf.Max(.0001f, Mathf.Abs(scale.y)), 1);
                s.color = Palette[Random.Range(0, Palette.Length)];
            }
        }
    }
}
