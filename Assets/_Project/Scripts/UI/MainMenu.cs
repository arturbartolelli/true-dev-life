using UnityEngine;

namespace TrueDevLife.UI
{
    /// <summary>Preserva o componente já referenciado pela cena MainMenu.</summary>
    public sealed class MainMenu : MonoBehaviour
    {
        void Start() => GameMenus.Ensure().ShowMainMenu();
    }
}
