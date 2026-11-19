using UnityEngine;

namespace TrueDevLife.Narrative
{
    /// <summary>
    /// Personagem que fala nos diálogos: nome, retrato e tom do bipe.
    /// Trocar o retrato aqui atualiza todas as falas do personagem.
    /// </summary>
    [CreateAssetMenu(menuName = "True Dev Life/Dialogue Character", fileName = "Character")]
    public class DialogueCharacter : ScriptableObject
    {
        [SerializeField] string displayName = "MC";
        [Tooltip("Retrato mostrado à esquerda da caixa de texto. Vazio = a caixa fica sem retrato.")]
        [SerializeField] Sprite portrait;
        [Tooltip("Altura do bipe das letras, para cada personagem ter uma \"voz\" diferente.")]
        [SerializeField, Range(0.5f, 2f)] float beepPitch = 1f;

        public string DisplayName => displayName;
        public Sprite Portrait => portrait;
        public float BeepPitch => beepPitch;
    }
}
