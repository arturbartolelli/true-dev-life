using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace TrueDevLife.UI
{
    /// <summary>Garante o EventSystem padrão para a navegação dos menus.</summary>
    public sealed class UiInputRouter : MonoBehaviour
    {
        public static void Ensure()
        {
            var events = EventSystem.current;
            if (events == null)
                events = new GameObject("UI EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
            var module = events.GetComponent<InputSystemUIInputModule>();
            if (module == null) module = events.gameObject.AddComponent<InputSystemUIInputModule>();
            if (module.actionsAsset == null) module.AssignDefaultActions();
            module.enabled = true;
            module.deselectOnBackgroundClick = false;
        }
    }
}
