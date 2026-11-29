using TMPro;
using TrueDevLife.Core;
using TrueDevLife.UI;
using UnityEngine;

namespace TrueDevLife.Level
{
    [RequireComponent(typeof(Collider2D))]
    public class EndingPortal : MonoBehaviour
    {
        [SerializeField] FinalRun finalRun;
        [SerializeField] Ending ending;
        [SerializeField] Transform visual;
        [SerializeField] string label;

        Vector3 visualStart;

        void Awake()
        {
            visualStart = visual.localPosition;
            var text = new GameObject("Destino").AddComponent<TextMeshPro>();
            text.transform.SetParent(visual, false);
            text.transform.localPosition = new Vector3(0f, 1.88f, -.1f);
            text.rectTransform.sizeDelta = new Vector2(4.5f, .55f);
            text.font = ReadableFont.Asset;
            text.fontSize = 4.5f;
            text.alignment = TextAlignmentOptions.Center;
            text.outlineColor = Color.black;
            text.outlineWidth = .24f;
            text.sortingOrder = 12;
            text.text = label;
        }

        void Update()
        {
            visual.localPosition = visualStart + Vector3.up * (.07f * Mathf.Sin(Time.time * 2.5f));
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!GameInput.IsSuppressed && other.CompareTag("Player"))
                finalRun.EnterPortal(ending);
        }
    }
}
