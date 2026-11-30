using UnityEngine;

namespace TrueDevLife.Level
{
    /// <summary>
    /// Portal secreto da fazenda, atrás da carteira de trabalho na corrida final.
    /// Só é criado quando o jogador tem todas as sementes; entrar nele é "largar tudo" (final bom).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class FarmPortal : MonoBehaviour
    {
        FinalRun finalRun;
        Transform visual;
        Vector3 visualStart;

        public static FarmPortal Create(FinalRun finalRun, Sprite sprite, Vector2 groundPoint)
        {
            var go = new GameObject("Farm Portal");
            go.transform.position = new Vector3(groundPoint.x, groundPoint.y, 0f);
            var portal = go.AddComponent<FarmPortal>();
            portal.finalRun = finalRun;

            var art = new GameObject("Visual").AddComponent<SpriteRenderer>();
            art.transform.SetParent(go.transform, false);
            art.sprite = sprite;
            art.sortingOrder = 4;
            // Base do sprite no chão, seja qual for o pivô da imagem.
            Vector2 size = sprite != null ? (Vector2)sprite.bounds.size : new Vector2(1.4f, 2.4f);
            if (sprite != null) art.transform.localPosition = new Vector3(-sprite.bounds.center.x, -sprite.bounds.min.y, 0f);
            portal.visual = art.transform;
            portal.visualStart = art.transform.localPosition;

            var box = go.GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(size.x * .8f, size.y * .9f);
            box.offset = new Vector2(0f, size.y * .45f);
            return portal;
        }

        void Update()
        {
            // Pulsa de leve para chamar atenção depois do pulo por cima da carteira.
            if (visual != null)
                visual.localScale = Vector3.one * (1f + .04f * Mathf.Sin(Time.time * 3f));
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (finalRun != null && other.CompareTag("Player"))
                finalRun.EnterFarmPortal();
        }
    }
}
