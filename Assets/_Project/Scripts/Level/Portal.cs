using TrueDevLife.Code;
using TrueDevLife.Core;
using UnityEngine;
using TrueDevLife.Audio;

namespace TrueDevLife.Level
{
    /// <summary>
    /// Saída da fase. Abre quando o código da fase fica completo e correto;
    /// aberto, leva o jogador à próxima cena.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Portal : MonoBehaviour
    {
        [SerializeField] GameObject closedVisual;
        [SerializeField] GameObject openVisual;

        LevelCodeManager manager;

        public bool IsOpen { get; private set; }

        void Start()
        {
            manager = LevelCodeManager.Current;
            if (manager == null)
            {
                Debug.LogWarning($"{name}: nenhum LevelCodeManager na cena; o portal não vai abrir.", this);
            }
            else
            {
                manager.CodeCompleted += Open;
                if (manager.Sequence.IsComplete)
                    Open();
            }

            RefreshVisual();
        }

        void OnDestroy()
        {
            if (manager != null)
                manager.CodeCompleted -= Open;
        }

        public void Open()
        {
            if (IsOpen) return;
            IsOpen = true;
            GameAudio.Play(SoundCue.Portal, .8f);
            RefreshVisual();
        }

        // Stay em vez de Enter: se o jogador já estiver dentro quando o portal abrir, ele passa igual.
        void OnTriggerStay2D(Collider2D other)
        {
            if (IsOpen && other.CompareTag("Player"))
                LevelFlow.CompleteLevel();
        }

        void RefreshVisual()
        {
            if (closedVisual != null) closedVisual.SetActive(!IsOpen);
            if (openVisual != null) openVisual.SetActive(IsOpen);
        }
    }
}
