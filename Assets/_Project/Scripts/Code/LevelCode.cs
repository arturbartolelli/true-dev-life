using System.Collections.Generic;
using UnityEngine;

namespace TrueDevLife.Code
{
    /// <summary>
    /// Código Python esperado de uma fase, uma linha por bloco, na ordem correta.
    /// </summary>
    [CreateAssetMenu(menuName = "True Dev Life/Level Code", fileName = "LevelCode")]
    public class LevelCode : ScriptableObject
    {
        [SerializeField] List<string> lines = new();

        public IReadOnlyList<string> Lines => lines;
    }
}
