using UnityEngine;

namespace TrueDevLife.Enemies
{
    /// <summary>
    /// Trajetória em forma de "∞" (curva de Lissajous 1:2) usada pelo Loop Infinito.
    /// </summary>
    public static class LoopPath
    {
        /// <summary>
        /// Deslocamento a partir do centro, em unidades do mundo, para uma fase entre 0 e 1.
        /// Fase 0 começa no cruzamento do "∞"; uma volta completa vai de 0 a 1.
        /// </summary>
        public static Vector2 Offset(float phase, float width, float height)
        {
            float angle = phase * 2f * Mathf.PI;
            return new Vector2(
                Mathf.Sin(angle) * width * 0.5f,
                Mathf.Sin(2f * angle) * height * 0.5f);
        }
    }
}
