using TrueDevLife.Core;
using UnityEngine;
using UnityEngine.UI;

namespace TrueDevLife.UI
{
    /// <summary>Atualiza gráficos já criados, inclusive o HUD atrás do menu de pausa.</summary>
    public sealed class PaletteBinding : MonoBehaviour
    {
        enum Role { Accent, Border, Muted, Warning }
        Graphic graphic;
        Role role;

        public static void Bind(Graphic graphic, Color initial)
        {
            Role role;
            if (initial == UiKit.Cyan) role = Role.Accent;
            else if (initial == UiKit.Blue) role = Role.Border;
            else if (initial == UiKit.Muted) role = Role.Muted;
            else if (initial == UiKit.Red) role = Role.Warning;
            else return;
            var binding = graphic.gameObject.AddComponent<PaletteBinding>();
            binding.graphic = graphic; binding.role = role;
        }

        void OnEnable() { GameSettings.Changed += Refresh; Refresh(); }
        void OnDisable() => GameSettings.Changed -= Refresh;
        void Refresh()
        {
            if (graphic == null) return;
            graphic.color = role switch
            {
                Role.Accent => UiKit.Cyan, Role.Border => UiKit.Blue,
                Role.Warning => UiKit.Red, _ => UiKit.Muted
            };
        }
    }
}
