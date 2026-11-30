using UnityEngine;
using UnityEngine.Tilemaps;

namespace TrueDevLife.CameraSystem
{
    /// <summary>
    /// Câmera que segue o alvo (o protagonista) com suavização, sem nunca mostrar nada fora da fase.
    /// Os limites vêm do mapa de tiles com colisão (chão, paredes e plataformas), então cada fase
    /// funciona sem configuração. O fundo da fase (objetos "Fundo - ...") é ajustado para cobrir o mapa inteiro.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector2 offset = new(0f, 1.5f);
        [Tooltip("Tempo aproximado, em segundos, para a câmera alcançar o alvo.")]
        [SerializeField] float smoothTime = 0.15f;
        [Tooltip("Prefixo do nome dos objetos de fundo que são esticados para cobrir a fase.")]
        [SerializeField] string backgroundPrefix = "Fundo";

        Camera cam;
        Vector3 velocity;
        Bounds level;
        bool hasLevel;

        public Transform Target
        {
            get => target;
            set => target = value;
        }

        void Awake() => cam = GetComponent<Camera>();

        void Start()
        {
            if (target == null)
            {
                var player = GameObject.FindWithTag("Player");
                if (player != null) target = player.transform;
            }

            hasLevel = TryGetLevelBounds(out level);
            if (hasLevel) FitBackgrounds();

            if (target != null)
                transform.position = GoalPosition();
        }

        void LateUpdate()
        {
            if (target == null) return;
            transform.position = Vector3.SmoothDamp(transform.position, GoalPosition(), ref velocity, smoothTime);
            // A suavização pode passar do limite por um instante; corta para nunca mostrar fora da fase.
            transform.position = Clamp(transform.position);
        }

        Vector3 GoalPosition() =>
            Clamp(new Vector3(target.position.x + offset.x, target.position.y + offset.y, transform.position.z));

        /// <summary>Mantém a área vista pela câmera dentro da fase (se a fase for menor que a tela, centraliza).</summary>
        Vector3 Clamp(Vector3 p)
        {
            if (!hasLevel || !cam.orthographic) return p;
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            p.x = ClampAxis(p.x, level.min.x + halfW, level.max.x - halfW);
            p.y = ClampAxis(p.y, level.min.y + halfH, level.max.y - halfH);
            return p;
        }

        static float ClampAxis(float value, float min, float max) =>
            min > max ? (min + max) / 2f : Mathf.Clamp(value, min, max);

        static bool TryGetLevelBounds(out Bounds bounds)
        {
            bounds = default;
            Tilemap map = null;
            foreach (var collider in FindObjectsByType<TilemapCollider2D>(FindObjectsSortMode.None))
            {
                map = collider.GetComponent<Tilemap>();
                if (map != null) break;
            }
            if (map == null) return false;

            map.CompressBounds();
            var cells = map.cellBounds;
            if (cells.size.x <= 0 || cells.size.y <= 0) return false;
            Vector3 min = map.CellToWorld(cells.min);
            Vector3 max = map.CellToWorld(cells.max);
            bounds = new Bounds((min + max) / 2f, max - min);
            return true;
        }

        /// <summary>
        /// Garante que cada fundo cubra todo o mapa mexendo o mínimo na arte: se já cobre, nada muda;
        /// senão, desloca a imagem e só aumenta (sem distorcer) quando ela é menor que a fase.
        /// </summary>
        void FitBackgrounds()
        {
            const float Margin = .5f;   // folga para a borda da imagem nunca aparecer
            var need = new Bounds(level.center, level.size + Vector3.one * (Margin * 2f));

            foreach (var sr in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                if (sr.sprite == null || !sr.name.StartsWith(backgroundPrefix)) continue;

                var t = sr.transform;
                Bounds art = sr.bounds;
                if (art.min.x <= need.min.x && art.max.x >= need.max.x && art.min.y <= need.min.y && art.max.y >= need.max.y)
                    continue;

                float grow = Mathf.Max(1f, Mathf.Max(need.size.x / art.size.x, need.size.y / art.size.y));
                t.localScale = new Vector3(t.localScale.x * grow, t.localScale.y * grow, t.localScale.z);
                Vector2 pivotOffset = t.position - art.center;   // pivô do sprite em relação ao centro da imagem
                Vector2 half = art.size * grow / 2f;
                float cx = Mathf.Clamp(art.center.x, need.max.x - half.x, need.min.x + half.x);
                float cy = Mathf.Clamp(art.center.y, need.max.y - half.y, need.min.y + half.y);
                Vector2 pos = new Vector2(cx, cy) + pivotOffset * grow;
                t.position = new Vector3(pos.x, pos.y, t.position.z);
            }
        }
    }
}
