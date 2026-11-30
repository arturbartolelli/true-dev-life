using System;
using System.Collections.Generic;
using UnityEngine;

namespace TrueDevLife.Narrative
{
    [Serializable]
    public class DialogueLine
    {
        [SerializeField] DialogueCharacter speaker;
        [Tooltip("Aceita as tags de texto do TextMeshPro, como <i>itálico</i>.")]
        [SerializeField, TextArea(2, 5)] string text;
        [Tooltip("Troca o cenário da tela narrativa a partir desta fala. Vazio = mantém o cenário atual.")]
        [SerializeField] Sprite backdrop;

        public DialogueLine(DialogueCharacter speaker, string text)
        {
            this.speaker = speaker;
            this.text = text;
        }

        public DialogueCharacter Speaker => speaker;
        public string Text => text;
        public Sprite Backdrop => backdrop;
    }

    /// <summary>
    /// Uma cena de diálogo: as falas na ordem em que aparecem.
    /// </summary>
    [CreateAssetMenu(menuName = "True Dev Life/Dialogue", fileName = "Dialogue")]
    public class Dialogue : ScriptableObject
    {
        [SerializeField] List<DialogueLine> lines = new();

        public IReadOnlyList<DialogueLine> Lines => lines;
    }
}
