using TrueDevLife.Audio;
using TrueDevLife.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TrueDevLife.UI
{
    public sealed class MenuFocus : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        ISelectHandler, IDeselectHandler
    {
        public PixelPanel Panel;
        public GameObject Marker;
        public Color Normal;
        public bool Accent;
        bool pointer, selected;
        bool focused;
        public void OnPointerEnter(PointerEventData data)
        {
            pointer = true;
            // O mouse move o foco: um único botão destacado, e Enter confirma o que está sob o cursor.
            var selectable = GetComponent<Selectable>();
            if (selectable.IsInteractable() && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(gameObject);
            Refresh();
        }
        public void OnPointerExit(PointerEventData data) { pointer = false; Refresh(); }
        public void OnSelect(BaseEventData data) { selected = true; Refresh(); }
        public void OnDeselect(BaseEventData data) { selected = false; Refresh(); }
        void OnEnable() { GameSettings.Changed += Refresh; }
        void OnDisable() => GameSettings.Changed -= Refresh;
        void Refresh()
        {
            Normal = Accent ? UiKit.Cyan : UiKit.Blue;
            bool active = (pointer || selected) && GetComponent<Selectable>().IsInteractable();
            if (active && !focused) GameAudio.Play(SoundCue.Navigate, .35f);
            focused = active;
            if (Panel != null) { Panel.Border = active ? UiKit.Cyan : Normal; Panel.SetVerticesDirty(); }
            if (Marker != null) Marker.SetActive(active);
        }
    }
}
